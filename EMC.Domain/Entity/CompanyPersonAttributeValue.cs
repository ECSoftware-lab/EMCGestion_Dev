using EMC.BuildingBlocks.Repository;

namespace EMC.Domain.Entity
{
    public class CompanyPersonAttributeValue: IEntityWithId<int>
    {
        public int Id { get; set; }
        public Guid CompanyPersonId { get; set; }
        public Guid AttributeDefinitionId { get; set; }
        public string Value { get; set; } = null!;

        public CompanyPerson CompanyPerson { get; set; } = null!;
        public CompanyPersonAttribute AttributeDefinition { get; set; } = null!;
    }
}
