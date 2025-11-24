using Shouldly;
using TaskManager.Application.Validators.UserValidators;
using TaskManager.Communication.Request.UserRequest;
using TaskManager.Exception.ExceptionBase;

namespace Validators.Test
{
    public class CreateUserRequestValidatorTests
    {
        [Fact]
        public void Should_ThrowError_When_NameIsEmpty()
        {
            // Arrange
            var request = new CreateUserRequest
            {
                Name = "",
                Email = "teste@gmail.com",
                Password = "123456"
            };

            var validator = new CreateUserRequestValidator();

            // Act
            var exception = Record.Exception(() => validator.ValidateAndThrow(request));

            // Assert
            exception.ShouldNotBeNull();
            exception.ShouldBeOfType<ErrorOnValidateException>();
            ((ErrorOnValidateException)exception).Errors.ShouldContain("Name is required.");
        }

        [Fact]
        public void Should_ThrowError_When_EmailIsEmpty()
        {
            // Arrange
            var request = new CreateUserRequest
            {
                Name = "Davi",
                Email = "",
                Password = "123456"
            };

            var validator = new CreateUserRequestValidator();

            // Act
            var exception = Record.Exception(() => validator.ValidateAndThrow(request));

            // Assert
            exception.ShouldNotBeNull();
            exception.ShouldBeOfType<ErrorOnValidateException>();
            ((ErrorOnValidateException)exception).Errors.ShouldContain("Email is required.");
        }

        [Fact]
        public void Should_ThrowError_When_Email_IsNotGmail()
        {
            // Arrange
            var request = new CreateUserRequest
            {
                Name = "Davi",
                Email = "teste@yahoo.com",
                Password = "123456"
            };

            var validator = new CreateUserRequestValidator();

            // Act
            var exception = Record.Exception(() => validator.ValidateAndThrow(request));

            // Assert
            exception.ShouldNotBeNull();
            exception.ShouldBeOfType<ErrorOnValidateException>();
            ((ErrorOnValidateException)exception).Errors.ShouldContain("Email must be a Gmail address.");
        }

        [Fact]
        public void Should_ThrowError_When_PasswordIsEmpty()
        {
            // Arrange
            var request = new CreateUserRequest
            {
                Name = "Davi",
                Email = "teste@gmail.com",
                Password = ""
            };

            var validator = new CreateUserRequestValidator();

            // Act
            var exception = Record.Exception(() => validator.ValidateAndThrow(request));

            // Assert
            exception.ShouldNotBeNull();
            exception.ShouldBeOfType<ErrorOnValidateException>();
            ((ErrorOnValidateException)exception).Errors.ShouldContain("Password is required.");
        }

        [Fact]
        public void Should_ThrowError_When_PasswordIsTooShort()
        {
            // Arrange
            var request = new CreateUserRequest
            {
                Name = "Davi",
                Email = "teste@gmail.com",
                Password = "123"
            };

            var validator = new CreateUserRequestValidator();

            // Act
            var exception = Record.Exception(() => validator.ValidateAndThrow(request));

            // Assert
            exception.ShouldNotBeNull();
            exception.ShouldBeOfType<ErrorOnValidateException>();
            ((ErrorOnValidateException)exception).Errors.ShouldContain("Password must be at least 6 characters.");
        }

        [Fact]
        public void Should_NotThrow_When_RequestIsValid()
        {
            // Arrange
            var request = new CreateUserRequest
            {
                Name = "Davi Queiroz",
                Email = "teste@gmail.com",
                Password = "123456"
            };

            var validator = new CreateUserRequestValidator();

            // Act
            var exception = Record.Exception(() => validator.ValidateAndThrow(request));

            // Assert
            exception.ShouldBeNull();
        }
    }
}
