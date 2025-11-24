using Moq;
using Shouldly;
using TaskManager.Application.UseCases.User.Create;
using TaskManager.Application.Validators.UserValidators;
using TaskManager.Communication.Request.UserRequest;
using TaskManager.Communication.Response.UserResponse;
using TaskManager.Domain.Entities;
using TaskManager.Domain.Repositories.UserRepositories;
using TaskManager.Exception.ExceptionBase;

namespace TaskManager.Tests.UseCases.User
{
    public class CreateUserUseCaseTests
    {
        private readonly Mock<IUserRepository> _userRepositoryMock;
        private readonly CreateUserUseCase _useCase;

        public CreateUserUseCaseTests()
        {
            _userRepositoryMock = new Mock<IUserRepository>();
            _useCase = new CreateUserUseCase(_userRepositoryMock.Object);
        }

        // 1 — Request inválido deve lançar ErrorOnValidateException
        [Fact]
        public async Task Should_ThrowError_When_RequestIsInvalid()
        {
            // Arrange
            var request = new CreateUserRequest
            {
                Name = "",
                Email = "invalid",
                Password = ""
            };

            // Act
            var exception = await Record.ExceptionAsync(() => _useCase.Execute(request));

            // Assert
            exception.ShouldNotBeNull();
            exception.ShouldBeOfType<ErrorOnValidateException>();

            var typed = (ErrorOnValidateException)exception;
            typed.Errors.Count.ShouldBeGreaterThan(0);
        }

        // 2 — Email já existe deve lançar erro
        [Fact]
        public async Task Should_ThrowError_When_EmailAlreadyExists()
        {
            // Arrange
            var request = new CreateUserRequest
            {
                Name = "Davi",
                Email = "teste@gmail.com",
                Password = "123456"
            };

            _userRepositoryMock
                .Setup(r => r.ExistsByEmail(request.Email))
                .ReturnsAsync(true);

            // Act
            var exception = await Record.ExceptionAsync(() => _useCase.Execute(request));

            // Assert
            exception.ShouldNotBeNull();
            exception.ShouldBeOfType<ErrorOnValidateException>();

            var typed = (ErrorOnValidateException)exception;
            typed.Errors.ShouldContain("Já existe um usuário com esse e-mail.");
        }

        // 3 — Deve criar usuário com sucesso
        [Fact]
        public async Task Should_CreateUser_When_RequestIsValid()
        {
            // Arrange
            var request = new CreateUserRequest
            {
                Name = "Davi",
                Email = "teste@gmail.com",
                Password = "123456"
            };

            _userRepositoryMock
                .Setup(r => r.ExistsByEmail(request.Email))
                .ReturnsAsync(false);

            // Act
            var result = await _useCase.Execute(request);

            // Assert
            result.ShouldNotBeNull();
            result.Name.ShouldBe(request.Name);
            result.Email.ShouldBe(request.Email);

            _userRepositoryMock.Verify(r => r.Create(It.IsAny<TaskManager.Domain.Entities.User>()
), Times.Once);
        }

        // 4 — Deve chamar ExistsByEmail antes de criar
        [Fact]
        public async Task Should_Call_ExistsByEmail_When_ValidatingEmail()
        {
            // Arrange
            var request = new CreateUserRequest
            {
                Name = "Davi",
                Email = "teste@gmail.com",
                Password = "123456"
            };

            _userRepositoryMock
                .Setup(r => r.ExistsByEmail(request.Email))
                .ReturnsAsync(false);

            // Act
            await _useCase.Execute(request);

            // Assert
            _userRepositoryMock.Verify(r => r.ExistsByEmail(request.Email), Times.Once);
        }
    }
}
