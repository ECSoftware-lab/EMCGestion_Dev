using EMC.BuildingBlocks.Repository;

namespace EMC.Domain.Entity
{
    public class CompanyPersonAddress : BaseDomain, IEntityWithId<Guid>
    {

        public Guid Id { get; set; }
        public Guid CompanyPersonId { get; set; }
        public CompanyPerson CompanyPerson  { get; set; }
        public Guid AddressId { get; set; }

        public bool Favorite { get; set; }
        public bool IsRegister { get; set; }

         
    }
}
