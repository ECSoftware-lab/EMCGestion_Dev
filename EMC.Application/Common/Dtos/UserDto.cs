using EMC.BuildingBlocks.Model;

namespace EMC.Application.Common.Dtos
{
    public class UserDto 
    {
        public Guid UserId { get; set; }
        public Guid CompanyId { get; set; }
        public string UserName { get; set; }
        public bool EmailConfirmed { get; set; }
        public List<string>? Roles { get; set; }

        public bool IsAdmin => Roles?.Any(r => UserTypeList.AdminRoleNames.Contains(r)) ?? false;
        public bool isRoot =>  Roles?.Contains(UserType.ROOT.ToString()) ?? false;
        public bool isEmploye =>  Roles?.Any(r => UserTypeList.EmployeRoleNames.Contains(r)) ?? false;
         
        public DateTime CreateDate { get; set; }
        public int? ModifieBy { get; set; }
        public DateTime? ModifieDate { get; set; }
        public bool Status { get; set; } = true;
        public PersonDto personData { get; set; }

    }

}
