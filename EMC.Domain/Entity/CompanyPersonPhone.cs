using EMC.BuildingBlocks.Repository;

namespace EMC.Domain.Entity
{
    public class CompanyPersonPhone : IEntityWithId<int>
    {

        public int Id { get; set; }
        public Guid CompanyPersonId { get; set; }
        public CompanyPerson CompanyPerson { get; set; }

        public int PhoneId { get; set; }
        public Phone Phone { get; set; }

        public bool Favorite { get; set; }
        public bool IsValid { get; set; }
        public bool Status { get; set; }
        public bool IsRegister { get; set; }
        public string Type { get; set; }
    }
}
