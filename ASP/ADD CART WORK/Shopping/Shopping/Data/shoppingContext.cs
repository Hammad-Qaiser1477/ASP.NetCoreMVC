using System;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata;
using Shopping.Models;

namespace Shopping.Data
{
    public partial class shoppingContext : DbContext
    {
        public shoppingContext()
        {
        }

        public shoppingContext(DbContextOptions<shoppingContext> options)
            : base(options)
        {
        }

        public virtual DbSet<CartDetail> CartDetails { get; set; } = null!;
        public virtual DbSet<Category> Categories { get; set; } = null!;
        public virtual DbSet<MyCart> MyCarts { get; set; } = null!;
        public virtual DbSet<Order> Orders { get; set; } = null!;
        public virtual DbSet<Orderdetail> Orderdetails { get; set; } = null!;
        public virtual DbSet<ProDetail> ProDetails { get; set; } = null!;
        public virtual DbSet<Product> Products { get; set; } = null!;
        public virtual DbSet<User> Users { get; set; } = null!;
        public virtual DbSet<UserDetail> UserDetails { get; set; } = null!;

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            if (!optionsBuilder.IsConfigured)
            {
#warning To protect potentially sensitive information in your connection string, you should move it out of source code. You can avoid scaffolding the connection string by using the Name= syntax to read it from configuration - see https://go.microsoft.com/fwlink/?linkid=2131148. For more guidance on storing connection strings, see http://go.microsoft.com/fwlink/?LinkId=723263.
                optionsBuilder.UseSqlServer("Server=.;Initial Catalog=shopping;Persist Security Info=False;User ID=sa;Password=aptech;MultipleActiveResultSets=False;Encrypt=True;TrustServerCertificate=True;Connection Timeout=30;");
            }
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<CartDetail>(entity =>
            {
                entity.HasNoKey();

                entity.ToView("cartDetail");

                entity.Property(e => e.OrderId).HasColumnName("order_id");

                entity.Property(e => e.ProDesc)
                    .HasMaxLength(50)
                    .IsUnicode(false)
                    .HasColumnName("pro_desc");

                entity.Property(e => e.ProId).HasColumnName("pro_id");

                entity.Property(e => e.ProImg)
                    .HasMaxLength(50)
                    .IsUnicode(false)
                    .HasColumnName("pro_img");

                entity.Property(e => e.ProName)
                    .HasMaxLength(50)
                    .IsUnicode(false)
                    .HasColumnName("pro_name");

                entity.Property(e => e.ProPrice).HasColumnName("pro_price");

                entity.Property(e => e.ProQty).HasColumnName("pro_qty");
            });

            modelBuilder.Entity<Category>(entity =>
            {
                entity.HasKey(e => e.CatId);

                entity.ToTable("Category");

                entity.Property(e => e.CatId).HasColumnName("cat_id");

                entity.Property(e => e.CatName)
                    .HasMaxLength(50)
                    .IsUnicode(false)
                    .HasColumnName("cat_name");
            });

            modelBuilder.Entity<MyCart>(entity =>
            {
                entity.HasKey(e => e.OrderId);

                entity.ToTable("myCart");

                entity.Property(e => e.OrderId).HasColumnName("order_id");

                entity.Property(e => e.ProIdfk).HasColumnName("pro_idfk");

                entity.Property(e => e.ProQty).HasColumnName("pro_qty");

                entity.HasOne(d => d.ProIdfkNavigation)
                    .WithMany(p => p.MyCarts)
                    .HasForeignKey(d => d.ProIdfk)
                    .HasConstraintName("FK_myCart_Product");
            });

            modelBuilder.Entity<Order>(entity =>
            {
                entity.HasOne(d => d.User)
                    .WithMany(p => p.Orders)
                    .HasForeignKey(d => d.UserId)
                    .HasConstraintName("FK_Orders_User");
            });

            modelBuilder.Entity<Orderdetail>(entity =>
            {
                entity.HasKey(e => e.OrderItemId)
                    .HasName("PK__Orderdet__57ED068127E8DF1A");

                entity.ToTable("Orderdetail");

                entity.Property(e => e.OrderIdFk).HasColumnName("OrderId_fk");

                entity.Property(e => e.Price).HasColumnType("decimal(18, 2)");

                entity.Property(e => e.ProductIdFk).HasColumnName("ProductId_fk");

                entity.HasOne(d => d.OrderIdFkNavigation)
                    .WithMany(p => p.Orderdetails)
                    .HasForeignKey(d => d.OrderIdFk)
                    .OnDelete(DeleteBehavior.ClientSetNull)
                    .HasConstraintName("FK__Orderdeta__Order__04E4BC85");

                entity.HasOne(d => d.ProductIdFkNavigation)
                    .WithMany(p => p.Orderdetails)
                    .HasForeignKey(d => d.ProductIdFk)
                    .OnDelete(DeleteBehavior.ClientSetNull)
                    .HasConstraintName("FK__Orderdeta__Produ__05D8E0BE");
            });

