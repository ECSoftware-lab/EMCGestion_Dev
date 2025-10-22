using EMC.BuildingBlocks.Repository;

namespace EMC.Domain.Entity
{
    public class PersonAudit : IEntityWithId<int>
    {
        public int Id { get; set; }
        public int PersonId { get; set; }
        public string AuxTableName { get; set; }
        public int AuxTableId { get; set; }
        public int? ModifieBy { get; set; }
        public DateTime? ModifieDate { get; set; }
        public string AuditOld { get; set; } //guarda un json u objeto del estado anterior 
        public string AuditNew { get; set; }
    }
}
