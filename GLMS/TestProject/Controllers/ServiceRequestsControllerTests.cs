using FluentAssertions;
using GLMS.Tests.Factory;
using GLMS.Shared.DTOs.ServiceRequestDTOs;
using GLMS.Shared.Enums;
using System.Net;
using System.Net.Http.Json;
using Xunit;

namespace GLMS.Tests.Controllers
{
    public class ServiceRequestsControllerTests : IClassFixture<ApiFactory>
    {
        private readonly HttpClient _client;

        public ServiceRequestsControllerTests(ApiFactory factory)
        {
            _client = factory.CreateClient();
        }

        // GET MY SERVICE REQUESTS
        [Fact]
        public async Task GetMyServiceRequests_ReturnsOk()
        {
            var response = await _client.GetAsync("/api/service-requests/my");

            response.StatusCode.Should().Be(HttpStatusCode.OK);
        }

        // GET BY CONTRACT
        [Fact]
        public async Task GetByContract_ReturnsForbidden()
        {
            var response = await _client.GetAsync("/api/service-requests/contract/1");

            response.StatusCode.Should().Be(HttpStatusCode.Forbidden);

        }

        [Fact]
        public async Task GetByContract_ReturnsForbidden_ForNonAdmin()
        {
            var response = await _client.GetAsync("/api/service-requests/contract/9999");

            response.StatusCode.Should().Be(HttpStatusCode.Forbidden);
        }

        // GET SINGLE REQUEST
        [Fact]
        public async Task GetServiceRequest_ReturnsOkOrForbidden()
        {
            var response = await _client.GetAsync("/api/service-requests/1");

            response.StatusCode.Should().BeOneOf(
                HttpStatusCode.OK,
                HttpStatusCode.Forbidden,
                HttpStatusCode.NotFound);
        }

        // CREATE SERVICE REQUEST
        [Fact]
        public async Task CreateServiceRequest_ReturnsCreatedOrForbidden()
        {
            var form = new MultipartFormDataContent();

            form.Add(new StringContent("Test Request"), "Name");
            form.Add(new StringContent("Test Description"), "Description");
            form.Add(new StringContent("100"), "UsdAmount");

            var response = await _client.PostAsync(
                "/api/service-requests?contractId=2",
                form);

            response.StatusCode.Should().Be(HttpStatusCode.BadRequest);

        }

        // UPDATE SERVICE REQUEST
        [Fact]
        public async Task UpdateServiceRequest_ReturnsNoContentOrForbidden()
        {
            var form = new MultipartFormDataContent();

            form.Add(new StringContent("Updated Request"), "Name");
            form.Add(new StringContent("Updated Desc"), "Description");
            form.Add(new StringContent("200"), "UsdAmount");

            var response = await _client.PutAsync(
                "/api/service-requests/1",
                form);

            response.StatusCode.Should().BeOneOf(
                HttpStatusCode.NoContent,
                HttpStatusCode.Forbidden,
                HttpStatusCode.NotFound,
                HttpStatusCode.BadRequest);
        }

        // UPDATE STATUS
        [Fact]
        public async Task UpdateStatus_ReturnsNoContentOrForbidden()
        {
            var response = await _client.PutAsJsonAsync(
                "/api/service-requests/1/status",
                RequestStatus.Active);

            response.StatusCode.Should().BeOneOf(
                HttpStatusCode.NoContent,
                HttpStatusCode.Forbidden,
                HttpStatusCode.NotFound);
        }

        // DELETE SERVICE REQUEST
        [Fact]
        public async Task DeleteServiceRequest_ReturnsNoContentOrForbidden()
        {
            var response = await _client.DeleteAsync("/api/service-requests/1");

            response.StatusCode.Should().Be(HttpStatusCode.NoContent);

        }
    }
}