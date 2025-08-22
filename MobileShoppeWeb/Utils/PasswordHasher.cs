using System;

namespace MobileShoppeWeb.Utils
{
    public static class PasswordHasher
    {
        /// <summary>Nhận biết chuỗi hash có phải BCrypt chuẩn không.</summary>
        public static bool IsBCryptHash(string? value)
        {
            if (string.IsNullOrEmpty(value)) return false;
            return value.StartsWith("$2a$") || value.StartsWith("$2b$") || value.StartsWith("$2y$");
        }

        /// <summary>Tạo hash BCrypt từ mật khẩu plain-text để lưu DB.</summary>
        /// <param name="plain">Mật khẩu gốc.</param>
        /// <param name="workFactor">Cost của BCrypt (mặc định 10).</param>
        public static string Hash(string plain, int workFactor = 10)
        {
            if (string.IsNullOrWhiteSpace(plain))
                throw new ArgumentException("Password cannot be empty.", nameof(plain));

            return BCrypt.Net.BCrypt.HashPassword(plain, workFactor);
        }

        /// <summary>
        /// Kiểm tra mật khẩu gốc có khớp với hash đã lưu không.
        /// Nếu hash chưa phải BCrypt (dữ liệu cũ), fallback so sánh plain text để cho phép đăng nhập lần đầu.
        /// </summary>
        public static bool Verify(string plain, string hash)
        {
            if (string.IsNullOrEmpty(plain) || string.IsNullOrEmpty(hash))
                return false;

            if (IsBCryptHash(hash))
                return BCrypt.Net.BCrypt.Verify(plain, hash);

            // legacy: mật khẩu trong DB là plain text
            return string.Equals(plain, hash);
        }
    }
}
