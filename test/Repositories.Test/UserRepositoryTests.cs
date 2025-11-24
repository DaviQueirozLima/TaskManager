using Microsoft.EntityFrameworkCore;
using Shouldly;
using TaskManager.Domain.Entities;
using TaskManager.Infrastructure.Data;
using TaskManager.Infrastructure.Repositories.UserRepositories;

namespace TaskManager.Tests.Repositories
{
    public class UserRepositoryTests
    {
        private readonly AppDbContext _context;
        private readonly UserRepository _repository;

        public UserRepositoryTests()
        {
            var options = new DbContextOptionsBuilder<AppDbContext>()
                .UseInMemoryDatabase("TaskManagerTestDB")
                .Options;

            _context = new AppDbContext(options);
            _repository = new UserRepository(_context);
        }

        [Fact]
        public async Task Should_CreateUser()
        {
            // Arrange
            var user = new User
            {
                Id = Guid.NewGuid(),
                Name = "Davi",
                Email = "davi@gmail.com",
                PasswordHash = "hashed"
            };

            // Act
            await _repository.Create(user);
            var result = await _context.Users.FindAsync(user.Id);

            // Assert
            result.ShouldNotBeNull();
            result.Name.ShouldBe("Davi");
        }

        [Fact]
        public async Task Should_ReturnTrue_When_EmailExists()
        {
            // Arrange
            var user = new User
            {
                Id = Guid.NewGuid(),
                Name = "Teste",
                Email = "teste@gmail.com",
                PasswordHash = "123"
            };

            await _repository.Create(user);

            // Act
            var exists = await _repository.ExistsByEmail("teste@gmail.com");

            // Assert
            exists.ShouldBeTrue();
        }

        [Fact]
        public async Task Should_ReturnUser_When_GetByEmail()
        {
            // Arrange
            var user = new User
            {
                Id = Guid.NewGuid(),
                Name = "João",
                Email = "joao@gmail.com",
                PasswordHash = "123"
            };

            await _repository.Create(user);

            // Act
            var result = await _repository.GetByEmail("joao@gmail.com");

            // Assert
            result.ShouldNotBeNull();
            result.Name.ShouldBe("João");
        }

        [Fact]
        public async Task Should_ReturnUser_When_GetById()
        {
            // Arrange
            var user = new User
            {
                Id = Guid.NewGuid(),
                Name = "Maria",
                Email = "maria@gmail.com",
                PasswordHash = "123"
            };

            await _repository.Create(user);

            // Act
            var result = await _repository.GetById(user.Id);

            // Assert
            result.ShouldNotBeNull();
            result.Email.ShouldBe("maria@gmail.com");
        }
    }
}
