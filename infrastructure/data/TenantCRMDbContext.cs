using Farsight.domain.entities;
using Microsoft.EntityFrameworkCore;

namespace Farsight.infrastructure.data
{
    public class TenantCRMDbContext : DbContext
    {
        public TenantCRMDbContext(
            DbContextOptions<TenantCRMDbContext> options)
            : base(options)
        {
        }

        public DbSet<Product> Products => Set<Product>();
        public DbSet<Category> Categories => Set<Category>();
        public DbSet<Customer> Customers => Set<Customer>();
        public DbSet<CustomerOrder> CustomerOrders => Set<CustomerOrder>();
        public DbSet<CustomerOrderItem> CustomerOrderItems => Set<CustomerOrderItem>();
        public DbSet<CustomerFeedback> CustomerFeedbacks => Set<CustomerFeedback>();
        public DbSet<Branch> Branches => Set<Branch>();
        public DbSet<Promotion> Promotions => Set<Promotion>();
        public DbSet<PromotionItem> PromotionItems => Set<PromotionItem>();
        public DbSet<BusinessAction> BusinessActions => Set<BusinessAction>();
        public DbSet<LoyaltyPointRequest> LoyaltyPointRequests => Set<LoyaltyPointRequest>();
        public DbSet<LoyaltyTransaction> LoyaltyTransactions => Set<LoyaltyTransaction>();

