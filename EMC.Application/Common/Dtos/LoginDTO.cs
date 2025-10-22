namespace EMC.Application.Common.Dtos
{
    public class LoginDTO
    { 
        public string Email { get; set; } = null!;
        public string Password { get; set; } = null!;
        public bool KeepLoggedIN { get; set; }

    }
}
