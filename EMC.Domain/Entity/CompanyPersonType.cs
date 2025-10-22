using EMC.BuildingBlocks.Repository;

namespace EMC.Domain.Entity
{
    public class CompanyPersonType : IEntityWithId<int>
    {
        public int Id { get; set; }
        public int PersonTypeId { get; set; }
        public PersonType PersonType { get; set; }
        public Guid CompanyId { get; set; }
        public Company Company { get; set; }
        public bool Status { get; set; }

        public ICollection<PersonKinds>? PersonKinds { get; set; } = new HashSet<PersonKinds>();

    }
}
