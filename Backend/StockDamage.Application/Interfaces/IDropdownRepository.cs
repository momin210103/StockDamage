

using StockDamage.Application.DTOs;

namespace StockDamage.Application.Interfaces
{
    public interface IDropdownRepository
    {
        Task<List<GodownDto>> GetGodownsAsync();
        Task<List<ItemDto>> GetItemsAsync();
        Task<List<CurrencyDto>> GetCurrenciesAsync();
        Task<List<EmployeeDto>> GetEmployeesAsync();
        Task<decimal> GetStockAsync(string subItemCode);
        Task <string> GenerateVoucherAsync();
    }
}