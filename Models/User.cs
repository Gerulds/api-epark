namespace EparkAPI.Models
{
    public class User
    {
        public int Id { get; set; }
        // Dejamos MunicipalityId por fuera por ahora para simplificar el primer registro
        public string FirstName { get; set; } = string.Empty;
        public string LastName { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public string PhoneNumber { get; set; } = string.Empty;
        public string? CurrentOtpCode { get; set; }
        public DateTime? OtpExpiration { get; set; }
        public string Role { get; set; } = "driver";
        public decimal WalletBalance { get; set; } = 0.00m;
        public bool IsActive { get; set; } = true;
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;
    }
}