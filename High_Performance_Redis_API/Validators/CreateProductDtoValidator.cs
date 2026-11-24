using FluentValidation;
using High_Performance_Redis_API.DTOs;

namespace High_Performance_Redis_API.Validators
{
    public class CreateProductDtoValidator:AbstractValidator<CreateProductDto>
    {
        public CreateProductDtoValidator()
        {
            RuleFor(x=>x.Name)
                .NotEmpty().WithMessage("Can't be empty")
                .MaximumLength(20).WithMessage("Can't be more than 20")
                ;
            RuleFor(x=>x.Price)
                 .GreaterThanOrEqualTo(0).WithMessage("Can't be less than 0")
                ;
            RuleFor(x=>x.StockQuantity)
                .GreaterThanOrEqualTo(0).WithMessage("Can't be less than 0")
                ;
        }
    }
}
