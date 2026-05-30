using Application.DTO;
using Domain.DTO;
using MediatR;

namespace Application.Features.User.Query.GetAllUserById
{
    [Cache(ExpirationMinutes = 10)]
    public class GetUserByIdQuery : IRequest<UserDto>
    {
        public int Id { get; set; }
    }
}
