using MediatR;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Talabat.Application.DTOs.Redis;
using Talabat.Application.MediatorDesignPattern.Commands.Redis;
using Talabat.Application.MediatorDesignPattern.Commands.RedisCommand;
using Talabat.Application.MediatorDesignPattern.Queries.RedisQueries;
using Talabat.Core.Entities.Redis;
using Talabat.Core.Identity;
using Talabat.Core.Interfaces;

namespace Talabat.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class BasketController : ControllerBase
    {
        private readonly IMediator _mediator;
        private readonly ILogger<BasketController> _logger;

        public BasketController(IMediator mediator, ILogger<BasketController> logger)
        {
            _mediator = mediator;
            _logger = logger;
        }


        [HttpGet("{basketId}")]
        [ProducesResponseType(typeof(BasketDto), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<ActionResult<BasketDto>> GetBasket(string basketId)
        {
            _logger.LogInformation("Getting basket with ID: {BasketId}", basketId);

            var query = new GetBasketQuery(basketId);
            var basket = await _mediator.Send(query);

            if (basket == null || string.IsNullOrEmpty(basket.Id))
                return NotFound(new { Message = $"Basket with ID {basketId} not found" });

            return Ok(basket);
        }

        [HttpGet("{basketId}/items")]
        [ProducesResponseType(typeof(List<BasketItemDto>), StatusCodes.Status200OK)]
        public async Task<ActionResult<List<BasketItemDto>>> GetBasketItems(string basketId)
        {
            var query = new GetBasketItemsQuery(basketId);
            var items = await _mediator.Send(query);
            return Ok(items);
        }

        [HttpGet("{basketId}/count")]
        [ProducesResponseType(typeof(int), StatusCodes.Status200OK)]
        public async Task<ActionResult<int>> GetBasketItemCount(string basketId)
        {
            var query = new GetBasketItemCountQuery(basketId);
            var count = await _mediator.Send(query);
            return Ok(count);
        }

        [HttpGet("{basketId}/total")]
        [ProducesResponseType(typeof(decimal), StatusCodes.Status200OK)]
        public async Task<ActionResult<decimal>> GetBasketTotal(string basketId)
        {
            var query = new GetBasketTotalQuery(basketId);
            var total = await _mediator.Send(query);
            return Ok(total);
        }

        [HttpGet("{basketId}/summary")]
        [ProducesResponseType(typeof(BasketSummaryDto), StatusCodes.Status200OK)]
        public async Task<ActionResult<BasketSummaryDto>> GetBasketSummary(string basketId)
        {
            var query = new GetBasketSummaryQuery(basketId);
            var summary = await _mediator.Send(query);
            return Ok(summary);
        }

        [HttpGet("{basketId}/exists")]
        [ProducesResponseType(typeof(bool), StatusCodes.Status200OK)]
        public async Task<ActionResult<bool>> CheckBasketExists(string basketId)
        {
            var query = new CheckBasketExistsQuery(basketId);
            var exists = await _mediator.Send(query);
            return Ok(exists);
        }
        
        [HttpPost]
        [ProducesResponseType(typeof(BasketDto), StatusCodes.Status201Created)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public async Task<ActionResult<BasketDto>> CreateBasket([FromBody] CreateBasketDto createBasketDto)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            _logger.LogInformation("Creating basket with ID: {BasketId}", createBasketDto.BasketId);

            var command = new CreateBasketCommand(createBasketDto.BasketId, createBasketDto.Items);
            var basket = await _mediator.Send(command);

            return CreatedAtAction(nameof(GetBasket), new { basketId = basket.Id }, basket);
        }
        [HttpPut("{basketId}/shipping")]
        public async Task<ActionResult<ShippingResultDto>> UpdateShipping(
     string basketId,
     [FromBody] UpdateShippingDto dto)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var command = new UpdateShippingCommand(basketId, dto);

            var result = await _mediator.Send(command);

            return Ok(result);
        }


        //[HttpPut]
        //[ProducesResponseType(typeof(BasketDto), StatusCodes.Status200OK)]
        //[ProducesResponseType(StatusCodes.Status400BadRequest)]
        //public async Task<ActionResult<BasketDto>> UpdateBasket([FromBody] UpdateBasketDto updateBasketDto)
        //{
        //    if (!ModelState.IsValid)
        //        return BadRequest(ModelState);

        //    var command = new UpdateBasketCommand(updateBasketDto);
        //    var basket = await _mediator.Send(command);

        //    return Ok(basket);
        //}

        [HttpDelete("{basketId}")]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<ActionResult> DeleteBasket(string basketId)
        {
            var command = new DeleteBasketCommand(basketId);
            var result = await _mediator.Send(command);

                if (result)
                    return Ok(new { Message = $"Basket with ID {basketId} has been deleted successfully." });
            
            return NotFound(new { Message = $"Basket with ID {basketId} not found" });
        }

        [HttpPost("{basketId}/items")]
        [ProducesResponseType(typeof(BasketDto), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public async Task<ActionResult<BasketDto>> AddItemToBasket(string basketId, [FromBody] AddItemToBasketDto addItemDto)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            try
            {
                var command = new AddItemToBasketCommand(basketId, addItemDto);
                var basket = await _mediator.Send(command);
                return Ok(basket);
            }
            catch (KeyNotFoundException ex)
            {
                return NotFound(new { Message = ex.Message });
            }
            catch (InvalidOperationException ex)
            {
                return BadRequest(new { Message = ex.Message });
            }
        }

        [HttpDelete("{basketId}/items/{itemId}")]
        [ProducesResponseType(typeof(BasketDto), StatusCodes.Status200OK)]
        public async Task<ActionResult<BasketDto>> RemoveItemFromBasket(string basketId, int itemId)
        {
            var command = new RemoveItemFromBasketCommand(basketId, itemId);
            var basket = await _mediator.Send(command);

            return Ok(basket);
        }

        [HttpPut("{basketId}/items/{itemId}/quantity")]
        [ProducesResponseType(typeof(BasketDto), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public async Task<ActionResult<BasketDto>> UpdateItemQuantity(string basketId, int itemId, [FromBody] UpdateQuantityRequest request)
        {
            if (request.Quantity < 0)
                return BadRequest(new { Message = "Quantity cannot be negative" });

            var command = new UpdateItemQuantityCommand(basketId, itemId, request.Quantity);
            var basket = await _mediator.Send(command);

            return Ok(basket);
        }

        //[HttpPost("{basketId}/clear")]
        //[ProducesResponseType(typeof(BasketDto), StatusCodes.Status200OK)]
        //public async Task<ActionResult<BasketDto>> ClearBasket(string basketId)
        //{
        //    var command = new ClearBasketCommand(basketId);
        //    var basket = await _mediator.Send(command);

        //    return Ok(basket);
        //}
    }

    public class UpdateQuantityRequest
    {
        public int Quantity { get; set; }
    }
}
