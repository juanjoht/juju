using DataAccess.Data;
using DataAccess;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Business.Interfaces;
using Microsoft.EntityFrameworkCore;
using FluentValidation;

namespace Business.Services
{
    public class CustomerService : BaseService<Customer>, ICustomerService
    {
        private readonly IValidator<Customer> _validator;
        public CustomerService(IBaseModel<Customer> baseModel, IValidator<Customer> validator)
            : base(baseModel) 
        {
            _validator = validator;
        }

        public override async Task<Customer> Create(Customer entity)
        {
            if (entity == null)
            {
                throw new ArgumentNullException(nameof(entity), "Los datos del cliente no pueden ser nulos.");
            }
            var result = await _validator.ValidateAsync(entity);
            if (!result.IsValid)
            {
                throw new ValidationException(result.Errors);
            }
            entity.CustomerId = 0;
            return await base.Create(entity);
        }

        public async Task<bool> IsNameDuplicate(string name)
        {
            return await _baseModel.GetAll
                .AnyAsync(x => x.Name.ToLower() == name.ToLower());
        }




    }
}
