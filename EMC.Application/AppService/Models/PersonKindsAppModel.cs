namespace EMC.Application.AppService.Models
{
    public class PersonKindsAppModel
    {
        public int PersonKindId { get; set; }
        public int CompanyPersonTypeId { get; set; }
        public int PersonTypeId { get; set; }
        public string Valor { get; set; }
        public Guid CompanyId { get; set; }
        public bool Status { get; internal set; }
        public string? PIN { get; internal set; }
    }
}
