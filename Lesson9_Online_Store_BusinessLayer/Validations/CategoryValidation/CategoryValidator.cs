using FluentValidation;
using Lesson9_Online_Store_Domain.Entities.Concretes;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Lesson9_Online_Store_BusinessLayer.Validations.CategoryValidation
{
    public class CategoryValidator : AbstractValidator<Category>
    {
        public CategoryValidator()
        {
            RuleFor(x => x.Name)
                .MaximumLength(100).WithMessage("Category adı maksimum 100 simvol ola bilər")
                .MinimumLength(2).WithMessage("Category adı minimum 2 simvol olmalıdır")
                .NotEmpty().WithMessage("Category adı boş ola bilməz");
        }
    }
}
