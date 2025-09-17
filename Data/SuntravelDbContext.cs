using System.Data;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Storage;
using Namotion.Reflection;
using Suntravel.Data.Models;
using Suntravel.Data.Models.Users;

namespace Suntravel.Data
{
    public class SuntravelDbContext: DbContext
    {
        private IDbContextTransaction? _currentTransaction;
        public IDbContextTransaction? GetCurrentTransaction() => _currentTransaction;
        public bool HasActiveTransaction => _currentTransaction != null;
        public SuntravelDbContext(DbContextOptions options) : base(options) { }
        //DBSet for Bissnes
        public DbSet<Service> Services => Set<Service>();
        public DbSet<Blog> Blogs => Set<Blog>();
        public DbSet<BlogDestinations> BlogDestinations => Set<BlogDestinations>();
        public DbSet<BlogServices> BlogServices => Set<BlogServices>();
        public DbSet<Destination> Destinations => Set<Destination>();
        public DbSet<Atraction> Atractions => Set<Atraction>();
        public DbSet<DestinationAtraction> DestinationAtractions => Set<DestinationAtraction>();
        public DbSet<DestinationTranslate> DestinationTranslates => Set<DestinationTranslate>();
        public DbSet<ServiceTranslate> ServiceTranslates => Set<ServiceTranslate>();
        public DbSet<AtractionTranslate> AtractionTranslates => Set<AtractionTranslate>();
        public DbSet<BlogTranslate> BlogTranslates => Set<BlogTranslate>();
        public DbSet<Language> Languages => Set<Language>();

        //DBSet for Users
        public DbSet<User> Users => Set<User>();
        public DbSet<Role> Roles => Set<Role>();
        public DbSet<Permission> Persmisions => Set<Permission>();
        public DbSet<UserRole> UserRoles => Set<UserRole>();
        public DbSet<RolePermission> RolePermissions => Set<RolePermission>();
        public DbSet<EmailVerificationToken> EmailVerificationTokens => Set<EmailVerificationToken>();


        //DBSet for Request
        public DbSet<RequestBase> RequestBases => Set<RequestBase>();
        // public DbSet<RequestTransfer> RequestTransfers => Set<RequestTransfer>();
        
        //DBSet for Payments
        public DbSet<Payment> Payments => Set<Payment>();
        
        //DBSet for Reviews
        public DbSet<Review> Reviews => Set<Review>();
       
        public object? Models { get; internal set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            //Enums
            modelBuilder.Entity<Permission>()
                .Property(p => p.Type)
                .HasConversion<string>();
            
            modelBuilder.Entity<Blog>()
                .Property(p => p.blogType)
                .HasConversion<string>();

            //Primary Keys
            modelBuilder.Entity<RolePermission>()
                .HasKey(rp => new { rp.RoleId, rp.PermissionId });
            modelBuilder.Entity<UserRole>()
                .HasKey(ur => new { ur.UserId, ur.RoleId });
           
            modelBuilder.Entity<BlogDestinations>()
                .HasKey(bd => new { bd.IdBlog, bd.IdDestination });

            modelBuilder.Entity<BlogServices>()
                .HasKey(bs => new { bs.IdBlog, bs.IdService });

            modelBuilder.Entity<DestinationAtraction>()
                .HasKey(da => new { da.IdDestination, da.IdAtraction });

            //Explicit relationships BlogDestinations
            modelBuilder.Entity<BlogDestinations>()
                .HasOne(bd => bd.Blog)
                .WithMany(b => b.BlogDestinations)
                .HasForeignKey(bd => bd.IdBlog)
                .OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<BlogDestinations>()
                .HasOne(bd => bd.Destination)
                .WithMany(d => d.BlogDestinations)
                .HasForeignKey(bd => bd.IdDestination)
                .OnDelete(DeleteBehavior.Cascade);

            //Explicit relationships BlogServices
            modelBuilder.Entity<BlogServices>()
                .HasOne(bs => bs.Blog)
                .WithMany(b => b.BlogServices)
                .HasForeignKey(bs => bs.IdBlog)
                .OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<BlogServices>()
                .HasOne(bs => bs.Service)
                .WithMany(s => s.BlogServices)
                .HasForeignKey(bs => bs.IdService)
                .OnDelete(DeleteBehavior.Cascade);

            //Explicit relationships DestinationAtraction
            modelBuilder.Entity<DestinationAtraction>()
                .HasOne(da => da.Destination)
                .WithMany(d => d.DestinationAtractions)
                .HasForeignKey(da => da.IdDestination);

            modelBuilder.Entity<DestinationAtraction>()
                .HasOne(da => da.Atraction)
                .WithMany(a => a.DestinationAtractions)
                .HasForeignKey(da => da.IdAtraction);

            //Explicit relationships UserRole
            modelBuilder.Entity<UserRole>()
                .HasOne(ur => ur.Role)
                .WithMany(u => u.UserRoles)
                .HasForeignKey(ur => ur.RoleId);
            
