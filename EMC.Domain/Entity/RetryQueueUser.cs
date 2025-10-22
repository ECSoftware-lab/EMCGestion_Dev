using EMC.BuildingBlocks.Repository;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EMC.Domain.Entity
{
    public class RetryQueueUser : BaseDomain, IEntityWithId<Guid>
    {
        public Guid Id { get  ; set  ; }
        public Guid CompanyId { get  ; set  ; }

        public string json_data { get  ; set  ; } = string.Empty;
    }
}
