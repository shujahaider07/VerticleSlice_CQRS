using Domain.Entities;
using FluentValidation;
using Infrastructure.Persistence;
using MediatR;

namespace Application.Features.Products.Command.Create
{
    public class CreateProductHandler : IRequestHandler<CreateProductCommand, int>
    {
        private readonly AppDbContext _context;
        private readonly IValidator<CreateProductCommand> _validator;


        public CreateProductHandler(AppDbContext context, IValidator<CreateProductCommand> validator)
        {
            _context = context;
            _validator = validator;
        }

        public async Task<int> Handle(CreateProductCommand request, CancellationToken cancellationToken)
        {
            try
            {
                // VALIDATION
                //var validationResult = await _validator.ValidateAsync(request, cancellationToken);

                var product = new Product
                {
                    Name = request.Name,
                    Price = request.Price
                };

                _context.Products.Add(product);
                await _context.SaveChangesAsync(cancellationToken);

                return product.Id;
            }
            catch (Exception)
            {

                throw;
            }
        }
    }
}
