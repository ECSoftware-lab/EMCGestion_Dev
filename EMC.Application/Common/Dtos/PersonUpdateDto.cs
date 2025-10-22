using EMC.BuildingBlocks.Dtos;

namespace EMC.Application.Common.Dtos
{
    public class PersonUpdateDto
    {
        public Guid CompanyId { get; set; }
        public Guid PersonId { get; set; }
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public string DocumentType { get; set; }
        public string DocumentNumber { get; set; }
        public List<string> Email { get; set; }
        public List<string> Phone { get; set; }
        public int UpdateBy { get; set; }
        public string? Photo { get; set; }
        public List<AddressGenericDto>? Address { get; set; }
        public List<PersonKindsDto>? PersonKinds { get; set; }
    }
}
