using EMC.BuildingBlocks.Repository;

namespace EMC.Domain.Entity.StockEntity
{
    public class StorageProduct : BaseDomain, IEntityWithId<Guid>
    {
        
        public Guid Id { get; set; }
        public Guid StorageId { get; set; }
        public Storage Storage { get; set; }


        public int ProductId { get; set; }

        public decimal TotalEntered { get; set; }
        public decimal TotalUsed { get; set; }
        public decimal Reserved { get; set; }
        public decimal CurrentStock { get; set; }
        public bool? IsLocked { get; set; }



    }
}
