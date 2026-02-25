using System;
using System.ComponentModel.DataAnnotations.Schema;
using System.Data.Entity;
using System.Linq;

namespace HovSedhep22.Models {
    public partial class HovSedhepDbContext : DbContext {
        public HovSedhepDbContext()
            : base("name=HovSedhepDbContext") {
        }

        public virtual DbSet<Categories> Categories { get; set; }
        public virtual DbSet<Employees> Employees { get; set; }
        public virtual DbSet<MenuItems> MenuItems { get; set; }
        public virtual DbSet<OrderDetails> OrderDetails { get; set; }
        public virtual DbSet<Orders> Orders { get; set; }
        public virtual DbSet<RestaurantTables> RestaurantTables { get; set; }
        public virtual DbSet<Transactions> Transactions { get; set; }

        protected override void OnModelCreating(DbModelBuilder modelBuilder) {
            modelBuilder.Entity<Categories>()
                .HasMany(e => e.MenuItems)
                .WithRequired(e => e.Categories)
                .WillCascadeOnDelete(false);

            modelBuilder.Entity<MenuItems>()
                .Property(e => e.Price)
                .HasPrecision(10, 2);

            modelBuilder.Entity<MenuItems>()
                .HasMany(e => e.OrderDetails)
                .WithRequired(e => e.MenuItems)
                .WillCascadeOnDelete(false);

            modelBuilder.Entity<OrderDetails>()
                .Property(e => e.Price)
                .HasPrecision(10, 2);

            modelBuilder.Entity<Orders>()
                .HasMany(e => e.OrderDetails)
                .WithRequired(e => e.Orders)
                .WillCascadeOnDelete(false);

            modelBuilder.Entity<RestaurantTables>()
                .Property(e => e.Name)
                .IsUnicode(false);
        }
    }
}
