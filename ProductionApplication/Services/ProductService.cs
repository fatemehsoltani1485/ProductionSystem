
using ProductionDomain.Entities;
using ProductionDomain.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ProductionDomain.Interfaces.ProductionDomain.Interfaces;
using ProductionApplication.Interface;
using ProductionDomain.DTOs.ProductDto;

namespace ProductionApplication.Services
{
    public class ProductService : IProductService
    {
        private readonly IProductRepository _repo;

        public ProductService(IProductRepository repo)
        {
            _repo = repo;
        }

        public async Task<List<Product>> GetAll()
        {
            return await _repo.GetAll();
        }

       public async Task Create(ProductDto dto)
{
    var entity = new Product
    {
        Title = dto.Title,
        Code = dto.Code,
        UnitId = dto.UnitId,
        ProductParameters = dto.ProductParameters.Select(x => new ProductParameter
        {
            ParameterId = x.ParameterId,
            ValueId = x.ValueId
        }).ToList()
    };

    await _repo.Add(entity);
}





public async Task Update(int id, ProductDto dto)
{
    var p = await _repo.GetById(id);

    p.Title = dto.Title;
    p.Code = dto.Code;
    p.UnitId = dto.UnitId;

    p.ProductParameters.Clear();

    p.ProductParameters = dto.ProductParameters.Select(x => new ProductParameter
    {
        ProductId = id,
        ParameterId = x.ParameterId,
        ValueId = x.ValueId
    }).ToList();

    await _repo.Update(p);
}


        public async Task Delete(int id)
        {
            var p = await _repo.GetById(id);
            await _repo.Delete(p);
        }

        public async Task<ProductDto> GetById(int id)
        {
            var p = await _repo.GetById(id);

            return new ProductDto
            {
                Id = p.Id,
                Title = p.Title,
                Code = p.Code,
                UnitId = p.UnitId,

                ProductParameters = p.ProductParameters.Select(x => new ProductParameterDto
                {
                    ParameterId = x.ParameterId,
                    ValueId = x.ValueId,
                    // ✅ این دو تا خط رو اینجا اضافه کن:
                    ParameterTitle = x.Parameter?.Title,
                    ValueText = x.ParameterValue?.Value
                }).ToList()
            };
        }


    }
}

