using System;

namespace ECommerce1.DTOs.Auth
{
    public class LoginRequest
    {
        // --- Dữ liệu Client gửi lên ---
        public string Username { get; set; }
        public string Password { get; set; }

        // --- Dữ liệu Server trả về (Thêm theo yêu cầu) ---
        public string? Token { get; set; }
        public string? RefreshToken { get; set; }
        public Guid? Id { get; set; }
        public string? Role { get; set; }
    }
}