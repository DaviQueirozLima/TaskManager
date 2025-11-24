using Shouldly;
using System.Net;
using System.Net.Http.Json;

namespace TaskManager.IntegrationTests.Users
{
    public class UsersControllerTests : IClassFixture<CustomWebApplicationFactory>
    {
        private readonly HttpClient _client;

        public UsersControllerTests(CustomWebApplicationFactory factory)
        {
            _client = factory.CreateClient();
        }

        [Fact]
        public async Task CreateUser_ShouldReturn201()
        {
            // Arrange
            var request = new
            {
                Name = "Davi Queiroz",
                Email = "davi@test.com",
                Password = "123456"
            };

            // Act
            var response = await _client.PostAsJsonAsync("/api/Users/Register", request);

            // Debug opcional para ver mensagens de erro do BadRequest
            var debug = await response.Content.ReadAsStringAsync();
            Console.WriteLine("DEBUG RESPONSE: " + debug);

            // Assert
            response.StatusCode.ShouldBe(HttpStatusCode.Created);

            var user = await response.Content.ReadFromJsonAsync<UserResponse>();

            user.ShouldNotBeNull();
            user.Id.ShouldNotBe(Guid.Empty);
            user.Name.ShouldBe("Davi Queiroz");
            user.Email.ShouldBe("davi@test.com");
        }
    }

    // Modelo para deserializar a resposta do UsersController
    public class UserResponse
    {
        public Guid Id { get; set; }  // Corrigido para Guid
        public string? Name { get; set; }
        public string? Email { get; set; }
    }
}
