namespace EparkAPI.DTOs
{
    public class VerifyOtpDto
    {
        public string Identifier { get; set; } = string.Empty;
        public string Code { get; set; } = string.Empty;
    }
}