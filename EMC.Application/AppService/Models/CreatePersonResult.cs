namespace EMC.Application.AppService.Models
{
    public class CreatePersonResult
    {
        public Guid CompanyPersonId { get; set; }
        public bool Success => CompanyPersonId != Guid.Empty;
        public List<int>? PersonTypeId { get; set; } = new();
    }
}