            modelBuilder.Entity<ProDetail>(entity =>
            {
                entity.HasNoKey();

                entity.ToView("pro_details");

                entity.Property(e => e.CatName)
                    .HasMaxLength(50)
                    .IsUnicode(false)
                    .HasColumnName("cat_name");

                entity.Property(e => e.ProDesc)
                    .HasMaxLength(50)
                    .IsUnicode(false)
                    .HasColumnName("pro_desc");

                entity.Property(e => e.ProId).HasColumnName("pro_id");

                entity.Property(e => e.ProImg)
                    .HasMaxLength(50)
                    .IsUnicode(false)
                    .HasColumnName("pro_img");

                entity.Property(e => e.ProName)
                    .HasMaxLength(50)
                    .IsUnicode(false)
                    .HasColumnName("pro_name");

                entity.Property(e => e.ProPrice).HasColumnName("pro_price");
            });

            modelBuilder.Entity<Product>(entity =>
            {
                entity.HasKey(e => e.ProId);

                entity.ToTable("Product");

                entity.Property(e => e.ProId).HasColumnName("pro_id");

                entity.Property(e => e.CatidFk).HasColumnName("catid_fk");

                entity.Property(e => e.ProDesc)
                    .HasMaxLength(50)
                    .IsUnicode(false)
                    .HasColumnName("pro_desc");

                entity.Property(e => e.ProImg)
                    .HasMaxLength(50)
                    .IsUnicode(false)
                    .HasColumnName("pro_img");

                entity.Property(e => e.ProName)
                    .HasMaxLength(50)
                    .IsUnicode(false)
                    .HasColumnName("pro_name");

                entity.Property(e => e.ProPrice).HasColumnName("pro_price");

                entity.HasOne(d => d.CatidFkNavigation)
                    .WithMany(p => p.Products)
                    .HasForeignKey(d => d.CatidFk)
                    .HasConstraintName("FK_Product_Category");
            });

            modelBuilder.Entity<User>(entity =>
            {
                entity.ToTable("User");

                entity.Property(e => e.UserId).HasColumnName("user_id");

                entity.Property(e => e.Uaddress)
                    .HasMaxLength(50)
                    .IsUnicode(false)
                    .HasColumnName("uaddress");

                entity.Property(e => e.Ucity)
                    .HasMaxLength(50)
                    .IsUnicode(false)
                    .HasColumnName("ucity");

                entity.Property(e => e.Uemail)
                    .HasMaxLength(50)
                    .IsUnicode(false)
                    .HasColumnName("uemail");

                entity.Property(e => e.Uname)
                    .HasMaxLength(50)
                    .IsUnicode(false)
                    .HasColumnName("uname");

                entity.Property(e => e.Uphone)
                    .HasMaxLength(50)
                    .IsUnicode(false)
                    .HasColumnName("uphone");

                entity.Property(e => e.Uzip).HasColumnName("uzip");
            });

            modelBuilder.Entity<UserDetail>(entity =>
            {
                entity.ToTable("userDetail");

                entity.Property(e => e.Id).HasColumnName("id");

                entity.Property(e => e.Address)
                    .HasMaxLength(50)
                    .IsUnicode(false)
                    .HasColumnName("address");

                entity.Property(e => e.City)
                    .HasMaxLength(50)
                    .IsUnicode(false)
                    .HasColumnName("city");

                entity.Property(e => e.Email)
                    .HasMaxLength(50)
                    .IsUnicode(false)
                    .HasColumnName("email");

                entity.Property(e => e.Fn)
                    .HasMaxLength(50)
                    .IsUnicode(false)
                    .HasColumnName("fn");

                entity.Property(e => e.Ln)
                    .HasMaxLength(50)
                    .IsUnicode(false)
                    .HasColumnName("ln");

                entity.Property(e => e.OrderIdfk).HasColumnName("order_idfk");

                entity.Property(e => e.Phone)
                    .HasMaxLength(50)
                    .IsUnicode(false)
                    .HasColumnName("phone");

                entity.Property(e => e.Zip).HasColumnName("zip");

                entity.HasOne(d => d.OrderIdfkNavigation)
                    .WithMany(p => p.UserDetails)
                    .HasForeignKey(d => d.OrderIdfk)
                    .HasConstraintName("FK_userDetail_myCart");
            });

            OnModelCreatingPartial(modelBuilder);
        }

        partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
    }
}
