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
            return Ok(ApiResult<List<Trade>>.Ok(trades, "sucess message example"));
        }

        [HttpPost("{tradeNo}/confirm")]
        public async Task<IActionResult> ConfirmTrade([FromRoute] string tradeNo)
        {
            var success = await _tradeService.ConfirmTradeAsync(tradeNo);
            if (!success)
                return BadRequest(ApiResult<object>.Fail("Trade cannot be confirmed."));

            return Ok(ApiResult<object>.Ok("Trade Confirmed"));
        }

        [HttpGet("position-calculations")]
        public async Task<IActionResult> GetTradesForPositionCalculations([FromQuery] string? portfolio, [FromQuery] string? isin)
        {
            var tradesForCalculations = await _tradeService.GetTradesForCalculation(portfolio, isin);
            return Ok(ApiResult<List<TradeForCalculations>>.Ok(tradesForCalculations));

        }
    }
}
