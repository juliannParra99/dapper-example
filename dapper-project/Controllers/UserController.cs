using Microsoft.AspNetCore.Mvc;
using dapper.project.Entities;
using dapper_project.Context;
using Dapper;


namespace dapper_project.Controllers
{
    [ApiController]
    [Route("[controller]")]
    public class UserController : ControllerBase
    {

        readonly ContextDapper _context;

        private readonly ILogger<UserController> _logger;

        public UserController(ILogger<UserController> logger, ContextDapper context)
        {
            _logger = logger;
            _context = context;
        }

        [HttpGet("{id}")]
        public User? GetUser(int id)
        {
            using var connection = _context.CreateConnection();
            //connection.Execute("SELECT * FROM user where id = @id", new { id =  id});
            var result = connection.Query<User>("SELECT * FROM UsersInfo where id = @id", new { id = id }).FirstOrDefault();
            return result;
        }

        [HttpPost]
        public IActionResult PostUser([FromBody] User user)
        {
            using var connection = _context.CreateConnection();
            var rowsAffected = connection.Execute("INSERT INTO UsersInfo (Name, Address, Age, City) VALUES (@name, @address, @age, @city)", new { name = user.Name, address = user.Address, age = user.Age, city = user.City });

            if(rowsAffected == 0)
            {
                return NotFound();
            }
            return Ok("User Added Succesfully");
            //return newUser;
        }

        [HttpPut("{id}")]
        public IActionResult UpdateUser(int id, [FromBody] User user)
        {
            using var connection = _context.CreateConnection();

            var rowsAffected = connection.Execute("UPDATE UsersInfo SET name = @name, address = @address, age = @age, city = @city WHERE @Id = id ", new {name = user.Name, address = user.Address, age = user.Age, city = user.City ,Id = id });

            if(rowsAffected == 0)
            {
                return NotFound();
            }

            return Ok("Register Updated Succesfully");
        }

        [HttpDelete("{id}")]
        public IActionResult DeleteUser(int id)
        {
            using var connection = _context.CreateConnection();

            var rowsAffected = connection.Execute("DELETE FROM UsersInfo WHERE @Id = id ", new { Id = id });

            if (rowsAffected == 0)
            {
                return NotFound();
            }

            return Ok("Register Deleted Succesfully");
        }
    }
}
