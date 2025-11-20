using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Talabat.Application.DTOs.Order;
using Talabat.Application.MediatorDesignPattern.Commands.OrderCommands;
using Talabat.Application.MediatorDesignPattern.Queries.OrderQueries;

namespace Talabat.Api.Areas.Admin.Controllers
{
    [Area("Admin")]
    [Route("api/admin/[controller]")]
    [ApiController]
    [Authorize(Roles = "Admin")]
    public class OrdersController : ControllerBase
    {
        private readonly IMediator _mediator;

        public OrdersController(IMediator mediator)
        {
            _mediator = mediator;
        }


        [HttpGet]
        public async Task<ActionResult> GetAllOrders(
            [FromQuery] string sort = "",
            [FromQuery] int? pageIndex = 1,
            [FromQuery] int? pageSize = 20)
        {
            // استخدمي الـ Query الموجودة
            var query = new GetAllOrdersQuery
            {
                Sort = sort,
                PageIndex = pageIndex,
                PageSize = pageSize
            };

            var result = await _mediator.Send(query);

            // رجعي response منظم
            return Ok(new
            {
                Orders = result,
                TotalCount = result.Count,
                PageIndex = pageIndex,
                PageSize = pageSize
            });
        }

        [HttpPut("{id}/status")]
        public async Task<ActionResult> UpdateOrderStatus(int id, [FromBody] UpdateOrderStatusCommand command)
        {
            command.OrderId = id;
            var result = await _mediator.Send(command);
            return Ok(result);
        }

        [HttpGet("stats")]
        public async Task<ActionResult> GetOrdersStats()
        {
            return Ok(new
            {
                TotalOrders = 500,
                PendingOrders = 25,
                CompletedOrders = 475,
                TotalRevenue = 50000.00m
            });
        }
    }
}
