using GymManagement.Models;
using Microsoft.EntityFrameworkCore;
using System.Security.Cryptography;
using System.Text;

namespace GymManagement.Data
{
    public static class SeedData
    {
        public static async Task InitializeAsync(IServiceProvider serviceProvider)
        {
            using var context = new GymDbContext(
                serviceProvider.GetRequiredService<DbContextOptions<GymDbContext>>());

            await context.Database.MigrateAsync();

            // Only seed if DB is empty
            if (await context.NguoiDungs.IgnoreQueryFilters().AnyAsync())
                return;

            // ===== 1. Seed GoiTap (5 gói) =====
            var goiTaps = new List<GoiTap>
            {
                new() { TenGoi = "Gói 1 tháng", ThoiHan = 1, Gia = 500000, MoTa = "Gói tập cơ bản 1 tháng, sử dụng toàn bộ thiết bị" },
                new() { TenGoi = "Gói 3 tháng", ThoiHan = 3, Gia = 1200000, MoTa = "Gói tập 3 tháng, tiết kiệm 20% so với gói tháng" },
                new() { TenGoi = "Gói 6 tháng", ThoiHan = 6, Gia = 2000000, MoTa = "Gói tập 6 tháng, tiết kiệm 33% so với gói tháng" },
                new() { TenGoi = "Gói 1 năm", ThoiHan = 12, Gia = 3500000, MoTa = "Gói tập 1 năm, tiết kiệm 42% so với gói tháng" },
                new() { TenGoi = "Gói VIP", ThoiHan = 12, Gia = 6000000, MoTa = "Gói VIP 1 năm, bao gồm PT cá nhân và locker riêng" }
            };
            context.GoiTaps.AddRange(goiTaps);
            await context.SaveChangesAsync();

            // ===== 2. Seed NguoiDung (1 Admin + 50 Member) =====
            var nguoiDungs = new List<NguoiDung>();

            // Admin account
            nguoiDungs.Add(new NguoiDung
            {
                TenDangNhap = "admin",
                MatKhau = HashPassword("admin123"),
                HoTen = "Quản trị viên",
                NgaySinh = new DateTime(1990, 1, 15),
                GioiTinh = "Nam",
                SoDienThoai = "0901234567",
                Email = "admin@gym.com",
                VaiTro = "Admin"
            });

            // 50 Members
            var hoVN = new[] { "Nguyễn", "Trần", "Lê", "Phạm", "Hoàng", "Huỳnh", "Phan", "Vũ", "Võ", "Đặng" };
            var tenDemVN = new[] { "Văn", "Thị", "Đức", "Minh", "Thanh", "Quốc", "Hữu", "Ngọc", "Anh", "Tuấn" };
            var tenVN = new[] { "An", "Bình", "Cường", "Dũng", "Em", "Phúc", "Giang", "Hải", "Khoa", "Linh",
                                "Mai", "Nam", "Oanh", "Phong", "Quân", "Sơn", "Thảo", "Uyên", "Việt", "Xuân",
                                "Yến", "Đạt", "Hùng", "Lan", "Tâm" };

            var random = new Random(42); // Fixed seed for reproducibility

            for (int i = 1; i <= 50; i++)
            {
                var ho = hoVN[random.Next(hoVN.Length)];
                var tenDem = tenDemVN[random.Next(tenDemVN.Length)];
                var ten = tenVN[random.Next(tenVN.Length)];
                var gioiTinh = random.Next(2) == 0 ? "Nam" : "Nữ";

                nguoiDungs.Add(new NguoiDung
                {
                    TenDangNhap = $"member{i:D2}",
                    MatKhau = HashPassword("member123"),
                    HoTen = $"{ho} {tenDem} {ten}",
                    NgaySinh = new DateTime(1985 + random.Next(20), random.Next(1, 13), random.Next(1, 29)),
                    GioiTinh = gioiTinh,
                    SoDienThoai = $"09{random.Next(10000000, 99999999):D8}",
                    Email = $"member{i:D2}@gmail.com",
                    VaiTro = "Member"
                });
            }

            context.NguoiDungs.AddRange(nguoiDungs);
            await context.SaveChangesAsync();

            // ===== 3. Seed DangKyGoi (70: 45 đang hoạt động + 25 hết hạn) =====
            var members = await context.NguoiDungs
                .IgnoreQueryFilters()
                .Where(n => n.VaiTro == "Member")
                .OrderBy(n => n.MaNguoiDung)
                .ToListAsync();

            var goiTapList = await context.GoiTaps.IgnoreQueryFilters().ToListAsync();
            var dangKyGois = new List<DangKyGoi>();

            // 25 hết hạn (cho 25 member đầu tiên - đăng ký cũ)
            for (int i = 0; i < 25; i++)
            {
                var goi = goiTapList[random.Next(goiTapList.Count)];
                var ngayBatDau = DateTime.Today.AddDays(-random.Next(120, 365));
                dangKyGois.Add(new DangKyGoi
                {
                    MaHoiVien = members[i].MaNguoiDung,
                    MaGoi = goi.MaGoi,
                    NgayBatDau = ngayBatDau,
                    NgayKetThuc = ngayBatDau.AddDays(goi.ThoiHan * 30),
                    TongTien = goi.Gia,
                    TrangThai = "HetHan"
                });
            }

            // 45 đang hoạt động (cho 45 member)
            for (int i = 0; i < 45; i++)
            {
                var goi = goiTapList[random.Next(goiTapList.Count)];
                var ngayBatDau = DateTime.Today.AddDays(-random.Next(1, 60));
                dangKyGois.Add(new DangKyGoi
                {
                    MaHoiVien = members[i].MaNguoiDung,
                    MaGoi = goi.MaGoi,
                    NgayBatDau = ngayBatDau,
                    NgayKetThuc = ngayBatDau.AddDays(goi.ThoiHan * 30),
                    TongTien = goi.Gia,
                    TrangThai = "DangHoatDong"
                });
            }

            context.DangKyGois.AddRange(dangKyGois);
            await context.SaveChangesAsync();



            // ===== 7. Seed YeuThich (20+) =====
            var yeuThichs = new List<YeuThich>();
            var usedPairs = new HashSet<(int, int)>();

            for (int i = 0; i < 25; i++)
            {
                var member = members[random.Next(members.Count)];
                var goi = goiTapList[random.Next(goiTapList.Count)];
                var pair = (member.MaNguoiDung, goi.MaGoi);

                if (usedPairs.Contains(pair)) continue;
                usedPairs.Add(pair);

                yeuThichs.Add(new YeuThich
                {
                    MaNguoiDung = member.MaNguoiDung,
                    MaGoi = goi.MaGoi
                });
            }
            context.YeuThichs.AddRange(yeuThichs);
            await context.SaveChangesAsync();
        }

        private static string HashPassword(string password)
        {
            using var sha256 = SHA256.Create();
            var bytes = sha256.ComputeHash(Encoding.UTF8.GetBytes(password));
            return Convert.ToBase64String(bytes);
        }
    }
}
