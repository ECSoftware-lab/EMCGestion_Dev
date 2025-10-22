namespace EMC.Application.AppService.Models
{
    public class PersonAttributeAppModel
    {
        public int AttributeDefinitionId { get; set; }
        public string Key { get; set; } = default!; 
        public string Label { get; set; } = default!;
        public string Value { get; set; } = default!; 
        public string Type { get;  set; }
    }
}
