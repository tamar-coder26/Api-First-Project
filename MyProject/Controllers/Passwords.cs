using Microsoft.AspNetCore.Mvc;
using Zxcvbn;
using Service;
// For more information on enabling Web API for empty projects, visit https://go.microsoft.com/fwlink/?LinkID=397860

//The file should be named after the type it declares: rename Passwords.cs to PasswordsController.cs
namespace MyProject.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class Passwords : ControllerBase
    {
        IPasswordService passwordService;
        public Passwords(IPasswordService passwordService)
        {
            this.passwordService = passwordService;
        }
        
        // GET: api/<Passwordr>
        //[HttpGet]
        //public IEnumerable<string> Get()
        //{
        //    return new string[] { "value1", "value2" };
        //}

        // GET api/<Passwordr>/5
        //[HttpGet("{id}")]
        ////public string Get(int id)
        ////{
        ////    return "value";
        ////}
        

        // POST api/<Passwordr>
        [HttpPost]
        public IActionResult Post([FromBody] string pass)
        {
            return Ok(passwordService.Post(pass));
        }

        //PUT api/<Passwordr>/5
        //[HttpPut("{id}")]
        //public void Put(int id, [FromBody] string value)
        //{
        //}

        // DELETE api/<Passwordr>/5
        //[HttpDelete("{id}")]
        //public void Delete(int id)
        //{
        //}
    }
}


