using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Production.Infra.Data;
using ProductionApplication.Interface;
using ProductionDomain.DTOs.ProductionReceiptDto;
using ProductionDomain.Entities;
using ProductionDomain.Interfaces;

namespace ProductionApplication.Services
{
    public class ProductionReceiptService : IProductionReceiptService
    {
        private readonly IProductionReceiptRepository _repo;
        private readonly ApplicationDBContext _context;

        public ProductionReceiptService(
            IProductionReceiptRepository repo,
            ApplicationDBContext context)
        {
            _repo = repo;
            _context = context;
        }

        public async Task<List<ProductionReceipt>> GetAll()
        {
            return await _repo.GetAll();
        }

        public async Task<ProductionReceiptDto> GetById(int id)
        {
            var entity = await _repo.GetById(id);

            return new ProductionReceiptDto
            {
                Id = entity.Id,
                OrderId = entity.OrderId,
                ProductId = entity.ProductId,
                Barcode = entity.Barcode,
                Date = entity.Date,
                SelectedValueIds = entity.Values
                    .Select(x => x.ParameterValueId)
                    .ToList()
            };
        }

        public async Task Create(ProductionReceiptDto dto)
        {
            var receipt = new ProductionReceipt
            {
                OrderId = dto.OrderId,
                ProductId = dto.ProductId,

                // 🔥 اینجا بارکد ساخته میشه
                Barcode = GenerateBarcode(),

                Date = dto.Date,
                Values = new List<ProductionReceiptValue>()
            };

            foreach (var item in dto.SelectedValueIds)
            {
                var value = await _context.ParameterValues.FindAsync(item);

                receipt.Values.Add(new ProductionReceiptValue
                {
                    ParameterId = value.ParameterId,
                    ParameterValueId = value.Id
                });
            }

            await _repo.Add(receipt);
        }

        public async Task Update(int id, ProductionReceiptDto dto)
        {
            var receipt = await _repo.GetById(id);

            receipt.OrderId = dto.OrderId;
            receipt.ProductId = dto.ProductId;

           
            receipt.Date = dto.Date;

            _context.ProductionReceiptValues.RemoveRange(receipt.Values);

            receipt.Values = new List<ProductionReceiptValue>();

            foreach (var item in dto.SelectedValueIds)
            {
                var value = await _context.ParameterValues.FindAsync(item);

                receipt.Values.Add(new ProductionReceiptValue
                {
                    ParameterId = value.ParameterId,
                    ParameterValueId = value.Id
                });
            }

            await _repo.Update(receipt);
        }

        public async Task Delete(int id)
        {
            var entity = await _repo.GetById(id);

            if (entity == null)
                return;

            await _repo.Delete(entity);
        }

        // 🔥 BARCODE GENERATOR (اضافه شد)
        private string GenerateBarcode()
        {
            return Guid.NewGuid().ToString("N")[..12].ToUpper();
        }
    }
}