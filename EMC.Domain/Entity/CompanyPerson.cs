using EMC.BuildingBlocks.Repository;

namespace EMC.Domain.Entity
{
    public class CompanyPerson:BaseDomain, IEntityWithId<Guid>
    {
        public Guid Id { get; set; }
        public Guid CompanyId { get; set; }
        public Guid PersonId { get; set; } 
        public Company Company { get; set; } = null!;
        public Person Person { get; set; } = null!; 
        public ICollection<UserPersonLink> CreatedByUsers { get; set; } = new HashSet<UserPersonLink>();
        public ICollection<CompanyPersonAttributeValue> PersonAttributes{ get; set; } = new HashSet<CompanyPersonAttributeValue>();
        public ICollection<PersonKinds>? Kinds { get; set; } = new HashSet<PersonKinds>();

        public ICollection<CompanyPersonAddress>? PersonAddress { get; set; } = new HashSet<CompanyPersonAddress>();
        public ICollection<CompanyPersonEmail> PersonEmails { get; set; } = new HashSet<CompanyPersonEmail>();
        public ICollection<CompanyPersonPhone> PersonPhones { get; set; } = new HashSet<CompanyPersonPhone>();
    }
}
