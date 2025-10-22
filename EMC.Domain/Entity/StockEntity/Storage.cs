using EMC.BuildingBlocks.Repository;
using EMC.Domain.Entity.SubsidiaryEntity;

namespace EMC.Domain.Entity.StockEntity
{
    public class Storage : BaseDomain,IEntityWithId<Guid>
    {
        public Storage()
        {
            StorageProducts = new HashSet<StorageProduct>();
        }
        public Guid Id { get; set; }
        public Guid CompanyId { get; set; }
        public Guid SubsidiaryId { get; set; }
        public Subsidiary Subsidiary { get; set; }

        public Guid StorageNameId { get; set; }
        public StorageName StorageName { get; set; }

        public bool? IsLocked { get; set; }
        public ICollection<StorageProduct> StorageProducts { get; set; }
    }
}
