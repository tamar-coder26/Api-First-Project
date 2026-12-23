using Microsoft.AspNetCore.Mvc;
//This using isn't used in this file: you can remove it
using System.Runtime.Intrinsics.Arm;
using System.Text.Json;
using Service;
using Entities;
using AutoMapper;
using DTOs;

// For more information on enabling Web API for empty projects, visit https://go.microsoft.com/fwlink/?LinkID=397860

namespace MyProject.Controllers
{
    
    
    [Route("api/[controller]")]
    [ApiController]
    public class UsersController : ControllerBase
    {
        Iservice userservice;
        ILogger<UsersController> logger;
        IConfiguration configuration;
        IPasswordService passwordService;
        IMapper mapper;
        public UsersController(Iservice iuserservice,ILogger<UsersController> ilogger,
            IConfiguration configuration,IPasswordService passwordService,IMapper mapper)
        {
            userservice = iuserservice;
            this.logger = ilogger;
            this.configuration = configuration;
            this.passwordService = passwordService;
            this.mapper = mapper;

        }
        // GET: api/<UsersController>
        //[HttpGet]
        //public IEnumerable<string> Get()
        //{
        //    return new string[] { "China", "Japan", "Israel" };
        //}

        //The assignment asks for no trace of the old data file in the code: the data is saved through the DbContext
        //static string filePath = "User.txt";
        // GET api/<UsersController>/5
        [HttpGet("{id}")]
        public async Task<ActionResult<UserResponseDTO>> Get(int id)
            {

             Users user = await userservice.GetById(id);
             if(user == null) 
                return NotFound();
            UserResponseDTO userResponseDTO=mapper.Map<Users,UserResponseDTO>(user);
            return Ok(userResponseDTO);
             //return NotFound() ;
            }
        
        //POST api/<UsersController>
        
        //public ActionResult<Users> Post([FromBody] Users user)
        //{
        //    int numberOfUsers = System.IO.File.ReadLines(filePath).Count();
        //    user.id = numberOfUsers + 1;
        //    string userJson = JsonSerializer.Serialize(user);
        //    System.IO.File.AppendAllText(filePath, userJson +
        //    Environment.NewLine);
        //    return Ok(user);
        //}
        [HttpPost]
        public async Task<ActionResult<UserResponseDTO>> Post([FromBody] UserRequestDTO userDTO)
        {
           //In C#, local variables are written in camelCase: passwordStrength
           int PasswordStrength = passwordService.Post(userDTO.Password);
            if (PasswordStrength < int.Parse(configuration["passwordStrength"]))
            {
                return BadRequest("no strength password");
            }

            Users user = await userservice.Post(mapper.Map< UserRequestDTO,Users> (userDTO));
            if (user == null)
                return NotFound();
            UserRequestDTO userRequestDTO = mapper.Map<Users, UserRequestDTO>(user);
            //This returns a UserRequestDTO, which carries the Password, to the client: which DTO should the action send back?
            return Ok(userRequestDTO);
        }
        [HttpPost ("Login")]
        //The assignment asks controller actions to use DTOs (for example LoginRequestDTO), not the type LogUsers
        public async Task<ActionResult<UserResponseDTO>> PostLog([FromBody] LogUsers loginUser)
        {
            Users user = await userservice.Login(loginUser);
            if(user== null)
                return NoContent();

            logger.LogInformation("user sucssesfuly log in");
            return Ok(mapper.Map< Users,UserResponseDTO>(user));
        }
        // PUT api/<UsersController>/5
        [HttpPut("{id}")]
        //The assignment asks controller actions to use DTOs (for example UserRequestDTO), not the entity Users
        public async Task<IActionResult>  Put(int id, [FromBody] Users putuser)
        {
            try
            {
               await userservice.Put(id, putuser);
                return Ok();
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        // DELETE api/<UsersController>/5
        //[HttpDelete("{id}")]
        //public void Delete(int id)
        //{

        //}
    }
}
