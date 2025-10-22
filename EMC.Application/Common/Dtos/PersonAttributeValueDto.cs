using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EMC.Application.Common.Dtos
{
    public class PersonAttributeValueDto
    {
        public Guid AttributeDefinitionId { get; set; }
        public string Key { get; set; } = default!;
        public string Label { get; set; } = default!;
        public string Value { get; set; } = default!;
        public bool IsValid { get; set; }
        public bool IsRegister { get; set; }
        public bool Favorite { get; set; }
        public bool Status { get; set; }
    }
}
