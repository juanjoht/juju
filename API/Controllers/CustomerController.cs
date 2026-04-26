using Business.Interfaces;
using Business.Services;
using DataAccess.Data;
using FluentValidation;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System;
using System.Linq;
using System.Threading.Tasks;
using static Dapper.SqlMapper;
using CustomerEntity = DataAccess.Data.Customer;

namespace API.Controllers.Customer
{
    [Route("[controller]")]
    public class CustomerController : ControllerBase
    {
        private readonly ICustomerService _customerService;
        private readonly IPostService _postrService;
        public CustomerController(ICustomerService customerService , IPostService postrService)
        {
            _customerService = customerService;
            _postrService = postrService;
        }

        [HttpGet()]
        public IQueryable<CustomerEntity> GetAll()
        {
            return _customerService.GetAll();
        }


        [HttpPost()]
        public async Task<IActionResult> Create([FromBody] CustomerEntity entity, [FromServices] IValidator<CustomerEntity> validator)
        {
            var newCustomer = await _customerService.Create(entity);
            return Ok(newCustomer);
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> Update(int id, [FromBody]CustomerEntity entity)
        {
            if (id != entity.CustomerId) return BadRequest("El ID no coincide.");
            var updated = await _customerService.Update(id, entity);

            if (!updated.changed) return NotFound();

            return Ok(updated.entity);
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            var customer = await _customerService.GetAll().FirstOrDefaultAsync(c => c.CustomerId == id);
            if (customer == null)
            {
                return NotFound(new { mensaje = $"No se encontró el cliente con ID {id}" });
            }
            var posts = await _postrService.GetAll().Where(p => p.CustomerId == id).ToListAsync();
            if (posts.Any())
            {
                await _postrService.DeleteRangeAsync(posts);
            }
            var deleted = await _customerService.Delete(customer);
            return Ok(deleted);
        }
    }
}
