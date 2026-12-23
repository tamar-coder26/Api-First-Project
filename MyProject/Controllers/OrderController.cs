using Microsoft.AspNetCore.Mvc;
using Entities;
using Service;
using DTOs;
using AutoMapper;

// For more information on enabling Web API for empty projects, visit https://go.microsoft.com/fwlink/?LinkID=397860

namespace MyProject.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class OrderController : ControllerBase
    {
        IOrderService orderService;
        IMapper mapper;

        public OrderController(IOrderService orderService,IMapper mapper)
        {
            this.orderService = orderService;
            this.mapper = mapper;
        }

        // GET: api/<ValuesController>
        //[HttpGet]
        //public IEnumerable<string> Get()
        //{
        //    return new string[] { "value1", "value2" };
        //}

        // GET api/<ValuesController>/5
        [HttpGet("{id}")]
        public async Task<ActionResult<OrderResponseDTO>> Get(int id)
        {
           Order order =  await orderService.GetOrderById(id);
            if(order == null) 
                return NotFound();
            OrderResponseDTO orderResponseDTO=mapper.Map<Order, OrderResponseDTO>(order);
            return Ok(orderResponseDTO);
        }

        // POST api/<ValuesController>
        [HttpPost]
        //The assignment asks controller actions to use DTOs (for example OrderResponseDTO), not the entity Order
        public async Task<ActionResult<Order>> Post([FromBody] OrderRequestDTO orderRequestDTO)
        {
           Order order = await orderService.SaveOrder(mapper.Map<OrderRequestDTO, Order>(orderRequestDTO));
            if (order == null)
                return NotFound();
            OrderRequestDTO orderResponseDTO = mapper.Map<Order,OrderRequestDTO>(order);
            return CreatedAtAction(nameof(Get), new { id = orderResponseDTO.Id }, orderResponseDTO);
            return Ok(orderRequestDTO);
        }

        // PUT api/<ValuesController>/5
        //[HttpPut("{id}")]
        //public void Put(int id, [FromBody] string value)
        //{

        //}

        // DELETE api/<ValuesController>/5
        //[HttpDelete("{id}")]
        //public void Delete(int id)
        //{
        //}
    }
}