        protected override void OnModelCreating(ModelBuilder builder)
        {
            base.OnModelCreating(builder);

            builder.Entity<Category>(entity =>
            {
                entity.HasKey(x => x.Id);

                entity.Property(x => x.Name)
                    .HasMaxLength(100)
                    .IsRequired();

                entity.HasIndex(x => x.Name)
                    .IsUnique();
            });

            builder.Entity<Product>(entity =>
            {
                entity.HasKey(x => x.ProductId);

                entity.Property(x => x.ProductCode)
                    .HasMaxLength(50)
                    .IsRequired();

                entity.Property(x => x.ProductName)
                    .HasMaxLength(200)
                    .IsRequired();

                entity.Property(x => x.UnitPrice)
                    .HasPrecision(18, 2);

                entity.HasIndex(x => x.ProductCode)
                    .IsUnique();

                entity.HasOne(x => x.Category)
                    .WithMany()
                    .HasForeignKey(x => x.CategoryId)
                    .OnDelete(DeleteBehavior.SetNull)
                    .IsRequired(false);
            });

            builder.Entity<Customer>(entity =>
            {
                entity.HasKey(x => x.CustomerId);

                entity.Property(x => x.CustomerCode)
                    .HasMaxLength(50)
                    .IsRequired();

                entity.Property(x => x.CustomerName)
                    .HasMaxLength(200)
                    .IsRequired();

                entity.Property(x => x.ContactNumber)
                    .HasMaxLength(50);

                entity.Property(x => x.EmailAddress)
                    .HasMaxLength(150);

                entity.Property(x => x.Address)
                    .HasMaxLength(500);

                entity.HasIndex(x => x.CustomerCode)
                    .IsUnique();
            });

            builder.Entity<Branch>(entity =>
            {
                entity.HasKey(x => x.BranchId);

                entity.Property(x => x.BranchCode)
                    .HasMaxLength(50)
                    .IsRequired();

                entity.Property(x => x.BranchName)
                    .HasMaxLength(200)
                    .IsRequired();

                entity.Property(x => x.ManagerName)
                    .HasMaxLength(150);

                entity.Property(x => x.Location)
                    .HasMaxLength(300);

                entity.Property(x => x.City)
                    .HasMaxLength(100);

                entity.Property(x => x.ContactNumber)
                    .HasMaxLength(50);

                entity.Property(x => x.Email)
                    .HasMaxLength(150);

                entity.Property(x => x.OpeningTime)
                    .HasMaxLength(10);

                entity.Property(x => x.ClosingTime)
                    .HasMaxLength(10);

                entity.HasIndex(x => x.BranchCode)
                    .IsUnique();
            });

            builder.Entity<Promotion>(entity =>
            {
                entity.HasKey(x => x.PromotionId);

                entity.Property(x => x.PromoCode)
                    .HasMaxLength(50)
                    .IsRequired();

                entity.Property(x => x.PromoName)
                    .HasMaxLength(200)
                    .IsRequired();

                entity.Property(x => x.BundledProducts)
                    .HasMaxLength(500)
                    .IsRequired();

                entity.Property(x => x.DiscountPercent)
                    .HasPrecision(5, 2);

                entity.Property(x => x.FixedPrice)
                    .HasPrecision(18, 2);

                entity.Property(x => x.TargetSegment)
                    .HasMaxLength(50);

                entity.HasIndex(x => x.PromoCode)
                    .IsUnique();
            });

            builder.Entity<PromotionItem>(entity =>
            {
                entity.HasKey(x => x.PromotionItemId);

                entity.HasIndex(x => new { x.PromotionId, x.ProductId })
                    .IsUnique();

                entity.HasOne(x => x.Promotion)
                    .WithMany(x => x.Items)
                    .HasForeignKey(x => x.PromotionId)
                    .OnDelete(DeleteBehavior.Cascade);

                entity.HasOne(x => x.Product)
                    .WithMany()
                    .HasForeignKey(x => x.ProductId)
                    .OnDelete(DeleteBehavior.Restrict);
            });

            builder.Entity<BusinessAction>(entity =>
            {
                entity.HasKey(x => x.ActionId);

                entity.Property(x => x.ActionType)
                    .HasMaxLength(60)
                    .IsRequired();

                entity.Property(x => x.Title)
                    .HasMaxLength(200)
                    .IsRequired();

                entity.Property(x => x.Reason)
                    .HasMaxLength(1000)
                    .IsRequired();

                entity.Property(x => x.InsightSnapshot)
                    .HasMaxLength(1000)
                    .IsRequired();

                entity.Property(x => x.TargetCustomerIds)
                    .HasMaxLength(1000);

                entity.Property(x => x.Status)
                    .HasMaxLength(30)
                    .IsRequired();

                entity.Property(x => x.OutcomeNote)
                    .HasMaxLength(1000);

                entity.HasOne(x => x.Promotion)
                    .WithMany()
                    .HasForeignKey(x => x.PromotionId)
                    .OnDelete(DeleteBehavior.SetNull)
                    .IsRequired(false);
            });

            builder.Entity<CustomerOrder>(entity =>
            {
                entity.HasKey(x => x.CustomerOrderId);

                entity.Property(x => x.OrderCode)
                    .HasMaxLength(50)
                    .IsRequired();

                entity.Property(x => x.DiscountAmount)
                    .HasPrecision(18, 2);

                entity.Property(x => x.TotalAmount)
                    .HasPrecision(18, 2);

                entity.HasIndex(x => x.OrderCode)
                    .IsUnique();

                entity.HasOne(x => x.Customer)
                    .WithMany()
                    .HasForeignKey(x => x.CustomerId)
                    .OnDelete(DeleteBehavior.Restrict);

                entity.HasOne(x => x.Branch)
                    .WithMany()
                    .HasForeignKey(x => x.BranchId)
                    .OnDelete(DeleteBehavior.SetNull)
                    .IsRequired(false);

                entity.HasOne(x => x.Promotion)
                    .WithMany()
                    .HasForeignKey(x => x.PromotionId)
                    .OnDelete(DeleteBehavior.SetNull)
                    .IsRequired(false);
            });

            builder.Entity<CustomerOrderItem>(entity =>
            {
                entity.HasKey(x => x.CustomerOrderItemId);

                entity.Property(x => x.UnitPrice)
                    .HasPrecision(18, 2);

                entity.Property(x => x.LineTotal)
                    .HasPrecision(18, 2);

                entity.HasOne(x => x.CustomerOrder)
                    .WithMany(x => x.OrderItems)
                    .HasForeignKey(x => x.CustomerOrderId)
                    .OnDelete(DeleteBehavior.Cascade);

                entity.HasOne(x => x.Product)
                    .WithMany()
                    .HasForeignKey(x => x.ProductId)
                    .OnDelete(DeleteBehavior.Restrict);
            });

            builder.Entity<CustomerFeedback>().HasKey(x => x.FeedbackId);

            builder.Entity<LoyaltyPointRequest>(entity =>
            {
                entity.HasKey(x => x.RequestId);

                entity.Property(x => x.Reason)
                    .HasMaxLength(1000)
                    .IsRequired();

                entity.Property(x => x.Status)
                    .HasMaxLength(30)
                    .IsRequired();

                entity.Property(x => x.ReviewNote)
                    .HasMaxLength(1000);

                entity.HasOne(x => x.Customer)
                    .WithMany()
                    .HasForeignKey(x => x.CustomerId)
                    .OnDelete(DeleteBehavior.Restrict);

                entity.HasOne(x => x.Feedback)
                    .WithMany()
                    .HasForeignKey(x => x.FeedbackId)
                    .OnDelete(DeleteBehavior.Restrict);

                entity.HasIndex(x => new { x.FeedbackId, x.Status });
            });

            builder.Entity<LoyaltyTransaction>(entity =>
            {
                entity.HasKey(x => x.TransactionId);

                entity.Property(x => x.Type)
                    .HasMaxLength(30)
                    .IsRequired();

                entity.Property(x => x.Reason)
                    .HasMaxLength(1000)
                    .IsRequired();

                entity.HasOne(x => x.Customer)
                    .WithMany()
                    .HasForeignKey(x => x.CustomerId)
                    .OnDelete(DeleteBehavior.Restrict);

                entity.HasOne(x => x.Request)
                    .WithMany()
                    .HasForeignKey(x => x.RequestId)
                    .OnDelete(DeleteBehavior.SetNull)
                    .IsRequired(false);
            });
        }
    }
}
