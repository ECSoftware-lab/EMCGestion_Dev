namespace EMC.Application.Common.Dtos
{
    public class UserConfiAccessDto : UserDto
    {
        public CompanyConfigurationDto CompanyConfiguration { get; set; }
        public Dictionary<string, string> Claims { get; set; }
        public SubsidiaryDto? ActiveSubsidiaryId { get; set; }
        public bool IsAccessActive { get; set; }
    }
}
