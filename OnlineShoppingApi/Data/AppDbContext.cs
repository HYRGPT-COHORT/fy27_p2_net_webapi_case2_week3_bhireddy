using Microsoft.EntityFrameworkCore;
using OnlineShoppingApi.Models;

namespace OnlineShoppingApi.Data;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options)
        : base(options)
    {
    }

    public DbSet<User> Users => Set<User>();
    public DbSet<Category> Categories => Set<Category>();
    public DbSet<Product> Products => Set<Product>();
    public DbSet<CartItem> CartItems => Set<CartItem>();
    public DbSet<Order> Orders => Set<Order>();
    public DbSet<OrderDetail> OrderDetails => Set<OrderDetail>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);
        modelBuilder.Entity<Category>().HasData(
    new Category
    {
        CategoryId = 1,
        CategoryName = "Electronics"
    },
    new Category
    {
        CategoryId = 2,
        CategoryName = "Clothing"
    },
    new Category
    {
        CategoryId = 3,
        CategoryName = "Books"
    }
);

        // Seed products
        modelBuilder.Entity<Product>().HasData(
            new Product
            {
                ProductId = 1,
                ProductName = "Wireless Headphones",
                Description = "Bluetooth wireless headphones with noise cancellation.",
                Price = 2999.99m,
                AvailableQuantity = 25,
                CategoryId = 1,
                ProductUrl = "https://onlineshpp.com/products/wireless-headphones"
            },
            new Product
            {
                ProductId = 2,
                ProductName = "Smartphone",
                Description = "Modern smartphone with high-resolution display.",
                Price = 25999.99m,
                AvailableQuantity = 15,
                CategoryId = 1,
                ProductUrl = "https://onlineshpp.com/products/smartphone"
            },
            new Product
            {
                ProductId = 3,
                ProductName = "Men's Cotton T-Shirt",
                Description = "Comfortable 100% cotton T-shirt.",
                Price = 599.99m,
                AvailableQuantity = 50,
                CategoryId = 2,
                ProductUrl = "https://onlineshpp.com/products/cotton-t-shirt"
            },
            new Product
            {
                ProductId = 4,
                ProductName = "Women's Jacket",
                Description = "Warm and stylish jacket for everyday use.",
                Price = 1299.99m,
                AvailableQuantity = 20,
                CategoryId = 2,
                ProductUrl = "https://onlineshpp.com/products/womens-jacket"
            },
            new Product
            {
                ProductId = 5,
                ProductName = "C# Programming Book",
                Description = "A beginner-friendly book for learning C# programming.",
                Price = 459.99m,
                AvailableQuantity = 30,
                CategoryId = 3,
                ProductUrl = "https://onlineshpp.com/products/csharp-book"
            },
            new Product
            {
                ProductId = 6,
                ProductName = "ASP.NET Core Guide",
                Description = "Practical guide for developing ASP.NET Core Web APIs.",
                Price =769.99m,
                AvailableQuantity = 18,
                CategoryId = 3,
                ProductUrl = "https://onlineshpp.com/products/aspnet-core-guide"
            }
        );

        // Users table
        modelBuilder.Entity<User>()
            .HasIndex(user => user.Email)
            .IsUnique();

        // Categories table
        modelBuilder.Entity<Category>()
            .HasIndex(category => category.CategoryName)
            .IsUnique();

        // Products table
        modelBuilder.Entity<Product>()
            .HasIndex(product => product.ProductName)
            .IsUnique();

        modelBuilder.Entity<Product>()
            .Property(product => product.Price)
            .HasPrecision(18, 2);

        // Orders table
        modelBuilder.Entity<Order>()
            .Property(order => order.TotalAmount)
            .HasPrecision(18, 2);

        // OrderDetails table
        modelBuilder.Entity<OrderDetail>()
            .Property(detail => detail.Price)
            .HasPrecision(18, 2);

        // Prevent duplicate products in one user's cart
        modelBuilder.Entity<CartItem>()
            .HasIndex(item => new
            {
                item.UserId,
                item.ProductId
            })
            .IsUnique();

        // Product -> Category
        modelBuilder.Entity<Product>()
            .HasOne(product => product.Category)
            .WithMany(category => category.Products)
            .HasForeignKey(product => product.CategoryId)
            .OnDelete(DeleteBehavior.Restrict);

        // CartItem -> User
        modelBuilder.Entity<CartItem>()
            .HasOne(item => item.User)
            .WithMany(user => user.CartItems)
            .HasForeignKey(item => item.UserId)
            .OnDelete(DeleteBehavior.Cascade);

        // CartItem -> Product
        modelBuilder.Entity<CartItem>()
            .HasOne(item => item.Product)
            .WithMany(product => product.CartItems)
            .HasForeignKey(item => item.ProductId)
            .OnDelete(DeleteBehavior.Restrict);

        // Order -> User
        modelBuilder.Entity<Order>()
            .HasOne(order => order.User)
            .WithMany(user => user.Orders)
            .HasForeignKey(order => order.UserId)
            .OnDelete(DeleteBehavior.Restrict);

        // OrderDetail -> Order
        modelBuilder.Entity<OrderDetail>()
            .HasOne(detail => detail.Order)
            .WithMany(order => order.OrderDetails)
            .HasForeignKey(detail => detail.OrderId)
            .OnDelete(DeleteBehavior.Cascade);

        // OrderDetail -> Product
        modelBuilder.Entity<OrderDetail>()
            .HasOne(detail => detail.Product)
            .WithMany(product => product.OrderDetails)
            .HasForeignKey(detail => detail.ProductId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}
