using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ProductionDomain.Entities
{
    public class Province : BaseEntities
    {
        public int Id { get; set; }

        public string Title { get; set; }

        public List<City> Cities { get; set; }
    }
}
