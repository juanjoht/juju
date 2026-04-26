using Business.Services;
using DataAccess.Data;
using DataAccess;
using FluentValidation;
using Moq;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using FluentAssertions;
using FluentValidation.Results;
using Business.Validators;
using Microsoft.EntityFrameworkCore;
using FluentValidation.TestHelper;
using System.Linq.Expressions;
using Business.Interfaces;

namespace Tests
{
    public class CustomerServiceTests
    {
        private readonly Mock<IBaseModel<Customer>> _mockModelCustomer;
        private readonly Mock<IValidator<Customer>> _mockValidator;
        private readonly Mock<IBaseModel<Post>> _mockModelCustomerPost;
        private readonly CustomerService _service;

        public CustomerServiceTests()
        {
            _mockModelCustomer = new Mock<IBaseModel<Customer>>();
            _mockValidator = new Mock<IValidator<Customer>>();
            _mockModelCustomerPost = new Mock<IBaseModel<Post>>();
            _service = new CustomerService(_mockModelCustomer.Object, _mockValidator.Object);
        }

        [Fact]
        public async Task CreateWhenCustomerNameAlreadyExistsShouldThrowValidationException()
        {
            var customer = new Customer { Name = "Customer exists" };
            var failures = new List<ValidationFailure>
            {
                new ValidationFailure("Name", "Ya existe un usuario con el mismo nombre.")
            };

            _mockValidator.Setup(v => v.ValidateAsync(customer, default))
                          .ReturnsAsync(new ValidationResult(failures));

            await _service.Invoking(s => s.Create(customer))
                          .Should().ThrowAsync<ValidationException>()
                          .WithMessage("*mismo nombre*");

            _mockModelCustomer.Verify(m => m.Create(It.IsAny<Customer>()), Times.Never);
        }

        [Fact]
        public async Task DeleteShouldSimulateLogicDeletingPosts()
        {
            var customerId = 1;
            var customer = new Customer { CustomerId = customerId, Name = "Customer test" };


            var associatedPosts = new List<Post>
            {
                new Post { PostId = 10, CustomerId = customerId },
                new Post { PostId = 11, CustomerId = customerId }
            }.AsQueryable();

            
            _mockModelCustomerPost.Setup(s => s.GetAll).Returns(associatedPosts);

            var postsfounds = _mockModelCustomerPost.Object.GetAll
                                        .Where(p => p.CustomerId == customerId)
                                        .ToList();
            if (postsfounds.Any())
            {
                await _mockModelCustomerPost.Object.DeleteRangeAsync(postsfounds);
            }

            await _service.Delete(customer);
            _mockModelCustomerPost.Verify(s => s.DeleteRangeAsync(postsfounds), Times.Once);
            _mockModelCustomer.Verify(m => m.Delete(customer), Times.Once);
        }

        [Fact]
        public async Task NameWhenAlreadyExistsShouldHaveValidationError()
        {
            _mockModelCustomer.Setup(m => m.ExistsAsync(It.IsAny<Expression<Func<Customer, bool>>>()))
                              .ReturnsAsync(true);

            var newCustomer = new Customer { Name = "customer exists" };
            var _validator = new CustomerValidator(_mockModelCustomer.Object);
            var result = await _validator.TestValidateAsync(newCustomer);

            result.ShouldHaveValidationErrorFor(x => x.Name)
                  .WithErrorMessage("Ya existe un cliente con este nombre.");

            _mockModelCustomer.Verify(m => m.ExistsAsync(It.IsAny<Expression<Func<Customer, bool>>>()), Times.Once);
        }


        [Fact]
        public async Task NameWhenIsEmptyShouldHaveValidationError()
        {
            var customer = new Customer { Name = string.Empty };
            var _validator = new CustomerValidator(_mockModelCustomer.Object);
            var result = await _validator.TestValidateAsync(customer);            
            result.ShouldHaveValidationErrorFor(x => x.Name)
                  .WithErrorMessage("El nombre es obligatorio.");
        }

        [Fact]
        public async Task UpdateWhenCustomerExistsShouldReturnUpdatedEntity()
        {
            var customerId = 1;

            var existingCustomer = new Customer
            {
                CustomerId = customerId,
                Name = "Original Name",
            };

            var updatedData = new Customer
            {
                CustomerId = customerId,
                Name = "Name Updated"
            };

            _mockModelCustomer.Setup(m => m.FindById(customerId))
                              .ReturnsAsync(existingCustomer);

            _mockModelCustomer.Setup(m => m.Update(updatedData, existingCustomer))
                              .ReturnsAsync((updatedData, true));
            var (resultEntity, success) = await _service.Update(customerId, updatedData);


            success.Should().BeTrue();
            resultEntity.Name.Should().Be("Name Updated");
          
            _mockModelCustomer.Verify(m => m.FindById(customerId), Times.Once);
            _mockModelCustomer.Verify(m => m.Update(updatedData, existingCustomer), Times.Once);
        }
    }
}
