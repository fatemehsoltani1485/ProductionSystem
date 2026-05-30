using ProductionDomain.DTOs.ProductionReport;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static System.Net.Mime.MediaTypeNames;

namespace ProductionDomain.Interfaces
{
   

    public interface IProductionReportRepository
    {
        Task<List<ProductReportDto>> FilterAsync(FilterProductionReportDto dto);
    }
}
