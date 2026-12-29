using api.Controller.Interfaces;
using api.Data;
using api.Dtos.Stock;
using api.Models;
using Microsoft.EntityFrameworkCore;

namespace api.Controller.Repository
{
    public class StockRepository : IStockRepository
    {
        private readonly ApplicationDBContext _context;

        public StockRepository(ApplicationDBContext context)
        {
            _context = context;
        }

        public  async Task<Stocks> CreateAsync(Stocks stockModel)
        {
            await _context.Stocks.AddAsync(stockModel);
            await _context.SaveChangesAsync();
            return stockModel;
        }

#pragma warning disable CS8613 // Nullability of reference types in return type doesn't match implicitly implemented member.

        public async Task<Stocks?> DeleteAsync(int id)
#pragma warning restore CS8613 // Nullability of reference types in return type doesn't match implicitly implemented member.

        {
            var stockModel = await _context.Stocks.FirstOrDefaultAsync(x => x.ID == id);

            if(stockModel == null)
            {
                return null;
            }

            _context.Stocks.Remove(stockModel);
            await _context.SaveChangesAsync();
            return stockModel;
        }


        public async Task<List<Stocks>> GetAllAsync()
        {
            return await _context.Stocks.ToListAsync();
        }

        public async Task<Stocks?> GetByIdAsync(int id)
        {
            return await  _context.Stocks.FindAsync(id);
        }

        public async Task<Stocks?> UpdateAsync(int id, UpdateStockRequestDto stockRequestDto)
        {
            var existingStock = await _context.Stocks.FirstOrDefaultAsync(x => x.ID == id);

            if(existingStock == null)
            {
                return null;
            }

             existingStock.Symbol = stockRequestDto.Symbol;
            existingStock.CompanyName = stockRequestDto.CompanyName;
            existingStock.Purchase = stockRequestDto.Purchase;
            existingStock.Dividend = stockRequestDto.Dividend;
            existingStock.Industry = stockRequestDto.Industry;
            existingStock.MarketCap = stockRequestDto.MarketCap;

            await _context.SaveChangesAsync();

            return existingStock;
        }

    }
}
