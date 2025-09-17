using Microsoft.Extensions.Options;
using Utils.Options;
using Openpay;
using Openpay.Entities;
using Openpay.Entities.Request;
using Suntravel.Endpoint.PaymentEndpoints.PaymentRequest;
using Suntravel.Services.OpenPayService.OpenPayResponse;

namespace Suntravel.Services.OpenPayService
{
    public class OpenPayService
    {
        private readonly OpenpayAPI _openPayAPI;
        private readonly OpenPayOptions _options;

        public OpenPayService(IOptions<OpenPayOptions> options)
        {
            _options = options.Value;
            
            // Configurar el cliente de OpenPay
            _openPayAPI = new OpenpayAPI(_options.PrivateKey, _options.MerchantId);
            
            // Configurar ambiente (sandbox o production)
            if (_options.Environment == "production")
            {
                _openPayAPI.Production = true;
            }
        }

        // 1. CREAR LINK DE PAGO - Principal funcionalidad
        public async Task<PaymentLinkResult?> CreatePaymentLinkAsync(CreatePaymentLinkRequest request, string token)
        {
            
            var chargeRequest = new ChargeRequest
            {
                Amount = request.Amount,
                Description = request.Description,
                Method = "card",
                SourceId = request.OpenPayTokenId,
                DeviceSessionId = "ds_test_1234567890",
                Customer = new Customer
                {
                    Name = request.CustomerName,
                    Email = request.CustomerEmail,
                    PhoneNumber = request.CustomerPhone
                }
            };
            
            var charge = await Task.FromResult(_openPayAPI.ChargeService.Create(chargeRequest));
            
            Console.WriteLine($"Creating charge: {charge}");
            
            // Generar el link de pago directo a OpenPay
            var paymentUrl = _options.Environment == "production" 
                ? $"https://dashboard.openpay.mx/paynet-pdf/{_options.MerchantId}/{charge.Id}"
                : $"https://sandbox-dashboard.openpay.mx/paynet-pdf/{_options.MerchantId}/{charge.Id}";
            
            return new PaymentLinkResult
            {
                ChargeId = charge.Id,
                PaymentUrl = paymentUrl,
                Status = charge.Status,
                Amount = charge.Amount,
                Description = charge.Description,
                Token = token
            };
        }

        // 2. VERIFICAR PAGO - Para consultas manuales si es necesario
        public async Task<Charge> VerifyPaymentAsync(string chargeId)
        {
            return await Task.FromResult(_openPayAPI.ChargeService.Get(chargeId));
        }

        // 3. PAGO DIRECTO - Si quieres mantener esta opción
        public async Task<Charge> CreateDirectChargeAsync(decimal amount, string description, Card card)
        {
            var chargeRequest = new ChargeRequest
            {
                Amount = amount,
                Description = description,
                Card = card,
                Method = "card"
            };

            return await Task.FromResult(_openPayAPI.ChargeService.Create(chargeRequest));
        }
    }
}
