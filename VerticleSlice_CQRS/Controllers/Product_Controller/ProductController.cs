using Application.Features.Products.Command.Create;
using Application.Features.Products.Query;
using Application.Features.Products.Query.GerAllProduct;
using MediatR;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace VerticleSlice_CQRS.Controllers.Product_Controller
{
    
    [Route("api/products")]
    [ApiController]
    public class ProductController : ControllerBase
    {
        private readonly IMediator _mediator;

        public ProductController(IMediator mediator)
        {
            _mediator = mediator;
        }

        
        public async Task<IActionResult> CreateProduct(CreateProductCommand command)
        {
            var result = await _mediator.Send(command);
            return Ok(result);
        }

        [HttpGet("GetAllProduct")]
        public async Task<IActionResult> GetAllProduct()
        {
            var result = await _mediator.Send(new GetAllProductsQuery());
            Console.WriteLine(result.Select(x=>x.Name).FirstOrDefault());
            return Ok(result);
           
        }   
    }
}