            modelBuilder.Entity<UserRole>()
                .HasOne(ur => ur.User)
                .WithMany(u => u.UserRoles)
                .HasForeignKey(ur => ur.UserId);

            //Explicit relationships RolePermission
            modelBuilder.Entity<RolePermission>()
                .HasOne(ur => ur.Role)
                .WithMany(u => u.RolePermissions)
                .HasForeignKey(ur => ur.RoleId);
            
            modelBuilder.Entity<RolePermission>()
                .HasOne(ur => ur.Permission)
                .WithMany(u => u.RolePermissions)
                .HasForeignKey(ur => ur.PermissionId);

            //Relation one to many in Destination for Traslate
            modelBuilder.Entity<DestinationTranslate>()
                .HasOne(d => d.Destination)
                .WithMany(dt => dt.DestinationTranslates)
                .HasForeignKey(d => d.IdDestination)
                .OnDelete(DeleteBehavior.Cascade);

            //Relation one to many in Service for Traslate
            modelBuilder.Entity<ServiceTranslate>()
                .HasOne(s => s.Service)
                .WithMany(st => st.ServiceTranslates)
                .HasForeignKey(s => s.IdService)
                .OnDelete(DeleteBehavior.Cascade);

            //Relation one to many in Atraction for Traslate
            modelBuilder.Entity<AtractionTranslate>()
                .HasOne(a => a.Atraction)
                .WithMany(at => at.AtractionTranslates)
                .HasForeignKey(a => a.IdAtraction)
                .OnDelete(DeleteBehavior.Cascade);

            //Relation one to many in Blog for Traslate
            modelBuilder.Entity<BlogTranslate>()
                .HasOne(b => b.Blog)
                .WithMany(bt => bt.BlogTranslates)
                .HasForeignKey(b => b.IdBlog)
                .OnDelete(DeleteBehavior.Cascade);


            //Relations for Review
            modelBuilder.Entity<Review>()
                .HasOne(r => r.Service)
                .WithMany()
                .HasForeignKey(r => r.ServiceId)
                .OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<Review>()
                .HasOne(r => r.User)
                .WithMany()
                .HasForeignKey(r => r.UserId)
                .OnDelete(DeleteBehavior.Cascade);

            //Relations for EmailVerificationToken
            modelBuilder.Entity<EmailVerificationToken>()
                .HasOne(evt => evt.User)
                .WithMany()
                .HasForeignKey(evt => evt.UserId)
                .OnDelete(DeleteBehavior.Cascade);

            //Configure explicit Foreign Key relationships with Language
            modelBuilder.Entity<AtractionTranslate>()
                .HasOne(at => at.Language)
                .WithMany()
                .HasForeignKey(at => at.LanguageId)
                .OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<BlogTranslate>()
                .HasOne(bt => bt.Language)
                .WithMany()
                .HasForeignKey(bt => bt.LanguageId)
                .OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<ServiceTranslate>()
                .HasOne(st => st.Language)
                .WithMany()
                .HasForeignKey(st => st.LanguageId)
                .OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<DestinationTranslate>()
                .HasOne(dt => dt.Language)
                .WithMany()
                .HasForeignKey(dt => dt.LanguageId)
                .OnDelete(DeleteBehavior.Cascade);
            
            modelBuilder.Entity<RequestBase>()
                .Property(r => r.Status)
                .HasConversion<string>()       
                .HasMaxLength(50)            
                .IsRequired();  

            // //Configure TPH inheritance for RequestBase and RequestTransfer
            // //This ensures both entities use the same table (RequestTransfers)
            // modelBuilder.Entity<RequestBase>()
            //     .ToTable("RequestTransfers");
            
            // modelBuilder.Entity<RequestTransfer>()
            //     .HasBaseType<RequestBase>();
        }
        public async Task<IDbContextTransaction?> BeginTransactionAsync()
        {
            if (_currentTransaction != null) return _currentTransaction;

            _currentTransaction = await Database.BeginTransactionAsync(IsolationLevel.ReadCommitted);

            return _currentTransaction;
        }
        public async Task CommitTransactionAsync(IDbContextTransaction transaction)
        {
            if (transaction == null) throw new ArgumentNullException(nameof(transaction));
            if (transaction != _currentTransaction) throw new InvalidOperationException($"Transaction {transaction.TransactionId} is not current");

            try
            {
                await SaveChangesAsync();
                await transaction.CommitAsync();
            }
            catch
            {
                RollbackTransaction();
                throw;
            }
            finally
            {
                if (HasActiveTransaction)
                {
                    _currentTransaction?.Dispose();
                    _currentTransaction = null;
                }
            }
        }
        public void RollbackTransaction()
        {
            try
            {
                _currentTransaction?.Rollback();
            }
            finally
            {
                if (HasActiveTransaction)
                {
                    _currentTransaction?.Dispose();
                    _currentTransaction = null;
                }
            }
        }
    }
}


