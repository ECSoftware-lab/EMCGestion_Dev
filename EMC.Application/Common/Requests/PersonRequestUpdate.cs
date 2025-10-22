namespace EMC.Application.Common.Requests
{
    public record PersonRequestUpdate
    {
        public Guid CompanyId { get; set; }
        public Guid PersonId { get; set; }
        public string FirtName { get; set; }
        public string LastName { get; set; }
        public string DocumentType { get; set; }
        public string DocumentNumber { get; set; }
        public bool Status { get; set; }
        public List<string>? Email { get; set; }
        public List<string>? Phone { get; set; }
        public List<AddresRequest>? Addres { get; set; }
        public List<PersonKindRequest>? PersonKindRequests { get; set; }
    }
      
      
}
