using FluentValidation;
using Lesson9_Online_Store_Domain.Entities.Concretes;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Lesson9_Online_Store_BusinessLayer.Validations.ProductValidation
{
    public class ProductValidator : AbstractValidator<Product>
    {
        public ProductValidator()
        {
            RuleFor(x => x.Name)
                .NotEmpty().WithMessage("Product adı boş ola bilməz")
                .MinimumLength(3).WithMessage("Ad ən azı 3 simvol olmalıdır");

            RuleFor(x => x.Price)
                .GreaterThan(0).WithMessage("Qiymət 0-dan böyük olmalıdır");

            RuleFor(x => x.ProductCount)
                .GreaterThanOrEqualTo(0).WithMessage("Stok mənfi ola bilməz");

            RuleFor(x => x.CategoryId)
                .NotEmpty().WithMessage("Zəhmət olmasa bir kategoriya seçin");
        }
    }
}
