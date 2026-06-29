using GymManagement.Models;
using Microsoft.EntityFrameworkCore;

namespace GymManagement.Data
{
    public class GymDbContext : DbContext
    {
        public GymDbContext(DbContextOptions<GymDbContext> options) : base(options) { }

        public DbSet<NguoiDung> NguoiDungs { get; set; }
        public DbSet<GoiTap> GoiTaps { get; set; }
        public DbSet<DangKyGoi> DangKyGois { get; set; }
        public DbSet<YeuThich> YeuThichs { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // ===== NguoiDung =====
            modelBuilder.Entity<NguoiDung>(entity =>
            {
                entity.ToTable("NguoiDung");
                entity.HasKey(e => e.MaNguoiDung);
                entity.HasIndex(e => e.TenDangNhap).IsUnique();
                entity.HasIndex(e => e.Email).IsUnique().HasFilter("[Email] IS NOT NULL");
                entity.HasIndex(e => e.SoDienThoai);
                entity.Property(e => e.VaiTro).HasDefaultValue("Member");
                entity.Property(e => e.NgayTao).HasDefaultValueSql("GETDATE()");
                entity.Property(e => e.DaXoa).HasDefaultValue(false);
                entity.HasQueryFilter(e => !e.DaXoa);
            });

            // ===== GoiTap =====
            modelBuilder.Entity<GoiTap>(entity =>
            {
                entity.ToTable("GoiTap");
                entity.HasKey(e => e.MaGoi);
                entity.Property(e => e.Gia).HasColumnType("decimal(18,0)");
                entity.Property(e => e.NgayTao).HasDefaultValueSql("GETDATE()");
                entity.Property(e => e.DaXoa).HasDefaultValue(false);
                entity.HasQueryFilter(e => !e.DaXoa);
            });

            // ===== DangKyGoi =====
            modelBuilder.Entity<DangKyGoi>(entity =>
            {
                entity.ToTable("DangKyGoi");
                entity.HasKey(e => e.MaDangKy);
                entity.Property(e => e.TongTien).HasColumnType("decimal(18,0)");
                entity.Property(e => e.TrangThai).HasDefaultValue("DangHoatDong");
                entity.Property(e => e.NgayTao).HasDefaultValueSql("GETDATE()");

                entity.HasIndex(e => e.MaHoiVien);
                entity.HasIndex(e => e.MaGoi);
                entity.HasIndex(e => e.TrangThai);

                entity.HasOne(e => e.HoiVien)
                    .WithMany(n => n.DangKyGois)
                    .HasForeignKey(e => e.MaHoiVien)
                    .OnDelete(DeleteBehavior.Restrict);

                entity.HasOne(e => e.GoiTap)
                    .WithMany(g => g.DangKyGois)
                    .HasForeignKey(e => e.MaGoi)
                    .OnDelete(DeleteBehavior.Restrict);
            });



            // ===== YeuThich =====
            modelBuilder.Entity<YeuThich>(entity =>
            {
                entity.ToTable("YeuThich");
                entity.HasKey(e => e.MaYeuThich);
                entity.HasIndex(e => new { e.MaNguoiDung, e.MaGoi }).IsUnique();
                entity.Property(e => e.NgayTao).HasDefaultValueSql("GETDATE()");

                entity.HasOne(e => e.NguoiDung)
                    .WithMany(n => n.YeuThichs)
                    .HasForeignKey(e => e.MaNguoiDung)
                    .OnDelete(DeleteBehavior.Restrict);

                entity.HasOne(e => e.GoiTap)
                    .WithMany(g => g.YeuThichs)
                    .HasForeignKey(e => e.MaGoi)
                    .OnDelete(DeleteBehavior.Restrict);
            });
        }
    }
}
