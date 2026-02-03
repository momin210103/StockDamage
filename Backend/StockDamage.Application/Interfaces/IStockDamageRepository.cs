
using StockDamage.Application.DTOs;

namespace StockDamage.Application.Interfaces
{
    public interface IStockDamageRepository
    {
        Task SaveAsync(StockDamageDto stockDamageDto);
    }
}