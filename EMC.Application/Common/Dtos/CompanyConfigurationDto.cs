namespace EMC.Application.Common.Dtos
{
    public class CompanyConfigurationDto
    {
        public int CompanyId { get; set; }
        public Dictionary<string, string> CompanyConfigurations { get; set; } = new();
    }
}
