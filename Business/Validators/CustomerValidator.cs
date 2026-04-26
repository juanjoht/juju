using DataAccess.Data;
using FluentValidation;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;
using System.Threading;
using DataAccess;
using Business.Interfaces;

namespace Business.Validators
{
    public class CustomerValidator : AbstractValidator<Customer>
    {
        private readonly IBaseModel<Customer> _customerModel;
        public CustomerValidator(IBaseModel<Customer> customerModel)
        {
            _customerModel = customerModel;
            RuleFor(x => x.Name)
                .NotEmpty().WithMessage("El nombre es obligatorio.")
                .MustAsync(BeUniqueName)
                .WithMessage("Ya existe un cliente con este nombre.");
        }

        private async Task<bool> BeUniqueName(string name, CancellationToken token)
        {
            bool exists = await _customerModel.ExistsAsync(x => x.Name.ToLower() == name.ToLower());
            return !exists;
        }


    }
}
