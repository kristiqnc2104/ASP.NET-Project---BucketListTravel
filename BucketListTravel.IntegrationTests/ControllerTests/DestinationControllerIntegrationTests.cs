using System.Net;
using Microsoft.AspNetCore.Mvc.Testing;

namespace BucketListTravel.IntegrationTests.ControllerTests
{
    [TestFixture]
    public class DestinationControllerIntegrationTests
    {
        private BucketListTravelWebApplicationFactory<Program> _factory = null!;
        private HttpClient _client = null!;
        private HttpClient _noRedirectClient = null!;

        [OneTimeSetUp]
        public void OneTimeSetUp()
        {
            // Arrange
            _factory = new BucketListTravelWebApplicationFactory<Program>();
            _client = _factory.CreateClient();
            _noRedirectClient = _factory.CreateClient(new WebApplicationFactoryClientOptions
            {
                AllowAutoRedirect = false
            });
        }

        [OneTimeTearDown]
        public void OneTimeTearDown()
        {
            _noRedirectClient.Dispose();
            _client.Dispose();
            _factory.Dispose();
        }

        [Test]
        public async Task Index_AnonymousUser_ReturnsPaginatedHtmlWithSeededDestinations()
        {
            // Arrange & Act
            HttpResponseMessage firstPageResponse = await _client.GetAsync("/Destination");
            string firstPageContent = await firstPageResponse.Content.ReadAsStringAsync();

            HttpResponseMessage secondPageResponse = await _client.GetAsync("/Destination?page=2");
            string secondPageContent = await secondPageResponse.Content.ReadAsStringAsync();

            // Assert
            Assert.That(firstPageResponse.StatusCode, Is.EqualTo(HttpStatusCode.OK));
            Assert.That(firstPageResponse.Content.Headers.ContentType?.MediaType, Is.EqualTo("text/html"));
            Assert.That(firstPageContent, Does.Contain("Banff National Park"));
            Assert.That(firstPageContent, Does.Contain("Bora Bora"));

            Assert.That(secondPageResponse.StatusCode, Is.EqualTo(HttpStatusCode.OK));
            Assert.That(secondPageContent, Does.Contain("Santorini"));
        }

        [Test]
        public async Task Index_AnonymousUserWithSearchTerm_ReturnsFilteredDestination()
        {
            // Arrange & Act
            HttpResponseMessage response = await _client.GetAsync("/Destination?searchTerm=Kyoto");
            string content = await response.Content.ReadAsStringAsync();

            // Assert
            Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.OK));
            Assert.That(content, Does.Contain("Kyoto"));
            Assert.That(content, Does.Not.Contain("Bora Bora"));
        }

        [Test]
        public async Task Details_AnonymousUserExistingSeededDestination_ReturnsOkWithDetails()
        {
            // Arrange & Act
            HttpResponseMessage response = await _client.GetAsync("/Destination/Details/1");
            string content = await response.Content.ReadAsStringAsync();

            // Assert
            Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.OK));
            Assert.That(response.Content.Headers.ContentType?.MediaType, Is.EqualTo("text/html"));
            Assert.That(content, Does.Contain("Santorini"));
            Assert.That(content, Does.Contain("Greece"));
        }

        [Test]
        public async Task Details_AnonymousUserNonExistingDestination_ReturnsNotFoundStatus()
        {
            // Arrange & Act
            HttpResponseMessage response = await _client.GetAsync("/Destination/Details/9999");

            // Assert
            Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.NotFound));
            Assert.That(response.Content.Headers.ContentType?.MediaType, Is.EqualTo("text/html"));
        }

        [Test]
        public async Task Details_AnonymousUserInvalidNegativeId_ReturnsBadRequestStatus()
        {
            // Arrange & Act
            HttpResponseMessage response = await _client.GetAsync("/Destination/Details/-1");

            // Assert
            Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.BadRequest));
            Assert.That(response.Content.Headers.ContentType?.MediaType, Is.EqualTo("text/html"));
        }

        [Test]
        public async Task Manage_AnonymousUser_RedirectsToIdentityLoginPage()
        {
            // Arrange & Act
            HttpResponseMessage response = await _noRedirectClient.GetAsync("/Destination/Manage");

            // Assert
            Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.Redirect));
            Assert.That(response.Headers.Location?.ToString(), Does.Contain("/Identity/Account/Login"));
        }

        [Test]
        public async Task AdminDashboard_AnonymousUser_RedirectsToIdentityLoginPage()
        {
            // Arrange & Act
            HttpResponseMessage response = await _noRedirectClient.GetAsync("/Admin/Dashboard");

            // Assert
            Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.Redirect));
            Assert.That(response.Headers.Location?.ToString(), Does.Contain("/Identity/Account/Login"));
        }

        [Test]
        public async Task GetSuggestionsApi_ValidSearchTerm_ReturnsOkJsonWithMatchingDestination()
        {
            // Arrange & Act
            HttpResponseMessage response = await _client.GetAsync("/api/destinations/suggestions?term=San");
            string json = await response.Content.ReadAsStringAsync();

            // Assert
            Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.OK));
            Assert.That(response.Content.Headers.ContentType?.MediaType, Is.EqualTo("application/json"));
            Assert.That(json, Does.Contain("Santorini"));
        }

        [Test]
        public async Task GetSuggestionsApi_TermExceedingMaxLength_ReturnsBadRequest()
        {
            // Arrange
            string longTerm = new string('a', 105);

            // Act
            HttpResponseMessage response = await _client.GetAsync($"/api/destinations/suggestions?term={longTerm}");

            // Assert
            Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.BadRequest));
        }
    }
}

