using EMC.BuildingBlocks.Repository;

namespace EMC.Domain.Entity.StockEntity
{
    public class StorageName : BaseDomain, IEntityWithId<Guid>
    {
        public StorageName()
        {
            Storages = new HashSet<Storage>();
        }
        public Guid Id { get; set; }
        public Guid CompanyId { get; set; }
        public string Name { get; set; }

        public ICollection<Storage> Storages { get; set; }

    }
}
