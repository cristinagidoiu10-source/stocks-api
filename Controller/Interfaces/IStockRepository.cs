using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using api.Dtos.Stock;
using api.Models;
using Microsoft.EntityFrameworkCore.Update.Internal;

namespace api.Controller.Interfaces
{
    public interface IStockRepository
    {
        Task<List<Stocks>> GetAllAsync();
        Task<Stocks?> GetByIdAsync (int id); //FirtsOrDefault CAN BE NULL
        Task<Stocks> CreateAsync(Stocks stockModel);
        Task<Stocks?> UpdateAsync(int id, UpdateStockRequestDto stockRequestDto);
        Task<Stocks> DeleteAsync (int id);
    }

}