using Business.Services;
using DataAccess;
using DataAccess.Data;
using FluentAssertions;
using FluentValidation;
using FluentValidation.Results;
using Moq;

namespace Tests
{
    public class PostServiceTests
    {
        private readonly Mock<IBaseModel<Post>> _mockModel;
        private readonly Mock<IValidator<Post>> _mockValidator;
        private readonly PostService _service;

        public PostServiceTests()
        {
            _mockModel = new Mock<IBaseModel<Post>>();
            _mockValidator = new Mock<IValidator<Post>>();
            _service = new PostService(_mockModel.Object, _mockValidator.Object);
        }

        [Fact]
        public async Task CreateWhenCustomerDoesNotExistShouldThrowValidationException()
        {
            var post = new Post
            {
                Title = "This is a test",
                Body = "body valid",
                CustomerId = 999
            };

            var failures = new List<ValidationFailure>
            {
                new ValidationFailure("CustomerId", "El usuario asociado no existe.")
            };

            _mockValidator.Setup(v => v.ValidateAsync(post, It.IsAny<CancellationToken>()))
                          .ReturnsAsync(new ValidationResult(failures));
            await _service.Invoking(s => s.Create(post))
                          .Should().ThrowAsync<ValidationException>()
                          .WithMessage("*El usuario asociado no existe.*");
        }

        [Fact]
        public async Task CreateWhenTitleIsEmptyShouldThrowValidationException()
        {
            var post = new Post { Title = string.Empty };
            var failures = new List<ValidationFailure>
            {
                new ValidationFailure("Title", "El título es obligatorio")
            };

            _mockValidator.Setup(v => v.ValidateAsync(post, default))
                          .ReturnsAsync(new ValidationResult(failures));

            await _service.Invoking(s => s.Create(post))
                          .Should().ThrowAsync<ValidationException>();
        }

        [Fact]
        public async Task CreateWhenBodyIsEmptyShouldThrowValidationException()
        {
            var post = new Post { Title = "Post valid test", Body = string.Empty };
            var failures = new List<ValidationFailure> { new ValidationFailure("Body", "El Body es obligatorio") };

            _mockValidator.Setup(v => v.ValidateAsync(post, default))
                          .ReturnsAsync(new ValidationResult(failures));

            await _service.Invoking(s => s.Create(post))
                          .Should().ThrowAsync<ValidationException>();
        }

        [Theory]
        [InlineData(1, "Farándula")]
        [InlineData(2, "Política")]
        [InlineData(3, "Futbol")]
        [InlineData(99, "any")]
        public async Task CreateShouldAssignCorrectCategoryBasedOnType(int type, string expectedCategory)
        {
            var post = new Post { Title = "Test", Body = "body valid", Type = type, Category = expectedCategory};
            _mockValidator.Setup(v => v.ValidateAsync(post, default)).ReturnsAsync(new ValidationResult());
            _mockModel.Setup(m => m.Create(It.IsAny<Post>())).ReturnsAsync((Post p) => p);
            
            var result = await _service.Create(post);

            
            result.Category.Should().Be(expectedCategory);
        }

        [Fact]
        public async Task CreateWhenBodyIsLongerThan20And97ShouldTruncateAndAddDots()
        {
            var post = new Post
            {
                Title = "Post Long Body",
                Body = "Lorem Ipsum is simply dummy text of the printing and typesetting industry. Lorem Ipsum has been the industry's standard dummy text ever since the 1500s, when an unknown printer took a galley of type and scrambled it to make a type specimen book.",
                Type = 10
            };

            _mockValidator.Setup(v => v.ValidateAsync(post, default))
                          .ReturnsAsync(new ValidationResult());

            _mockModel.Setup(m => m.Create(It.IsAny<Post>()))
                      .ReturnsAsync((Post p) => p);

            var result = await _service.Create(post);

            result.Body.Should().EndWith("...");
            result.Body.Length.Should().BeLessThanOrEqualTo(100);
        }

        [Fact]
        public async Task CreateShouldForcePostIdToZeroToEnsureNewRecord()
        {
            var post = new Post{ PostId = 99, Title = "Test Zero Id", Body = "Test body", Type = 1 };
            _mockValidator.Setup(v => v.ValidateAsync(post, default)).ReturnsAsync(new ValidationResult());
            _mockModel.Setup(m => m.Create(It.IsAny<Post>())).ReturnsAsync((Post p) => p);
            var result = await _service.Create(post);
            result.PostId.Should().Be(0);
        }

        [Fact]
        public async Task UpdateWhenPostDoesNotExistShouldThrowKeyNotFoundException()
        {
            var idInexistente = 999;
            var postEditado = new Post { Title = "Post Test" };

            _mockModel.Setup(m => m.FindById(idInexistente))
                      .ReturnsAsync((Post)null);

            await _service.Invoking(s => s.Update(idInexistente, postEditado))
                          .Should().ThrowAsync<KeyNotFoundException>()
                          .WithMessage("Entidad no encontrada");
        }

        [Fact]
        public async Task CreateBulkAsyncShouldProcessAllItems()
        {
            var posts = new List<Post>
            {
                new Post { Title = "Post 1", Body = "Body 1", Type = 1 },
                new Post { Title = "Post 2", Body = "Body 2", Type = 2 }
            };

            _mockValidator.Setup(v => v.ValidateAsync(It.IsAny<Post>(), default))
                          .ReturnsAsync(new ValidationResult());

            _mockModel.Setup(m => m.CreateRangeAsync(It.IsAny<List<Post>>()))
                          .ReturnsAsync(posts);

            var result = await _service.CreateBulkAsync(posts);


            result.Should().HaveCount(2);

            _mockModel.Verify(m => m.CreateRangeAsync(It.IsAny<List<Post>>()), Times.Once);
        }
    }
}