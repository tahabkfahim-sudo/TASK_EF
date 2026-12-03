using Microsoft.EntityFrameworkCore;
using P02_SalesDatabase.Models;


namespace P02_SalesDatabase.Data
{
    public class SalesContext : DbContext
    {
        public DbSet<Product> Products { get; set; }
        public DbSet<Customer> Customers { get; set; }
        public DbSet<Store> Stores { get; set; }
        public DbSet<Sale> Sales { get; set; }

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            optionsBuilder.UseSqlServer(
                "Server=.;Database=SalesDatabase;Trusted_Connection=True;TrustServerCertificate=True;");
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            
            modelBuilder.Entity<Product>(e =>
            {
                e.Property(p => p.Name)
                    .HasMaxLength(50)
                    .IsUnicode(true);

                e.Property(p => p.Price)
                    .HasColumnType("decimal(18,2)");

                e.Property(p => p.Description)
                    .HasMaxLength(250)
                    .HasDefaultValue("No description");
            });
            
            modelBuilder.Entity<Customer>(e =>
            {
                e.Property(c => c.Name)
                    .HasMaxLength(100)
                    .IsUnicode(true);

                e.Property(c => c.Email)
                    .HasMaxLength(80)
                    .IsUnicode(false);
            });

            
            modelBuilder.Entity<Store>(e =>
            {
                e.Property(s => s.Name)
                    .HasMaxLength(80)
                    .IsUnicode(true);
            });

            
            modelBuilder.Entity<Sale>()
                .HasOne(s => s.Product)
                .WithMany(p => p.Sales)
                .HasForeignKey(s => s.ProductId);

           
            modelBuilder.Entity<Sale>()
                .HasOne(s => s.Customer)
                .WithMany(c => c.Sales)
                .HasForeignKey(s => s.CustomerId);

            
            modelBuilder.Entity<Sale>()
                .HasOne(s => s.Store)
                .WithMany(st => st.Sales)
                .HasForeignKey(s => s.StoreId);

            modelBuilder.Entity<Sale>()
    .Property(s => s.Date)
    .HasDefaultValueSql("GETDATE()");
        }
    }
}