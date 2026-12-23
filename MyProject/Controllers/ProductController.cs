using AutoMapper;
using DTOs;
using Entities;
using Microsoft.AspNetCore.Mvc;
using Service;
// For more information on enabling Web API for empty projects, visit https://go.microsoft.com/fwlink/?LinkID=397860

namespace MyProject.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ProductController : ControllerBase
    {
        IProductService productService;
        IMapper mapper;
        public ProductController(IProductService productService,IMapper mapper)
        {
            this.productService=productService;
            this.mapper=mapper;
        }
        // GET: api/<ProductController>
        [HttpGet]
        //The assignment asks controller actions to use DTOs (for example ProductResponseDTO), not the entity Product
        public async Task<IEnumerable<Product>> Get()
        {
            return await productService.GetAllProducts();
        }

        // GET api/<ProductController>/5
        //[HttpGet("{id}")]
        //public string Get(int id)
        //{
        //    return "value";
        //}

        // POST api/<ProductController>
        //[HttpPost]
        //public void Post([FromBody] string value)
        //{
        //}

        // PUT api/<ProductController>/5
        //[HttpPut("{id}")]
        //public void Put(int id, [FromBody] string value)
        //{
        //}

        // DELETE api/<ProductController>/5
        //[HttpDelete("{id}")]
        //public void Delete(int id)
        //{
        //}
        [HttpGet("{id}")]
        //In C#, methods are written in PascalCase: GetProducts
        public async Task<ActionResult<IEnumerable<ProductResponseDTO>>> getProducts(int position, int skip, string? desc,
        int? maxPrice, int? minPrice, int?[] categoryIds)
        {

            IEnumerable<Product> products= await productService.getProducts(position,skip,desc,maxPrice,minPrice,categoryIds);
            if(products==null)
                return NotFound();
            IEnumerable<ProductResponseDTO> productResponseDTOs=mapper.Map<IEnumerable<Product>, IEnumerable<ProductResponseDTO>>(products);
            return Ok(productResponseDTOs);
        }
    }
}
