using EMC.BuildingBlocks.Repository;
using EMC.Domain.Entity.StockEntity;

namespace EMC.Domain.Entity.SubsidiaryEntity
{
    public class Subsidiary : BaseDomain, IEntityWithId<Guid>
    {
        public Subsidiary()
        {
            SubsidiaryEmails = new HashSet<SubsidiaryEmail>();
            SubsidiaryPhones = new HashSet<SubsidiaryPhone>();
            Storages = new HashSet<Storage>();

        }
        public Guid Id { get; set; }
        public string Name { get; set; }
        public int? AddressId { get; set; }

        public Guid CompanyId { get; set; }
        public Company Company { get; set; }

        public ICollection<SubsidiaryEmail>? SubsidiaryEmails { get; set; }
        public ICollection<SubsidiaryPhone>? SubsidiaryPhones { get; set; }

        public ICollection<Storage> Storages { get; set; }



    }
}
