using MediatR;

namespace Application.Features.Products.Command.Create
{
    public class CreateProductCommand : IRequest<int>
    {
        public string Name { get; set; }
        public decimal Price { get; set; }
    }
}
