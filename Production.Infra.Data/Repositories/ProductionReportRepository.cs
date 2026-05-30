using Microsoft.EntityFrameworkCore;
using ProductionDomain.DTOs.ProductionReport;
using ProductionDomain.Interfaces;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Production.Infra.Data.Repositories
{
    public class ProductionReportRepository : IProductionReportRepository
    {
        private readonly ApplicationDBContext _context;

        public ProductionReportRepository(ApplicationDBContext context)
        {
            _context = context;
        }

        public async Task<List<ProductReportDto>> FilterAsync(FilterProductionReportDto dto)
        {
            var query = _context.ProductionReceipts
                .Include(x => x.Product)
                .Include(x => x.Order)
                .Include(x => x.Values)
                .ThenInclude(v => v.Parameter)
                .Include(x => x.Values)
                .ThenInclude(v => v.ParameterValue)
                .AsQueryable();

            if (dto.ProductId.HasValue)
                query = query.Where(x => x.ProductId == dto.ProductId.Value);

            if (dto.OrderId.HasValue)
                query = query.Where(x => x.OrderId == dto.OrderId.Value);

            if (dto.FromDate.HasValue)
                query = query.Where(x => x.Date >= dto.FromDate.Value);

            if (dto.ToDate.HasValue)
                query = query.Where(x => x.Date <= dto.ToDate.Value);

            var result = query
                .SelectMany(x => x.Values
                    .Where(v =>
                        (!dto.ParameterId.HasValue || v.ParameterId == dto.ParameterId.Value) &&
                        (!dto.ParameterValueIds.Any() || dto.ParameterValueIds.Contains(v.ParameterValueId))
                    )
                    .Select(v => new ProductReportDto
                    {
                        ProductTitle = x.Product.Title,
                        OrderTitle = x.Order.Title,
                        ParameterTitle = v.Parameter.Title,
                        ParameterValue = v.ParameterValue.Value,
                        CreatedDate = x.Date
                    })
                );

            var list = await result
                .OrderByDescending(x => x.CreatedDate)
                .ToListAsync();

            for (int i = 0; i < list.Count; i++)
                list[i].Row = i + 1;

            return list;
        }

    }
}
