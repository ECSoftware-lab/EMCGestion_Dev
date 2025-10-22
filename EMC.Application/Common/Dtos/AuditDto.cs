using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EMC.Application.Common.Dtos
{
    public class AuditDto
    {
        public int CreateBy { get; set; }
        public DateTime CreateDate { get; set; }
        public int? ModifieBy { get; set; }
        public DateTime? ModifieDate { get; set; }
        public bool Status { get; set; } = true;
    }
}
