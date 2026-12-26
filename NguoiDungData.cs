
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using QuanLyBaoHiem.Data;
using QuanLyBaoHiem.Models;

namespace QuanLyBaoHiem.DAL
{
    public class NguoiDungData
    {
        private readonly QuanLyBaoHiemContext _db;

        public NguoiDungData(QuanLyBaoHiemContext db)
        {
            _db = db;
        }

        // Lấy danh sách tài khoản
        public async Task<List<TaiKhoan>> LayDanhSachTaiKhoan(
            bool chiLayKhachHang = false)
        {
            IQueryable<TaiKhoan> query = _db.TaiKhoans
                .AsNoTracking()
                .Include(tk => tk.MaQuyenNavigation)
                .Where(tk => !tk.IsDeleted);

            if (chiLayKhachHang)
            {
                query = query.Where(tk =>
                    tk.MaQuyenNavigation.TenQuyen == "Khách hàng");
            }

            return await query
                .OrderBy(tk => tk.MaTk)
                .ToListAsync();
        }

        // Tìm tài khoản theo tên đăng nhập
        public TaiKhoan? TimTaiKhoan(string tenDangNhap)
        {
            return _db.TaiKhoans.FirstOrDefault(tk =>
                tk.TenDangNhap == tenDangNhap && !tk.IsDeleted);
        }

        // Tìm tài khoản theo mã
        public TaiKhoan? TimTaiKhoanTheoMa(int maTk)
        {
            return _db.TaiKhoans.FirstOrDefault(tk =>
                tk.MaTk == maTk && !tk.IsDeleted);
        }

        // Tìm tài khoản theo email
        public TaiKhoan? TimTaiKhoanTheoEmail(string email)
        {
            return _db.TaiKhoans.FirstOrDefault(tk =>
                tk.Email == email && !tk.IsDeleted);
        }

        // Kiểm tra email tồn tại
        public bool EmailTonTai(string email)
        {
            return _db.TaiKhoans.Any(tk =>
                tk.Email == email && !tk.IsDeleted);
        }

        // Tìm quyền theo tên
        public Quyen? TimQuyen(string tenQuyen)
        {
            return _db.Quyens.FirstOrDefault(q =>
                q.TenQuyen == tenQuyen && !q.IsDeleted);
        }

        // Tìm quyền theo mã
        public Quyen? TimQuyenTheoMa(int maQuyen)
        {
            return _db.Quyens.FirstOrDefault(q =>
                q.MaQuyen == maQuyen && !q.IsDeleted);
        }

        // Thêm tài khoản
        public void ThemTaiKhoan(TaiKhoan taiKhoan)
        {
            _db.TaiKhoans.Add(taiKhoan);
            _db.SaveChanges();
        }

        // Thêm refresh token
        public void ThemRefreshToken(RefreshToken token)
        {
            _db.RefreshTokens.Add(token);
            _db.SaveChanges();
        }

        // Tìm refresh token
        public RefreshToken? TimRefreshToken(string token)
        {
            return _db.RefreshTokens.FirstOrDefault(rt =>
                rt.Token == token);
        }

        // Cập nhật refresh token
        public void CapNhatRefreshToken(RefreshToken token)
        {
            _db.RefreshTokens.Update(token);
            _db.SaveChanges();
        }

        // Thêm token đặt lại mật khẩu
        public void ThemPasswordResetToken(PasswordResetToken token)
        {
            _db.PasswordResetTokens.Add(token);
            _db.SaveChanges();
        }

        // Tìm token đặt lại mật khẩu
        public PasswordResetToken? TimPasswordResetToken(string token)
        {
            return _db.PasswordResetTokens.FirstOrDefault(prt =>
                prt.Token == token);
        }

        // Cập nhật token đặt lại mật khẩu
        public void CapNhatPasswordResetToken(
            PasswordResetToken token)
        {
            _db.PasswordResetTokens.Update(token);
            _db.SaveChanges();
        }

        // Cập nhật tài khoản
        public void CapNhatTaiKhoan(TaiKhoan taiKhoan)
        {
            _db.TaiKhoans.Update(taiKhoan);
            _db.SaveChanges();
        }
    }
}
