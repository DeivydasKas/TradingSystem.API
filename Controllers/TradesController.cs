using Microsoft.AspNetCore.Mvc;
using TradingSystem.API.Models;
using TradingSystem.API.Service;

namespace TradingSystem.API.Controllers
{
    

    [ApiController]
    [Route("api/[controller]")]
    public class TradesController : Controller
    {
        private readonly TradeService _tradeService;

        public TradesController(TradeService tradeService)
        {
            _tradeService = tradeService;
        }

        [HttpGet]
        public async Task<IActionResult> GetFilteredTrades([FromQuery] TradeFilter tradeFilter)
        {
            List<Trade> trades = await _tradeService.GetTradesAsync(tradeFilter);
            return Ok(trades);
        }

        [HttpPost("{tradeNo}/confirm")]
        public async Task<IActionResult> ConfirmTrade([FromRoute] string tradeNo)
        {
            var success = await _tradeService.ConfirmTradeAsync(tradeNo);
            if (!success)
                return BadRequest("Trade cannot be confirmed.");

            return Ok("Trade Confirmed");
        }

        [HttpGet("position-calculations")]
        public async Task<IActionResult> GetTradesForPositionCalculations([FromQuery] string? portfolio, [FromQuery] string? isin)
        {
            var tradesForCalculations = await _tradeService.GetTradesForCalculation(portfolio, isin);
            return Ok(tradesForCalculations);

        }
    }
}
