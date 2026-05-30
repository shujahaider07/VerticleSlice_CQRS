using Application.DTO;
using Infrastructure.Persistence;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Application.Features.User.Query.GetAllUserById
{
    public class GetUserByIdHandler : IRequestHandler<GetUserByIdQuery, UserDto>
    {
        private readonly AppDbContext _context;

        public GetUserByIdHandler(AppDbContext context)
        {
            _context = context;
        }

        public async Task<UserDto> Handle(
          GetUserByIdQuery request,
          CancellationToken cancellationToken)
        {
            var user = await _context.Users.AsNoTracking()
                .Where(x => x.Id == request.Id)
                .Select(x => new UserDto
                {
                    Id = x.Id,
                    Name = x.Name,
                    Email = x.Email
                })
                .FirstOrDefaultAsync(cancellationToken);

            return user;
        }

      
    }
}
