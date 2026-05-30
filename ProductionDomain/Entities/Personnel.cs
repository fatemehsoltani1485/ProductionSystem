using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ProductionDomain.Entities
{
    public class Personnel : BaseEntities
    {
        public int Id { get; set; }

        public string Title { get; set; }

        public int Code { get; set; }

        public string  Mobile { get; set; }

        public string Address { get; set; }

        public int ProvinceId { get; set; }
        public Province Province { get; set; }

        public int CityId { get; set; }
        public City City { get; set; }
    }
}
