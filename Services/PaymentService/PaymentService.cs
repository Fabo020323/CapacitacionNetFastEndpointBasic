using System.Globalization;
using System.Security.Cryptography;
using System.Text;
using Microsoft.EntityFrameworkCore;
using Suntravel.Data;
using Suntravel.Data.Models;
using Suntravel.Endpoint.PaymentEndpoints.PaymentRequest;
using Suntravel.Services.EmailServices;
using Suntravel.Services.EmailServices.DTOs;
using Suntravel.Services.OpenPayService.OpenPayResponse;
using Suntravel.Utils;

namespace Suntravel.Services.PaymentService;

public class PaymentService : IPaymentService
{
    private readonly SuntravelDbContext _ctx;
    private readonly OpenPayService.OpenPayService _openPayService;
    private readonly IEmailService _emailService;
    private readonly HashService _hashService;

    public PaymentService(SuntravelDbContext ctx, OpenPayService.OpenPayService openPayService, IEmailService emailService, HashService hashService)
    {
        _ctx = ctx;
        _openPayService = openPayService;
        _emailService = emailService;
        _hashService = hashService;
    }

    
    public async Task<PaymentLinkResult?> HandleCreatePaymentLinkAsync(CreatePaymentLinkRequest request, CancellationToken ct = default)
    {
        try
        {
            var strategy = _ctx.Database.CreateExecutionStrategy();

            var response = await strategy.ExecuteAsync(async () =>
            { 
                Guid transactionId;
                await using var transaction = await _ctx.BeginTransactionAsync();
                
                Console.WriteLine($"Begin transaction {transaction.TransactionId} for {nameof(request)}, {request}");
            
                var requestDb = await ValidatePaymentLinkRequest(request, ct);
        
                var token = GenerateSecureToken();
        
                var payment = new Payment
                {
                    RequestId = request.RequestId,
                    Description = request.Description,
                    CustomerEmail = request.CustomerEmail,
                    CustomerName = request.CustomerName,
                    CustomerPhone = request.CustomerPhone,
                    ExpiresAt = DateTime.UtcNow.AddDays(7), 
                    Amount = request.Amount ,
                    Status = "pending",
                    Token = token,
                    CreatedAt = DateTime.UtcNow
                };

                requestDb.Status = RequestStatus.Pending;
                
                var link = await _openPayService.CreatePaymentLinkAsync(request, token);
        
                payment.ChargeId = link.ChargeId;
                payment.PaymentUrl = link.PaymentUrl;
                
                _ctx.Add(payment);
                
                Console.WriteLine($"💳 Payment link created: {payment.ChargeId} for {request.CustomerEmail}, {payment}");
        
                link.PaymentId = payment.Id;
                link.ExpiresAt = payment.ExpiresAt;

                await _ctx.SaveChangesAsync(ct);
        
                await _emailService.SendEmailAsync(new EmailRequest
                {
                    FromName = "Suntravel",
                    FromEmail = "suntravel@gmail.com",
                    ToEmail = requestDb.Email,
                    ToName = requestDb.Name,
                    Body = $"Check details from your payment here: https://sunt.com/payments?id={request.RequestId}&token={token}&amount={_hashService.GenerateHash(payment.Amount.ToString(CultureInfo.InvariantCulture))}",
                    Subject = "Complete your payment"
                });
                
                await _ctx.CommitTransactionAsync(transaction);
                transactionId = transaction.TransactionId;
                
                Console.WriteLine($"Ended transaction {transactionId} for {nameof(request)}, {request}");
                return link;
            });
            return response;
        }
        catch(Exception ex)
        {
            Console.WriteLine(ex.Message);
            throw;
        }
    }

    // Validamos que la request exista y este en estado aceptada
    private async Task<RequestBase> ValidatePaymentLinkRequest(CreatePaymentLinkRequest request, CancellationToken ct = default)
    {
        var requestDb = await _ctx.RequestBases
            .Where(r => r.Id == request.RequestId)
            .SingleOrDefaultAsync(cancellationToken: ct);
        
        Console.WriteLine($"Validating request with id {request.RequestId}");
        
        if(requestDb is null)
            throw new InvalidOperationException("No request found");
        
        if(requestDb.Status != RequestStatus.Accepted)
            throw new InvalidOperationException("Payment request is not accepted");

        return requestDb;
    }
    
    private static string GenerateSecureToken(int length = 32)
    {
        var bytes = new byte[length];
        using var randomNumber = RandomNumberGenerator.Create();
        randomNumber.GetBytes(bytes);
        return Convert.ToBase64String(bytes)
            .Replace("+", "")
            .Replace("/", "")
            .Replace("=", "");
    }

    
}