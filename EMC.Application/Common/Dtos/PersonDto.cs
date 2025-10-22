using EMC.BuildingBlocks.Dtos;

namespace EMC.Application.Common.Dtos
{
    public class PersonDto
    {
        public Guid CompanyId { get; set; }
        public Guid PersonId { get; set; }
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public string DocumentType { get; set; }
        public string DocumentNumber { get; set; }
        public string Email { get; set; }
        public string Phone { get; set; }
        public int CreateBy { get; set; }
        public string? Photo { get; set; }
        public List<AddressGenericDto>? Address { get; set; }
        public List<PersonKindsDto>? PersonKinds { get; set; }
    }
}
