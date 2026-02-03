
using Microsoft.AspNetCore.Mvc;
using StockDamage.Application.DTOs;
using StockDamage.Application.Interfaces;

namespace StockDamage.API.Controllers
{
    [ApiController]
    [Route("api/stock-damage")]
    public class StockDamageController : ControllerBase
    {
        private readonly IStockDamageRepository _stockDamageRepository;

        public StockDamageController(IStockDamageRepository stockDamageRepository)
        {
            _stockDamageRepository = stockDamageRepository;
            
        }
        [HttpPost("save")]
        public async Task<IActionResult> SaveAsync([FromBody]StockDamageDto dto)
        {
            

            if(dto.Details == null || !dto.Details.Any())
            {
                return BadRequest("Details cannot be empty.");
            }
            await _stockDamageRepository.SaveAsync(dto);
            return Ok(new { Message = "Stock damage record saved successfully."});
            
        }
    }
}