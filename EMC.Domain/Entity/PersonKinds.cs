using EMC.BuildingBlocks.Repository;

namespace EMC.Domain.Entity
{
    public class PersonKinds : IEntityWithId<int>
    {
         
        public int Id { get; set; }
        public Guid CompanyPersonId { get; set; }
        public CompanyPerson CompanyPerson  { get; set; }

        public int CompanyPersonTypeId { get; set; }
        public CompanyPersonType CompanyPersonType { get; set; }
        public string? PIN { get; set; }
        public bool Status { get; set; }



        //public ICollection<Sale> SalesAsSeller { get; set; } // Ventas como vendedor
        //public ICollection<Sale> SalesAsCustomer { get; set; }

        //public ICollection<Purchase> PurchaseAsBuyer { get; set; } //   como comprodor
        //public ICollection<Purchase> PurchaseAsSuppliers { get; set; }

    }
}
