
using Delivery.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace Delivery.Data;

public class ApplicationDbContext : IdentityDbContext<ApplicationUser, IdentityRole<Guid>, Guid>
{
    public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
        : base(options)
    {
    }

    // 1. Users & Auth
    public DbSet<UserAddress> UserAddresses { get; set; }
    public DbSet<PartnerApplication> PartnerApplications { get; set; }
    public DbSet<Notification> Notifications { get; set; }

    // 2. Restaurants & Menu
    public DbSet<Restaurant> Restaurants { get; set; }
    public DbSet<RestaurantStaff> RestaurantStaffs { get; set; }
    public DbSet<Category> Categories { get; set; }
    public DbSet<MenuItem> MenuItems { get; set; }
    public DbSet<ItemVariant> ItemVariants { get; set; }
    public DbSet<ItemAddOn> ItemAddOns { get; set; }

    // 3. Shopping Cart
    public DbSet<Cart> Carts { get; set; }
    public DbSet<CartItem> CartItems { get; set; }
    public DbSet<CartItemAddOn> CartItemAddOns { get; set; }

    // 4. Orders, Financials & Coupons
    public DbSet<Order> Orders { get; set; }
    public DbSet<OrderItem> OrderItems { get; set; }
    public DbSet<OrderStatusLog> OrderStatusLogs { get; set; }
    public DbSet<OrderFinancial> OrderFinancials { get; set; }
    public DbSet<OrderItemAddOn> OrderItemAddOns { get; set; }
    public DbSet<Coupon> Coupons { get; set; }
    public DbSet<Payment> Payments { get; set; }
    public DbSet<OrderCancellation> OrderCancellations { get; set; }
    public DbSet<CouponUsage> CouponUsages { get; set; }
    public DbSet<Refund> Refunds { get; set; }

    // 5. Delivery & Reviews
    public DbSet<Courier> Couriers { get; set; }
    public DbSet<RestaurantCourier> RestaurantCouriers { get; set; }
    public DbSet<CourierOrderOffer> CourierOrderOffers { get; set; }
    public DbSet<Review> Reviews { get; set; }


