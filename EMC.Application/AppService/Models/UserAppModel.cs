using EMC.BuildingBlocks.Model;

namespace EMC.Application.AppService.Models
{
    public class UserAppModel
    {
      
        public Guid UserId { get; set; }
        public string UserName { get; set; }

        public Guid PersonId { get; internal set; }//CompanyPersonId
        public PersonAppModel? Person { get; set; } = new PersonAppModel();
        public List<string> Roles { get; set; } = new();
        public string Photo { get; set; }

        public Guid CompanyId => Person?.CompanyId ?? Guid.Empty;
        public string FirstName => Person?.FirstName ?? string.Empty;
        public string LastName => Person?.LastName ?? string.Empty;

        public int IdEmployed => Person?.IdEmployed ?? 0;
        public string PIN => Person?.PIN ?? string.Empty;
        public int IdCustomer => Person?.IdCustomer ?? 0;
        public bool IsActive => Person?.Status ?? false;
        public bool IsAdmin => Roles?.Any(r => UserTypeList.AdminRoleNames.Contains(r)) ?? false;
        public bool IsRoot => Roles?.Contains(UserType.ROOT.ToString()) ?? false;
        public bool IsEmploye => Roles?.Any(r => UserTypeList.EmployeRoleNames.Contains(r)) ?? false;

        public bool IsMember => IsAdmin || IsRoot || IsEmploye;
      

       

        public EmailAppModel? EmailCreate => Person?.Emails?.FirstOrDefault(r => r.IsRegister);
        public PhoneAppModel? PhoneCreate => Person?.Phones?.FirstOrDefault(r => r.IsRegister);

    }

}
