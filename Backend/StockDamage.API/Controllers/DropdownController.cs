
using Microsoft.AspNetCore.Mvc;
using StockDamage.Application.Interfaces;

namespace StockDamage.API.Controllers
{
    [ApiController]
    [Route("api/dropdowns")]
    public class DropdownController : ControllerBase
    {
        private readonly IDropdownRepository _dropdownRepository;
        public DropdownController(IDropdownRepository dropdownRepository)
        {
            _dropdownRepository = dropdownRepository;
        }
        [HttpGet("godowns")]
        public async Task<IActionResult> GodownsAsync()
        {
            var godowns =  await _dropdownRepository.GetGodownsAsync();
            return Ok(godowns);
        }
        [HttpGet("items")]
        public async Task<IActionResult> ItemsAsync()
        {
            var items = await _dropdownRepository.GetItemsAsync();
            return Ok(items);
        }
        [HttpGet("currencies")]
        public async Task<IActionResult> CurrenciesAsync()
        {
            var currencies = await _dropdownRepository.GetCurrenciesAsync();
            return Ok(currencies);
        }
        [HttpGet("employees")]
        public async Task<IActionResult> EmployeesAsync()
        {
            var employees = await _dropdownRepository.GetEmployeesAsync();
            return Ok(employees);
        }
        [HttpGet("stock/{subItemCode}")]
        public async Task<IActionResult> StockAsync(string subItemCode)
        {
            var stock = await _dropdownRepository.GetStockAsync(subItemCode);
            return Ok(stock);
        }
        [HttpGet("voucher-generate")]
        public async Task<IActionResult> GenerateVoucher()
        {
            var voucherNo = await _dropdownRepository.GenerateVoucherAsync();
            return Ok(voucherNo);
        }
        
    }
}