    protected override void OnModelCreating(ModelBuilder builder)
    {
        base.OnModelCreating(builder);

        // 1. Decimal Precision Configuration
        foreach (var property in builder.Model.GetEntityTypes()
            .SelectMany(t => t.GetProperties())
            .Where(p => p.ClrType == typeof(decimal) ||
                        p.ClrType == typeof(decimal?)))
        {
            property.SetPrecision(10);
            property.SetScale(2);
        }

        // Location Precision
        builder.Entity<UserAddress>()
            .Property(u => u.Latitude)
            .HasPrecision(9, 6);

        builder.Entity<UserAddress>()
            .Property(u => u.Longitude)
            .HasPrecision(9, 6);


        // 2. Users & Auth

        builder.Entity<ApplicationUser>()
            .HasIndex(u => u.Email)
            .IsUnique();

        builder.Entity<ApplicationUser>()
            .HasIndex(u => u.PhoneNumber)
            .IsUnique();

        builder.Entity<UserAddress>()
            .HasOne(u => u.User)
            .WithMany(u => u.Addresses)
            .HasForeignKey(u => u.UserId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.Entity<PartnerApplication>()
            .HasOne(p => p.User)
            .WithMany()
            .HasForeignKey(p => p.UserId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.Entity<Notification>()
            .HasOne(n => n.User)
            .WithMany(u => u.Notifications)
            .HasForeignKey(n => n.UserId)
            .OnDelete(DeleteBehavior.Cascade);


        // 3. Restaurants & Menu

        builder.Entity<Restaurant>()
            .HasOne(r => r.Owner)
            .WithMany()
            .HasForeignKey(r => r.OwnerUserId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.Entity<RestaurantStaff>()
            .HasOne(s => s.Restaurant)
            .WithMany(r => r.Staff)
            .HasForeignKey(s => s.RestaurantId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.Entity<RestaurantStaff>()
            .HasOne(s => s.User)
            .WithMany()
            .HasForeignKey(s => s.UserId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.Entity<Category>()
            .HasOne(c => c.Restaurant)
            .WithMany(r => r.Categories)
            .HasForeignKey(c => c.RestaurantId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.Entity<MenuItem>()
            .HasOne(m => m.Category)
            .WithMany()
            .HasForeignKey(m => m.CategoryId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.Entity<ItemVariant>()
            .HasOne(v => v.MenuItem)
            .WithMany(m => m.Variants)
            .HasForeignKey(v => v.MenuItemId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.Entity<ItemAddOn>()
            .HasOne(a => a.MenuItem)
            .WithMany(m => m.AddOns)
            .HasForeignKey(a => a.MenuItemId)
            .OnDelete(DeleteBehavior.Cascade);


        // 4. Shopping Cart

        builder.Entity<Cart>()
            .HasOne(c => c.User)
            .WithOne()
            .HasForeignKey<Cart>(c => c.UserId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.Entity<Cart>()
            .HasOne(c => c.Restaurant)
            .WithMany()
            .HasForeignKey(c => c.RestaurantId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.Entity<CartItem>()
            .HasOne(i => i.Cart)
            .WithMany(c => c.Items)
            .HasForeignKey(i => i.CartId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.Entity<CartItem>()
            .HasOne(i => i.MenuItem)
            .WithMany()
            .HasForeignKey(i => i.MenuItemId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.Entity<CartItem>()
            .HasOne(i => i.Variant)
            .WithMany()
            .HasForeignKey(i => i.VariantId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.Entity<CartItemAddOn>()
            .HasOne(a => a.CartItem)
            .WithMany(i => i.AddOns)
            .HasForeignKey(a => a.CartItemId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.Entity<CartItemAddOn>()
            .HasOne(a => a.AddOn)
            .WithMany()
            .HasForeignKey(a => a.AddOnId)
            .OnDelete(DeleteBehavior.Restrict);


        // 5. Orders, Financials & Coupons

        builder.Entity<Order>()
            .HasOne(o => o.User)
            .WithMany()
            .HasForeignKey(o => o.UserId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.Entity<Order>()
            .HasOne(o => o.Restaurant)
            .WithMany()
            .HasForeignKey(o => o.RestaurantId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.Entity<Order>()
            .HasOne(o => o.DeliveryAddress)
            .WithMany()
            .HasForeignKey(o => o.DeliveryAddressId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.Entity<Order>()
            .HasOne(o => o.Coupon)
            .WithMany()
            .HasForeignKey(o => o.CouponId)
            .OnDelete(DeleteBehavior.SetNull);

        builder.Entity<OrderItem>()
            .HasOne(i => i.Order)
            .WithMany(o => o.OrderItems)
            .HasForeignKey(i => i.OrderId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.Entity<OrderItem>()
            .HasOne(i => i.MenuItem)
            .WithMany()
            .HasForeignKey(i => i.MenuItemId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.Entity<OrderItem>()
            .HasOne(i => i.Variant)
            .WithMany()
            .HasForeignKey(i => i.VariantId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.Entity<OrderStatusLog>()
            .HasOne(l => l.Order)
            .WithMany(o => o.StatusLogs)
            .HasForeignKey(l => l.OrderId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.Entity<OrderStatusLog>()
            .HasOne(l => l.ChangedByUser)
            .WithMany()
            .HasForeignKey(l => l.ChangedByUserId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.Entity<OrderFinancial>()
            .HasOne(f => f.Order)
            .WithOne(o => o.Financial)
            .HasForeignKey<OrderFinancial>(f => f.OrderId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.Entity<OrderItemAddOn>()
            .HasOne(a => a.OrderItem)
            .WithMany(i => i.AddOns)
            .HasForeignKey(a => a.OrderItemId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.Entity<OrderItemAddOn>()
            .HasOne(a => a.AddOn)
            .WithMany()
            .HasForeignKey(a => a.AddOnId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.Entity<Coupon>()
            .HasIndex(c => c.Code)
            .IsUnique();

        builder.Entity<Payment>()
            .HasOne(p => p.Order)
            .WithMany(o => o.Payments)
            .HasForeignKey(p => p.OrderId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.Entity<OrderCancellation>()
            .HasOne(c => c.Order)
            .WithOne(o => o.Cancellation)
            .HasForeignKey<OrderCancellation>(c => c.OrderId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.Entity<OrderCancellation>()
            .HasOne(c => c.CancelledByUser)
            .WithMany()
            .HasForeignKey(c => c.CancelledByUserId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.Entity<CouponUsage>()
            .HasOne(u => u.Coupon)
            .WithMany()
            .HasForeignKey(u => u.CouponId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.Entity<CouponUsage>()
            .HasOne(u => u.User)
            .WithMany()
            .HasForeignKey(u => u.UserId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.Entity<Refund>()
            .HasOne(r => r.Payment)
            .WithMany()
            .HasForeignKey(r => r.PaymentId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.Entity<Refund>()
            .HasOne(r => r.Order)
            .WithMany()
            .HasForeignKey(r => r.OrderId)
            .OnDelete(DeleteBehavior.Restrict);


        // 6. Delivery & Reviews

        builder.Entity<Courier>()
            .HasOne(c => c.User)
            .WithOne()
            .HasForeignKey<Courier>(c => c.UserId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.Entity<RestaurantCourier>()
            .HasKey(rc => new { rc.RestaurantId, rc.CourierId });

        builder.Entity<RestaurantCourier>()
            .HasOne(rc => rc.Restaurant)
            .WithMany()
            .HasForeignKey(rc => rc.RestaurantId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.Entity<RestaurantCourier>()
            .HasOne(rc => rc.Courier)
            .WithMany()
            .HasForeignKey(rc => rc.CourierId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.Entity<CourierOrderOffer>()
            .HasOne(o => o.Order)
            .WithMany()
            .HasForeignKey(o => o.OrderId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.Entity<CourierOrderOffer>()
            .HasOne(o => o.Courier)
            .WithMany()
            .HasForeignKey(o => o.CourierId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.Entity<Review>()
            .HasOne(r => r.Order)
            .WithMany()
            .HasForeignKey(r => r.OrderId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.Entity<Review>()
            .HasOne(r => r.User)
            .WithMany()
            .HasForeignKey(r => r.UserId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.Entity<Review>()
            .HasOne(r => r.Restaurant)
            .WithMany()
            .HasForeignKey(r => r.RestaurantId)
            .OnDelete(DeleteBehavior.Restrict);
    }

}

