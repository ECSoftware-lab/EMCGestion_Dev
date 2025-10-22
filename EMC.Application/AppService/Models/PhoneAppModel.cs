using EMC.Domain.Entity;

namespace EMC.Application.AppService.Models
{
    public class PhoneAppModel
    {
        public int IdPhone { get; set; }
        public string Prefix => Phone.Split('-')[0];
        public string Number => Phone.Split('-')[1];
        public string Phone { get; set; } //=> $"{Prefix}-{Number}";
        public bool IsRegister { get; set; }
        public bool Status { get; set; }
        public bool IsValid { get; set; }
        public bool Favorite { get; set; }
        public string Type { get; set; }
    }
}
