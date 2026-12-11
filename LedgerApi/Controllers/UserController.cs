
using LedgerCommon.DTO;
using LedgerService.Interface;
using Microsoft.AspNetCore.Mvc;

namespace LedgerApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class UserController : ControllerBase
    {
        private readonly IUser _userService;

        public UserController(IUser userService)
        {
            _userService = userService;
        }

        // CREATE USER
        [HttpPost("CreateUser")]
        public async Task<IActionResult> CreateUser(UserDTO user)
        {
            Response response = await _userService.CreateUser(user);

            if (response.IsSuccess)
                return Ok(response);

            return BadRequest(response);
        }

        // FIND USER BY ID
        [HttpGet("FindUser/{userId}")]
        public async Task<IActionResult> FindUser(int userId)
        {
            UserDTO? user = await _userService.FindUser(userId);

            if (user == null)
                return NotFound("User not found");

            return Ok(user);
        }

        // GET ALL USERS
        [HttpGet("GetAllUser")]
        public async Task<IActionResult> GetAllUser()
        {
            List<UserDTO> users = await _userService.GetAllUser();

            return Ok(users);
        }
    }
}
