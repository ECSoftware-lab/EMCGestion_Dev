namespace EMC.Application.AppService.Models
{
    public class EmailAppModel
    {
        public int IdEmail { get; set; }
        public string Email { get; set; }
        public string EmailName => Email.Split('@')[0];
        public string Domain => Email.Split('@')[0]; 
        public bool IsRegister { get; set; }
        public bool Status { get; set; }
        public bool IsValid { get; set; }
        public bool Favorite { get; set; }
    }
}
