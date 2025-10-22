using EMC.BuildingBlocks.Repository;

namespace EMC.Domain.Entity
{
    public class CompanyPersonEmail: IEntityWithId<int>
    {

        public int Id { get; set; }
        public Guid CompanyPersonId { get; set; }
        public CompanyPerson CompanyPerson { get; set; } // sepuede repetir una person puede tener muchos emails

        public int EmailId { get; set; }
        public Email Email { get; set; }    //no puede repetir para la misma CompanyPerson 

        public bool Favorite { get; set; }
        public bool IsValid { get; set; }
        public bool Status { get; set; }
        public bool IsRegister { get; set; }
    }
}
