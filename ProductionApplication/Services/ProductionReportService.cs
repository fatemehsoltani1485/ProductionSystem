using ProductionApplication.Interface;
using ProductionDomain.DTOs.ProductionReport;
using ProductionDomain.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ProductionApplication.Services
{
  

    public class ProductionReportService : IProductionReportService
    {
        private readonly IProductionReportRepository _repository;

        public ProductionReportService(IProductionReportRepository repository)
        {
            _repository = repository;
        }

        public async Task<List<ProductReportDto>> FilterAsync(FilterProductionReportDto dto)
        {
            return await _repository.FilterAsync(dto);
        }
    }
}
