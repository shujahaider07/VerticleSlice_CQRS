using Domain.DTO;
using MediatR;

namespace Application.Features.Products.Query.GerAllProduct
{
    [Cache(ExpirationMinutes = 10)]
    public class GetAllProductsQuery : IRequest<List<ProductDto>>
    {
       
        public class ProductDto
        {
            public int Id { get; set; }
            public string Name { get; set; } = string.Empty;
            public decimal Price { get; set; }
        }
    }
}
