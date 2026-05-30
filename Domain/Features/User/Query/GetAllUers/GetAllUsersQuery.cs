using Application.DTO;
using Domain.DTO;
using MediatR;

namespace Application.Features.User.Query.GetAllUers
{
    [Cache(ExpirationMinutes = 10)]
    public class GetAllUsersQuery : IRequest<IEnumerable<UserDto>>
    {
        public GetAllUsersQuery()
        {
        }
    }
}
