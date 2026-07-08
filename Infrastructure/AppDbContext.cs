using Microsoft.EntityFrameworkCore;
using Tradewyk.Domain.Entities;

namespace Tradewyk.Infrastructure
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

        public DbSet<User> Users => Set<User>();
        public DbSet<UserProfile> UserProfiles => Set<UserProfile>();
        public DbSet<ProductCategory> ProductCategories => Set<ProductCategory>();
        public DbSet<Product> Products => Set<Product>();
        public DbSet<ProductImage> ProductImages => Set<ProductImage>();
        public DbSet<Service> Services => Set<Service>();
        public DbSet<ServiceCategory> ServiceCategories => Set<ServiceCategory>();
        public DbSet<ProviderService> ProviderServices => Set<ProviderService>();
        public DbSet<PortfolioImage> PortfolioImages => Set<PortfolioImage>();
        public DbSet<Booking> Bookings => Set<Booking>();
        public DbSet<ProductOrder> ProductOrders => Set<ProductOrder>();
        public DbSet<Review> Reviews => Set<Review>();
        public DbSet<ChatMessage> ChatMessages => Set<ChatMessage>();
        public DbSet<Notification> Notifications => Set<Notification>();
        public DbSet<Favorite> Favorites => Set<Favorite>();
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<User>(entity =>
            {
                entity.HasIndex(u => u.Email).IsUnique();
            });

            modelBuilder.Entity<User>(entity =>
            {
                entity.HasOne(u => u.Profile)
                    .WithOne(up => up.User)
                    .HasForeignKey<UserProfile>(up => up.UserId)
                    .OnDelete(DeleteBehavior.Cascade);
            });

            modelBuilder.Entity<Review>(entity =>
            {
                entity.HasOne(r => r.Reviewer)
                    .WithMany(u => u.ReviewsGiven)
                    .HasForeignKey(r => r.ReviewerId)
                    .OnDelete(DeleteBehavior.Restrict);

                entity.HasOne(r => r.Reviewee)
                    .WithMany(u => u.ReviewsReceived)
                    .HasForeignKey(r => r.RevieweeId)
                    .OnDelete(DeleteBehavior.Restrict);

                entity.HasOne(r => r.Booking)
                    .WithMany(b => b.Reviews)
                    .HasForeignKey(r => r.BookingId)
                    .OnDelete(DeleteBehavior.Restrict);

                entity.HasOne(r => r.ProductOrder)
                    .WithMany(po => po.Reviews)
                    .HasForeignKey(r => r.ProductOrderId)
                    .OnDelete(DeleteBehavior.Restrict);
            });

            modelBuilder.Entity<ChatMessage>(entity =>
            {
                entity.HasOne(cm => cm.Sender)
                    .WithMany(u => u.SentMessages)
                    .HasForeignKey(cm => cm.SenderId)
                    .OnDelete(DeleteBehavior.Restrict);

                entity.HasOne(cm => cm.Receiver)
                    .WithMany(u => u.ReceivedMessages)
                    .HasForeignKey(cm => cm.ReceiverId)
                    .OnDelete(DeleteBehavior.Restrict);
            });

            modelBuilder.Entity<Favorite>(entity =>
            {
                entity.HasOne(f => f.Product)
                    .WithMany(p => p.Favorites)
                    .HasForeignKey(f => f.ProductId)
                    .OnDelete(DeleteBehavior.Restrict);

                entity.HasOne(f => f.ProviderService)
                    .WithMany(ps => ps.Favorites)
                    .HasForeignKey(f => f.ProviderServiceId)
                    .OnDelete(DeleteBehavior.Restrict);
            });

            modelBuilder.Entity<Product>(entity =>
            {
                entity.HasOne(p => p.Category)
                    .WithMany(c => c.Products)
                    .HasForeignKey(p => p.ProductCategoryId)
                    .OnDelete(DeleteBehavior.Restrict);

                entity.HasOne(p => p.Seller)
                    .WithMany(u => u.Products)
                    .HasForeignKey(p => p.SellerId)
                    .OnDelete(DeleteBehavior.Restrict);
            });

            modelBuilder.Entity<ProductImage>(entity =>
            {
                entity.HasOne(pi => pi.Product)
                    .WithMany(p => p.Images)
                    .HasForeignKey(pi => pi.ProductId)
                    .OnDelete(DeleteBehavior.Cascade);
            });

            modelBuilder.Entity<Service>(entity =>
            {
                entity.HasOne(s => s.ServiceCategory)
                    .WithMany(sc => sc.Services)
                    .HasForeignKey(s => s.ServiceCategoryId)
                    .OnDelete(DeleteBehavior.Restrict);
            });

            modelBuilder.Entity<ProviderService>(entity =>
            {
                entity.ToTable("Providers_Services");

                entity.HasOne(ps => ps.Provider)
                    .WithMany(u => u.ProviderServices)
                    .HasForeignKey(ps => ps.ProviderId)
                    .OnDelete(DeleteBehavior.Restrict);

                entity.HasOne(ps => ps.Service)
                    .WithMany(s => s.ProviderServices)
                    .HasForeignKey(ps => ps.ServiceId)
                    .OnDelete(DeleteBehavior.Restrict);
            });

            modelBuilder.Entity<PortfolioImage>(entity =>
            {
                entity.HasOne(pi => pi.ProviderService)
                    .WithMany(ps => ps.PortfolioImages)
                    .HasForeignKey(pi => pi.ProviderServiceId)
                    .OnDelete(DeleteBehavior.Cascade);
            });

            modelBuilder.Entity<Booking>(entity =>
            {
                entity.HasOne(b => b.Buyer)
                    .WithMany(u => u.Bookings)
                    .HasForeignKey(b => b.BuyerId)
                    .OnDelete(DeleteBehavior.Restrict);

                entity.HasOne(b => b.ProviderService)
                    .WithMany(ps => ps.Bookings)
                    .HasForeignKey(b => b.ProviderServiceId)
                    .OnDelete(DeleteBehavior.Restrict)
                    .IsRequired(false);

                entity.HasOne(b => b.Product)
                    .WithMany(p => p.Bookings)
                    .HasForeignKey(b => b.ProductId)
                    .OnDelete(DeleteBehavior.Restrict)
                    .IsRequired(false);
            });

            modelBuilder.Entity<ProductOrder>(entity =>
            {
                entity.HasOne(po => po.Buyer)
                    .WithMany(u => u.ProductOrders)
                    .HasForeignKey(po => po.BuyerId)
                    .OnDelete(DeleteBehavior.Restrict);

                entity.HasOne(po => po.Product)
                    .WithMany(p => p.Orders)
                    .HasForeignKey(po => po.ProductId)
                    .OnDelete(DeleteBehavior.Restrict);
            });

            modelBuilder.Entity<Notification>(entity =>
            {
                entity.HasOne(n => n.User)
                    .WithMany(u => u.Notifications)
                    .HasForeignKey(n => n.UserId)
                    .OnDelete(DeleteBehavior.Cascade);
            });

            modelBuilder.Entity<Favorite>(entity =>
            {
                entity.HasOne(f => f.User)
                    .WithMany(u => u.Favorites)
                    .HasForeignKey(f => f.UserId)
                    .OnDelete(DeleteBehavior.Cascade);
            });
        }
    }
}
