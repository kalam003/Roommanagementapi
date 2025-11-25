using Microsoft.EntityFrameworkCore;
using Roommanagement.Models;

namespace YourProject.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
        {
        }

        public DbSet<User> Tbl_Users { get; set; }
        public DbSet<Expense> Tbl_Houseexpense { get; set; }
        public DbSet<Grocery> tbl_grocery { get; set; }
        public DbSet<Calculation> Tbl_Calculation { get; set; }


        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            // Expense table mapping
            modelBuilder.Entity<Expense>(entity =>
            {
                entity.ToTable("tbl_Houseexpense");

                entity.HasKey(e => e.expense_id);

                entity.Property(e => e.expense_id)
                      .ValueGeneratedOnAdd();

                entity.Property(e => e.expense_type)
                      .HasMaxLength(100);

                entity.Property(e => e.expense_amount)
                      .HasMaxLength(50);
            });

            // Grocery table mapping
            modelBuilder.Entity<Grocery>(entity =>
            {
                entity.ToTable("tbl_grocery");

                entity.HasKey(g => g.grocery_id);

                entity.Property(g => g.grocery_id)
                      .ValueGeneratedOnAdd();

                entity.Property(g => g.total_grocery);
                entity.Property(g => g.divided_by);

                entity.Property(g => g.created_date);

                entity.Property(g => g.created_by);
            });

            // Calculation table mapping
            modelBuilder.Entity<Calculation>(entity =>
            {
                entity.ToTable("tbl_calculation");

                entity.HasKey(c => c.calculate_id);

                entity.Property(c => c.calculate_id)
                      .ValueGeneratedOnAdd();

                entity.Property(c => c.Roommate)
                      .HasMaxLength(100)
                      .IsRequired();

                entity.Property(c => c.Baserent);
                entity.Property(c => c.groceryamt);
                entity.Property(c => c.groceryperhead);
                entity.Property(c => c.reduction);
                entity.Property(c => c.pending);
                entity.Property(c => c.totalrent);
            });

        }
    }
}
