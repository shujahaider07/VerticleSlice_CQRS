using Domain.Entities;
using Infrastructure.Persistence;
using MediatR;
using System.Threading;
using System.Threading.Tasks;

namespace Application.Features.Products.Query.GetAllById
{
    public class GetAllProductByIdHandler : IRequestHandler<GetProductByIdQuery, ProductDto>
    {
        private readonly AppDbContext _context;

        public GetAllProductByIdHandler(AppDbContext context)
        {
            _context = context;
        }

        public async Task<ProductDto> Handle(GetProductByIdQuery request, CancellationToken cancellationToken)
        {
            return await _context.Products.FindAsync(request.Id) is Product product
                ? new ProductDto
                {
                    Id = product.Id,
                    Name = product.Name,
                    Price = product.Price
                }
                : null;
        }
    }
}
