using FluentValidation;
using System;
using System.Collections.Generic;
using System.Text;

namespace Application.Features.Products.Command.Create
{
    public class CreateProductValidator : AbstractValidator<CreateProductCommand>
    {
        public CreateProductValidator()
        {
            RuleFor(x => x.Name)
                .NotEmpty();

            RuleFor(x => x.Price)
                .GreaterThan(0);
        }
    }

}
