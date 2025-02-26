using MediatR;
using Microsoft.AspNetCore.Mvc;
using Shop.Query.Order.GetById;

namespace Shop.Api.Controllers
{
    [ApiController]
    [Route("[controller]")]
    public class WeatherForecastController : ControllerBase
    {
        IMediator mediator;
        public WeatherForecastController(IMediator mediator)
        {
            this.mediator = mediator;
        }

        [HttpGet]
        [Route("test")]
        public async Task<IActionResult> QueryOrders()
        {
            var result = await  mediator.Send(new GetOrderByIdQuery(3));
            return Ok(result);
        }

    }
}
