using Application.DTO;
using Application.Features.User.Command.CreateUser;
using Application.Features.User.Query;
using Application.Features.User.Query.GetAllUers;
using Application.Features.User.Query.GetAllUserById;
using MediatR;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Threading;
using System.Threading.Tasks;

namespace Presentation.Controllers
{
    [ApiController]
    [Route("api/users")]
    public class UserController : ControllerBase
    {
        private readonly IMediator _mediator;

        public UserController(IMediator mediator)
        {
            _mediator = mediator;
        }

        //GET api/user/{id}
        //[HttpGet("{id}")]
        //[ProducesResponseType(typeof(UserDto), 200)]
        //[ProducesResponseType(400)]
        //[ProducesResponseType(404)]
        //public async Task<IActionResult> GetById(int id, CancellationToken cancellationToken)
        //{

        //    var query = new GetUserByIdQuery { Id = id };
        //    var user = await _mediator.Send(query, cancellationToken);

        //    if (user == null)
        //        return NotFound();

        //    return Ok(user);
        //}


        // GET api/user/{id}
        [HttpGet("getUserById/{id}")]
        [ProducesResponseType(typeof(UserDto), 200)]
        [ProducesResponseType(400)]
        [ProducesResponseType(404)]
        public async Task<IActionResult> GetUserById(int id, CancellationToken cancellationToken)
        {

            var query = new GetUserByIdQuery { Id = id };
            var user = await _mediator.Send(query, cancellationToken);

            if (user == null)
                return NotFound();

            return Ok(
     ResponseFactory.Success(
         user,
         "Get Userby Id"));
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<UserDto>>> GetAll(CancellationToken cancellationToken)
        {
            var users = await _mediator.Send(new GetAllUsersQuery(), cancellationToken);
            return Ok(
       ResponseFactory.Success(
           users,
           "Get All Users"));
        }

        [HttpPost("createUser")]
        public async Task<ActionResult> CreateUser(CreateUserCommand command, CancellationToken cancellationToken)
        {
            var users = await _mediator.Send(command);
            return Ok(ResponseFactory.Success(users,"User Created Successfully"));

        }

    }
}