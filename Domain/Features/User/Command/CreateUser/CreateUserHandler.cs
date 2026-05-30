using Application.DTO;
using Infrastructure.Persistence;
using MediatR;

namespace Application.Features.User.Command.CreateUser
{
    public class CreateUserHandler : IRequestHandler<CreateUserCommand, UserDto>
    {
        private readonly AppDbContext _context;

        public CreateUserHandler(AppDbContext context)
        {
            _context = context;
        }

        public async Task<UserDto> Handle(CreateUserCommand request, CancellationToken cancellationToken)
        {
            try
            {
                var user = new Domain.Entities.Users
                {
                    Name = request.FirstName,
                    Email = request.Email
                };

                //_cache.Remove("GetAllUsersQuery:*");
                await _context.Users.AddAsync(user, cancellationToken);
                await _context.SaveChangesAsync(cancellationToken);

                return new UserDto
                {
                    Id = user.Id,
                    Name = user.Name,
                    Email = user.Email
                };
            }
            catch (Exception)
            {

                throw;
            }
        }
    }
}
