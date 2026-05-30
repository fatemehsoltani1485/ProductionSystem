using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ProductionDomain.Entities
{
    public class BaseEntities
    {
        [Key]
        public int Id { get; set; }
        public DateTime  CreatData  { get; set; }
        public bool IsDeleted { get; set; }
    }
}
