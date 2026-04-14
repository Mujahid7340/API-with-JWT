using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text.Json.Serialization;

namespace Practice_03.Models
{
    public class User
    {
        public int UserId { get; set; }
        [Required,StringLength(50)]
        public string Email { get; set; } = default!;
        [Required, StringLength(250)]
        public string PasswordHash { get; set; } = default!;
    }
    public class Product
    {
        public int ProductId { get; set; }
        [Required,StringLength(50)]
        public string ProductName { get; set; } = default!;
        [Required, Column(TypeName ="money")]
        public decimal Price { get; set; }
        [JsonIgnore]
        public virtual ICollection<ProductList> ProductList { get; set; }=new List<ProductList>();
    }
    public class Customer
    {
        public int CustomerId { get; set; }
        [Required, StringLength(50)]
        public string CustomerName { get; set; } = default!;
        [Required, Column(TypeName = "date")]
        public DateTime OrderDate { get; set; }
        [ StringLength(50)]
        public string Picture { get; set; } = default!;
        public bool IsPaid { get; set; }
        public virtual ICollection<ProductList> ProductList { get; set; } = new List<ProductList>();
    }
    public class ProductList
    {
        public int ProductListId { get; set; }
        [ForeignKey("Product")]
        public int ProductId { get; set; }
        [ForeignKey("Customer")]
        public int CustomerId { get; set; }
        public Product? Product { get; set; }
        [JsonIgnore]
        public Customer? Customer  { get; set; }
    }

    public record RegistrationDto(string Email, string Password);
    public record LoginDto(string Email, string Password);
    public class AppDbContext : DbContext
    {
        public AppDbContext (DbContextOptions<AppDbContext> options):base(options)
        {
            
        }
        public DbSet<Product> Products { get; set; }
        public DbSet<User> Users { get; set; }
        public DbSet<Customer> Customers { get; set; }
        public DbSet<ProductList> ProductList { get; set; }

        protected override void OnModelCreating (ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Product>().HasData
                (
                    new Product { ProductId =1, ProductName ="Mouse", Price =1200},
                    new Product { ProductId =2, ProductName ="Pen", Price =1200},
                    new Product { ProductId =3, ProductName ="Pen Drive", Price =1200},
                    new Product { ProductId = 4, ProductName = "Cable", Price = 1200 }
                );
        }
    }
}
