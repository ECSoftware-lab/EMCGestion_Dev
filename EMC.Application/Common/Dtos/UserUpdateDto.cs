using EMC.BuildingBlocks.Model;

namespace EMC.Application.Common.Dtos
{
    public class UserUpdateDto : PersonUpdateDto
    {
        public Guid UserId { get; set; }

        public string UserName { get; set; } 
        public List<string>? Roles { get; set; }

        public bool IsAdmin => Roles?.Any(r => UserTypeList.AdminRoleNames.Contains(r)) ?? false;
        public bool isRoot =>  Roles?.Contains(UserType.ROOT.ToString()) ?? false;
        public bool isEmploye =>  Roles?.Any(r => UserTypeList.EmployeRoleNames.Contains(r)) ?? false;
    }

}
