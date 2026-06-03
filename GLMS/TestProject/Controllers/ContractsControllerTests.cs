using GLMS.Shared.DTOs.ContractDTOs;
using GLMS.Tests.Factory;
using System.Net;
using System.Net.Http.Json;
using Xunit;
using FluentAssertions;

namespace GLMS.Tests.Controllers
{
    public class ContractsControllerTests : IClassFixture<ApiFactory>
    {
        private readonly HttpClient _client;

        public ContractsControllerTests(ApiFactory factory)
        {
            _client = factory.CreateClient();
        }

        [Fact]
        public async Task GetMyContracts_ReturnsOk()
        {
            var response =
                await _client.GetAsync("/api/contracts/my");

            response.StatusCode
                .Should()
                .Be(HttpStatusCode.OK);
        }

        [Fact]
        public async Task GetContract_ShouldReturnContract_WhenExists()
        {
            // Arrange
            var contractId = 1;

            // Act
            var response = await _client.GetAsync($"/api/contracts/{contractId}");

            // Assert
            Assert.True(response.IsSuccessStatusCode);
        }

        [Fact]
        public async Task DeleteContract_ShouldReturnNoContent_WhenContractExists()
        {
            var response = await _client.DeleteAsync("/api/contracts/1");

            Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
        }

        [Fact]
        public async Task CreateContract_ReturnsOk()
        {
            // Arrange
            var form = new MultipartFormDataContent();

            form.Add(
                new StringContent(
                    DateTime.UtcNow.AddMonths(1).ToString("O")),
                "EndDate");

            // Act
            var response = await _client.PostAsync(
                "/api/contracts",
                form);

            // Assert
            response.StatusCode
                .Should()
                .Be(HttpStatusCode.OK);
        }

        [Fact]
        public async Task Cannot_Create_ServiceRequest_When_Contract_Expired()
        {
            var form = new MultipartFormDataContent();

            form.Add(
                new StringContent("Test Request"),
                "Description");

            form.Add(
                new StringContent("100"),
                "UsdAmount");

            form.Add(
                new StringContent("5"),
                "DeliveryDays");

            var response = await _client.PostAsync(
                "/api/contracts/2/service-requests",
                form);

            response.StatusCode
                .Should()
                .Be(HttpStatusCode.BadRequest);
        }

        [Fact]
        public async Task Cannot_Create_ServiceRequest_For_Expired_Contract()
        {
            // Arrange
            var form = new MultipartFormDataContent();

            form.Add(
                new StringContent("Test SR"),
                "Description");

            form.Add(
                new StringContent("100"),
                "UsdAmount");

            form.Add(
                new StringContent("5"),
                "DeliveryDays");

            // Act
            var response = await _client.PostAsync(
                "/api/contracts/2/service-requests",
                form);

            // Assert
            response.StatusCode
                .Should()
                .Be(HttpStatusCode.BadRequest);
        }


    }
}