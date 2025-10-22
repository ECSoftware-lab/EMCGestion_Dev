using EMC.BuildingBlocks.Model;

namespace EMC.Application.Common.Dtos
{
    public class UserCreateDto
    {
        public Guid UserId { get; set; } 
        public string UserName { get; set; }
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public bool EmailConfirmed { get; set; } 
         
         
        public DateTime CreateDate { get; set; } 
        public bool Status { get; set; } = true;
        public string Email { get; set; }

    }

}
