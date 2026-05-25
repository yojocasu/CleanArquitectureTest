using Application.Users.Commands.CreateUser;
using Application.Users.Commands.DeleteUser;
using Application.Users.Commands.UpdateUser;
using Application.Users.Queries.GetUserById;
using Application.Users.Queries.GetUsers;
using Microsoft.AspNetCore.Mvc;

namespace Presentation.Controllers
{

    [Route("api/[controller]")]
    public class UsersController : Controller
    {
        private readonly GetUsersHandler _getUsersHandler;
        private readonly UpdateUserHandler _updateUserHandler;
        private readonly CreateUserHandler _createUserHandler;
        private readonly DeleteUserHandler _deleteUserHandler;
        private readonly GetUserByIdHandler _getUserByIdHandler;

        public UsersController(GetUsersHandler getUsersHandler, UpdateUserHandler updateUserHandler, CreateUserHandler createUserHandler, DeleteUserHandler deleteUserHandler,
            GetUserByIdHandler getUserByIdHandler)
        {
            _getUsersHandler = getUsersHandler;
            _updateUserHandler = updateUserHandler;
            _createUserHandler = createUserHandler;
            _deleteUserHandler = deleteUserHandler;
            _getUserByIdHandler = getUserByIdHandler;
        }

        [HttpPost]
        public async Task<IActionResult> CreateUser([FromBody] CreateUserRequest request)
        {
            var result = await _createUserHandler.Handle(request);
            return Ok(result);
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateUser(int id, [FromBody] UpdateUserRequest request)
        {
            request = request with { Id = id };
            var result = await _updateUserHandler.Handle(request);
            return Ok(result);
        }

       

        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteUser(int id)
        {
            await _deleteUserHandler.Handle(new DeleteUserRequest(id));
            return Ok();
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetUserById(int id)
        {
            var result = await _getUserByIdHandler.Handle(new GetUserByIdRequest(id));
            if (result == null)
                return NotFound();

            return Ok(result);
        }

        [HttpGet]
        public async Task<IActionResult> GetUsers()
        {
            var result = await _getUsersHandler.Handle(new GetUsersRequest());

            if (result == null)
                return NotFound();

            return Ok(result);
        }
    }
}
