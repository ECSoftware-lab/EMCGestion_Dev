using EMC.Domain.Entity.SubsidiaryEntity;

namespace EMC.Domain.Entity
{
    public class Phone
    { 
        public int Id { get; set; }
        public string Prefix { get; set; }
        public string Number { get; set; }
        public ICollection<SubsidiaryPhone> SubsidiaryPhone { get; set; } = new HashSet<SubsidiaryPhone>();

        public ICollection<CompanyPersonPhone> CompanyPersonPhones { get; set; } = new HashSet<CompanyPersonPhone>();
    }
}
