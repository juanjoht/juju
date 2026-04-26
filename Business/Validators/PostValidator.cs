using DataAccess.Data;
using FluentValidation;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Text;

namespace Business.Validators
{
    public class PostValidator: AbstractValidator<Post>
    {
        private readonly JujuTestContext _context;
        public PostValidator(JujuTestContext context)
        {
            _context = context;

            RuleFor(x => x.CustomerId)
             .MustAsync(async (id, token) => await _context.Customer.AnyAsync(c => c.CustomerId == id, token))
             .WithMessage("El usuario asociado no existe.");

            RuleFor(x => x.Title).NotEmpty().WithMessage("El título es obligatorio.");
            RuleFor(x => x.Body).NotEmpty().WithMessage("El Body es obligatorio.");


        }
    }
}
