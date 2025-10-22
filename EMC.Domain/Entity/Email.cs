using EMC.Domain.Entity.SubsidiaryEntity;

namespace EMC.Domain.Entity
{
    public class Email
    { 

        public int Id { get; set; }
        public string Domain { get; set; }
        public string EmailName { get; set; }

        public ICollection<SubsidiaryEmail> SubsidiariesEmails { get; set; }=  new HashSet<SubsidiaryEmail>();
        public ICollection<CompanyPersonEmail> CompanyPersonEmails { get; set; } = new HashSet<CompanyPersonEmail>();
    }
}
