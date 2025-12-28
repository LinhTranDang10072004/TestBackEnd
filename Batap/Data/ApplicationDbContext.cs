using Batap.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace Batap.Data;

public class ApplicationDbContext : IdentityDbContext<User>
{
    public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
        : base(options)
    {
    }

    public DbSet<ServiceCategory> ServiceCategories { get; set; }
    public DbSet<Service> Services { get; set; }
    public DbSet<Price> Prices { get; set; }
    public DbSet<Order> Orders { get; set; }
    public DbSet<Transaction> Transactions { get; set; }
    public DbSet<Notification> Notifications { get; set; }

    protected override void OnModelCreating(ModelBuilder builder)
    {
        base.OnModelCreating(builder);

        // Configure User
        builder.Entity<User>(entity =>
        {
            entity.Property(e => e.Balance)
                .HasPrecision(18, 2);
            entity.Property(e => e.TotalDeposit)
                .HasPrecision(18, 2);
            
            // Index for payment account number
            entity.HasIndex(e => e.PaymentAccountNumber)
                .IsUnique()
                .HasFilter("[PaymentAccountNumber] IS NOT NULL");
        });

        // Configure Service
        builder.Entity<Service>(entity =>
        {
            entity.HasOne(s => s.ServiceCategory)
                .WithMany(c => c.Services)
                .HasForeignKey(s => s.ServiceCategoryId)
                .OnDelete(DeleteBehavior.Restrict);

            entity.Property(e => e.BasePrice)
                .HasPrecision(18, 2);
        });

        // Configure Price
        builder.Entity<Price>(entity =>
        {
            entity.HasOne(p => p.Service)
                .WithMany(s => s.Prices)
                .HasForeignKey(p => p.ServiceId)
                .OnDelete(DeleteBehavior.Cascade);

            entity.HasIndex(p => new { p.ServiceId, p.UserLevel })
                .IsUnique();

            entity.Property(e => e.PricePerUnit)
                .HasPrecision(18, 2);
        });

        // Configure Order
        builder.Entity<Order>(entity =>
        {
            entity.HasOne(o => o.User)
                .WithMany(u => u.Orders)
                .HasForeignKey(o => o.UserId)
                .OnDelete(DeleteBehavior.Restrict);

            entity.HasOne(o => o.Service)
                .WithMany(s => s.Orders)
                .HasForeignKey(o => o.ServiceId)
                .OnDelete(DeleteBehavior.Restrict);

            entity.Property(e => e.UnitPrice)
                .HasPrecision(18, 2);
            entity.Property(e => e.TotalPrice)
                .HasPrecision(18, 2);
        });

        // Configure Transaction
        builder.Entity<Transaction>(entity =>
        {
            entity.HasOne(t => t.User)
                .WithMany(u => u.Transactions)
                .HasForeignKey(t => t.UserId)
                .OnDelete(DeleteBehavior.Restrict);

            entity.Property(e => e.Amount)
                .HasPrecision(18, 2);
            entity.Property(e => e.BalanceBefore)
                .HasPrecision(18, 2);
            entity.Property(e => e.BalanceAfter)
                .HasPrecision(18, 2);
            
            // Index for reference code (unique)
            entity.HasIndex(e => e.ReferenceCode)
                .IsUnique()
                .HasFilter("[ReferenceCode] IS NOT NULL");
        });

        // Seed data
        SeedData(builder);
    }

