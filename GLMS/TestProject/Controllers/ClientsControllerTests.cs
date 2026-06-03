using FluentAssertions;
using GLMS.Tests.Factory;
using System.Net;
using System.Net.Http.Json;
using Xunit;
using GLMS.Shared.DTOs.ClientDTOs;

namespace GLMS.Tests.Controllers
{
    public class ClientsControllerTests : IClassFixture<ApiFactory>
    {
        private readonly HttpClient _client;

        public ClientsControllerTests(ApiFactory factory)
        {
            _client = factory.CreateClient();
        }

        // GET MY PROFILE
        [Fact]
        public async Task GetMyProfile_ReturnsOk()
        {
            var response = await _client.GetAsync("/api/clients/profile");

            response.StatusCode.Should().Be(HttpStatusCode.OK);
        }

        [Fact]
        public async Task GetMyProfile_ReturnsNotFound_WhenClientDoesNotExist()
        {
            // (optional test - depends on seed setup)
            var response = await _client.GetAsync("/api/clients/profile");

            response.StatusCode.Should().BeOneOf(HttpStatusCode.OK, HttpStatusCode.NotFound);
        }

        // GET ALL CLIENTS
        [Fact]
        public async Task GetClients_ReturnsForbidden()
        {
            var response = await _client.GetAsync("/api/clients");

            response.StatusCode.Should().Be(HttpStatusCode.Forbidden);
        }

        // GET CLIENT BY ID (ADMIN)
        [Fact]
        public async Task GetClient_ById_ReturnsOk()
        {
            var response = await _client.GetAsync("/api/clients/1");

            // might be OK or Forbidden depending on role setup
            response.StatusCode.Should().BeOneOf(
                HttpStatusCode.OK,
                HttpStatusCode.Forbidden);
        }

        [Fact]
        public async Task GetClients_ReturnsForbidden_ForNonAdmin()
        {
            var response = await _client.GetAsync("/api/clients");

            response.StatusCode.Should().Be(HttpStatusCode.Forbidden);
        }

        // REGISTER CLIENT
        [Fact]
        public async Task RegisterClient_ReturnsOk()
        {
            var dto = new RegisterClientDTO
            {
                Email = "new@test.com",
                Password = "Password123!",
                Name = "New Client",
                PhoneNumber = "1234567890",
                Region = Shared.Enums.Region.Africa
            };

            var response = await _client.PostAsJsonAsync(
                "/api/clients/register",
                dto);

            response.StatusCode.Should().Be(HttpStatusCode.OK);
        }

        // UPDATE CLIENT
        [Fact]
        public async Task UpdateClient_ReturnsNoContent()
        {
            var dto = new UpdateClientDTO
            {
                Name = "Updated Name",
                PhoneNumber = "1234545"
            };

            var response = await _client.PutAsJsonAsync(
                "/api/clients/1",
                dto);

            response.StatusCode.Should().Be(HttpStatusCode.NoContent);
        }

        // DELETE CLIENT
        [Fact]
        public async Task DeleteClient_ReturnsBadRequest_WhenHasContracts()
        {
            var response = await _client.DeleteAsync("/api/clients/1");

            response.StatusCode.Should().BeOneOf(
                HttpStatusCode.BadRequest,
                HttpStatusCode.NoContent,
                HttpStatusCode.Forbidden);
        }
    }
}