using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ProductionDomain.Entities
{
    public class City : BaseEntities
    {
        public int Id { get; set; }

        public string Title { get; set; }

        public int ProvinceId { get; set; }
        public Province Province { get; set; }
    }
}