    private void SeedData(ModelBuilder builder)
    {
        // Seed Service Categories
        var categories = new List<ServiceCategory>
        {
            new ServiceCategory { Id = 1, Name = "Facebook", Description = "Dịch vụ Facebook", DisplayOrder = 1 },
            new ServiceCategory { Id = 2, Name = "Tiktok", Description = "Dịch vụ Tiktok", DisplayOrder = 2 },
            new ServiceCategory { Id = 3, Name = "Instagram", Description = "Dịch vụ Instagram", DisplayOrder = 3 },
            new ServiceCategory { Id = 4, Name = "Youtube, Google", Description = "Dịch vụ Youtube, Google", DisplayOrder = 4 },
            new ServiceCategory { Id = 5, Name = "Shopee", Description = "Dịch vụ Shopee", DisplayOrder = 5 },
            new ServiceCategory { Id = 6, Name = "Telegram, Twitter", Description = "Dịch vụ Telegram, Twitter", DisplayOrder = 6 }
        };

        builder.Entity<ServiceCategory>().HasData(categories);

        // Seed Services
        var services = new List<Service>
        {
            // Facebook services
            new Service { Id = 1, ServiceCategoryId = 1, Name = "Tăng Like bài viết FB", Description = "Like bất kì bài viết công khai nào với chi phí cực rẻ", BasePrice = 30, Unit = "đ", DisplayOrder = 1 },
            new Service { Id = 2, ServiceCategoryId = 1, Name = "Tăng share bài viết FB", Description = "Bài viết bạn tiếp cận được nhiều người hơn", BasePrice = 300, Unit = "đ", DisplayOrder = 2 },
            new Service { Id = 3, ServiceCategoryId = 1, Name = "Tăng Comment FB", Description = "Seeding bán hàng, tăng độ uy tín cho bài viết", BasePrice = 250, Unit = "đ", DisplayOrder = 3 },
            new Service { Id = 4, ServiceCategoryId = 1, Name = "Tăng like cho Bình luận", Description = "Hack like cmt cho các cuộc thi ảnh...", BasePrice = 40, Unit = "đ", DisplayOrder = 4 },
            new Service { Id = 5, ServiceCategoryId = 1, Name = "Tăng mắt LiveStream", Description = "Hàng ngàn người xem liveStream tạo hiệu ứng", BasePrice = 2, Unit = "đ", DisplayOrder = 5 },
            new Service { Id = 6, ServiceCategoryId = 1, Name = "Tăng Follow FB cá nhân", Description = "Tăng độ uy tín cho nick cá nhân", BasePrice = 50, Unit = "đ", DisplayOrder = 6 },
            new Service { Id = 7, ServiceCategoryId = 1, Name = "Tăng like, follow Fanpage", Description = "Tăng độ uy tín cho Shop, tăng tỉ lệ chốt đơn", BasePrice = 50, Unit = "đ", DisplayOrder = 7 },
            new Service { Id = 8, ServiceCategoryId = 1, Name = "Tăng member Group", Description = "Tăng nhiều thành viên đẩy mạnh thương hiệu", BasePrice = 50, Unit = "đ", DisplayOrder = 8 },
            new Service { Id = 9, ServiceCategoryId = 1, Name = "Tăng view Video FB", Description = "Thêm hàng ngàn lượt xem cho video", BasePrice = 10, Unit = "đ", DisplayOrder = 9 },
            new Service { Id = 10, ServiceCategoryId = 1, Name = "Tăng đánh giá Fanpage", Description = "Tăng đánh giá, tăng uy tín cho fanpage", BasePrice = 1000, Unit = "đ", DisplayOrder = 10 },
            new Service { Id = 11, ServiceCategoryId = 1, Name = "VipLike - Like tháng", Description = "Viplike - cài một lần sử dụng 1 tháng", BasePrice = 12, Unit = "đ", DisplayOrder = 11 },
            new Service { Id = 12, ServiceCategoryId = 1, Name = "Tăng view Story", Description = "Thêm hàng ngàn lượt xem cho Story của bạn", BasePrice = 20, Unit = "đ", DisplayOrder = 12 },
            new Service { Id = 13, ServiceCategoryId = 1, Name = "Lên tích xanh FB", Description = "Dịch vụ lên tích xanh Facebook cá nhân", BasePrice = 0, Unit = "đ", DisplayOrder = 13 },
            
            // Tiktok services
            new Service { Id = 14, ServiceCategoryId = 2, Name = "Tăng like, tim Tiktok", Description = "Càng nhiều tim, càng vui", BasePrice = 30, Unit = "đ", DisplayOrder = 1 },
            new Service { Id = 15, ServiceCategoryId = 2, Name = "Tăng Follow Tiktok", Description = "Follow tăng độ trust cho nick cá nhân", BasePrice = 60, Unit = "đ", DisplayOrder = 2 },
            new Service { Id = 16, ServiceCategoryId = 2, Name = "Tăng mắt live Tiktok", Description = "Tăng mắt tiktok tạo hiệu ứng tuyệt vời", BasePrice = 6, Unit = "đ", DisplayOrder = 3 },
            new Service { Id = 17, ServiceCategoryId = 2, Name = "Tăng view Tiktok", Description = "Idol Tiktok triệu view thật đơn giản", BasePrice = 1, Unit = "đ", DisplayOrder = 4 },
            new Service { Id = 18, ServiceCategoryId = 2, Name = "Tăng comment Tiktok", Description = "Càng nhiều comment, càng nhiều tương tác", BasePrice = 300, Unit = "đ", DisplayOrder = 5 },
            new Service { Id = 19, ServiceCategoryId = 2, Name = "Tăng Save Tiktok", Description = "Follow tăng độ trust cho nick cá nhân", BasePrice = 20, Unit = "đ", DisplayOrder = 6 },
            new Service { Id = 20, ServiceCategoryId = 2, Name = "Tăng Share Tiktok", Description = "Tăng độ trust tin tưởng cho nick cá nhân", BasePrice = 30, Unit = "đ", DisplayOrder = 7 },
            
            // Instagram services
            new Service { Id = 21, ServiceCategoryId = 3, Name = "Tăng Follow Instagram", Description = "Follow tăng độ trust cho nick cá nhân", BasePrice = 95, Unit = "đ", DisplayOrder = 1 },
            new Service { Id = 22, ServiceCategoryId = 3, Name = "Tăng view Instagram", Description = "View instagram với chi phí cực rẻ", BasePrice = 3, Unit = "đ", DisplayOrder = 2 },
            new Service { Id = 23, ServiceCategoryId = 3, Name = "Tăng like, tim Instagram", Description = "Like instagram với chi phí cực rẻ", BasePrice = 40, Unit = "đ", DisplayOrder = 3 },
            new Service { Id = 24, ServiceCategoryId = 3, Name = "Tăng comment Instagram", Description = "Seeding bán hàng, tăng độ uy tín cho bài viết", BasePrice = 300, Unit = "đ", DisplayOrder = 4 },
            new Service { Id = 25, ServiceCategoryId = 3, Name = "Viplike Ins - gói tháng", Description = "Viplike Instagram - cài một lần sử dụng 1 tháng", BasePrice = 50, Unit = "đ", DisplayOrder = 5 },
            
            // Youtube, Google services
            new Service { Id = 26, ServiceCategoryId = 4, Name = "Youtube Premium", Description = "Dịch vụ Nâng cấp tài khoản Youtube Premium giá rẻ tốt nhất", BasePrice = 300000, Unit = "đ", DisplayOrder = 1 },
            new Service { Id = 27, ServiceCategoryId = 4, Name = "Tăng view, giờ xem YT", Description = "Tăng hàng ngàn lượt xem Youtube 1 cú Click", BasePrice = 50, Unit = "đ", DisplayOrder = 2 },
            new Service { Id = 28, ServiceCategoryId = 4, Name = "Tăng Like Youtube", Description = "Tăng hàng ngàn lượt like Youtube, kênh chất hơn", BasePrice = 50, Unit = "đ", DisplayOrder = 3 },
            new Service { Id = 29, ServiceCategoryId = 4, Name = "Tăng mắt LiveStream YT", Description = "Hack mắt liveStream youtube", BasePrice = 3, Unit = "đ", DisplayOrder = 4 },
            new Service { Id = 30, ServiceCategoryId = 4, Name = "Tăng Sub Youtube", Description = "Tăng follow, sub cho kênh Youtube", BasePrice = 500, Unit = "đ", DisplayOrder = 5 },
            new Service { Id = 31, ServiceCategoryId = 4, Name = "Tăng comment Youtube", Description = "Tăng comment bình luận cho youtube, seeding video", BasePrice = 200, Unit = "đ", DisplayOrder = 6 },
            new Service { Id = 32, ServiceCategoryId = 4, Name = "Tăng đánh giá GG maps", Description = "Tăng độ uy tín, bán hàng dễ dàng hơn", BasePrice = 16000, Unit = "đ", DisplayOrder = 7 },
            
            // Shopee services
            new Service { Id = 33, ServiceCategoryId = 5, Name = "Tăng like Shopee", Description = "Tăng like sản phẩm shopee, tăng vị trí tìm kiếm", BasePrice = 60, Unit = "đ", DisplayOrder = 1 },
            new Service { Id = 34, ServiceCategoryId = 5, Name = "Tăng Follow Shopee", Description = "Follow shopee bán hàng nhanh hơn", BasePrice = 90, Unit = "đ", DisplayOrder = 2 },
            
            // Telegram, Twitter services
            new Service { Id = 35, ServiceCategoryId = 6, Name = "Tăng like Twitter", Description = "Tăng like Twitter", BasePrice = 60, Unit = "đ", DisplayOrder = 1 },
            new Service { Id = 36, ServiceCategoryId = 6, Name = "Follow Twitter", Description = "Tăng Follow Twitter", BasePrice = 120, Unit = "đ", DisplayOrder = 2 },
            new Service { Id = 37, ServiceCategoryId = 6, Name = "Member/Sub Telegram", Description = "Tăng member cho group/chanel Telegram", BasePrice = 0, Unit = "đ", DisplayOrder = 3 }
        };

        builder.Entity<Service>().HasData(services);
    }
}

