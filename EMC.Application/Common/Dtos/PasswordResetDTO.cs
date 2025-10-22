namespace EMC.Application.Common.Dtos
{
    public class PasswordResetDTO
    {
        public string UserId { get; set; }
        public string Email { get; set; }
        public string Password { get; set; }
        public string ConfirmPassword { get; set; }
        public string Token { get; set; }
    }
}
