using IdeaCenter_ExamPrepLast.DTO;
using RestSharp;
using RestSharp.Authenticators;
using System.Net;
using System.Text.Json;

namespace IdeaCenter_ExamPrepLast
{
    public class Tests
    {
        private const string BaseUrl = "http://144.91.123.158:82/";
        private static readonly string Email =
     Environment.GetEnvironmentVariable("TEST_EMAIL")!;

        private static readonly string Password =
            Environment.GetEnvironmentVariable("TEST_PASSWORD")!;
        private static RestClient client = null!;
        private static string? ideaId;

        [OneTimeSetUp]
        public async Task Authenticate()
        {
            var loginClient = new RestClient(BaseUrl);
            var loginRequest = new RestRequest("api/User/Authentication", Method.Post);
            loginRequest.AddJsonBody(new { email = Email, password = Password });
            RestResponse<AuthenticationDTO> loginResponse = await loginClient.ExecuteAsync<AuthenticationDTO>(loginRequest);

            Assert.That(loginResponse.StatusCode, Is.EqualTo(HttpStatusCode.OK), "Authentication failed.");
            Assert.That(loginResponse.Data, Is.Not.Null, "Response data is null.");
            Assert.That(loginResponse.Data!.AccessToken, Is.Not.Null.And.Not.Empty, "Access token is null or empty.");

            client = new RestClient(new RestClientOptions(BaseUrl)
            {
                Authenticator = new JwtAuthenticator(loginResponse.Data.AccessToken)
            });
            
        }
        [OneTimeTearDown]
        public void DisposeClient()
        {
            client?.Dispose();
           
        }

       [Test, Order(1)]
            public async Task CreateIdea_WithRequiredFields_ShouldSucceed()
            {
                var request = new RestRequest("api/Idea/Create", Method.Post);

                var idea = new IdeaDTO
                {
                    Title = "Test Idea " + Guid.NewGuid().ToString(),
                    Description = "This is my test idea",
                    Url = ""
                };

                request.AddJsonBody(idea);

                RestResponse<ApiResponseDTO> response =
                    await client.ExecuteAsync<ApiResponseDTO>(request);

                Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.OK));
                Assert.That(response.Data, Is.Not.Null, "Response data is null.");
                Assert.That(response.Data!.Msg, Is.EqualTo("Successfully created!"));
        }
        [Test, Order(2)]
        public async Task GetAllIdeas_ShouldSucceed()
        {
            var request = new RestRequest("api/Idea/All", Method.Get);

            var response = await client.ExecuteAsync(request);

            Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.OK));

            using var json = JsonDocument.Parse(response.Content!);

            var ideas = json.RootElement;

            Assert.That(ideas.ValueKind, Is.EqualTo(JsonValueKind.Array));
            Assert.That(ideas.GetArrayLength(), Is.GreaterThan(0));

            ideaId = ideas[ideas.GetArrayLength() - 1]
                .GetProperty("id").GetString();

            Assert.That(ideaId, Is.Not.Null.And.Not.Empty);

            Console.WriteLine(ideaId);
        }
        [Test, Order(3)]
        public async Task EditLastCreatedIdea_ShouldSucceed()
        {
            var request = new RestRequest("api/Idea/Edit", Method.Put);

            request.AddQueryParameter("ideaId", ideaId);

            request.AddJsonBody(new IdeaDTO
            {
                Title = "Edited Test Idea",
                Description = "This is my edited test idea",
                Url = ""
            });

            RestResponse<ApiResponseDTO> response =
                await client.ExecuteAsync<ApiResponseDTO>(request);

            Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.OK));

            Assert.That(response.Data!.Msg, Is.EqualTo("Edited successfully"));
        }
        [Test, Order(4)]
        public async Task DeleteEditedIdea_ShouldSucceed()
        {
            var request = new RestRequest("api/Idea/Delete", Method.Delete);

            request.AddQueryParameter("ideaId", ideaId);

            RestResponse response = await client.ExecuteAsync(request);

            Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.OK));

            Assert.That(response.Content, Does.Contain("The idea is deleted!"));
        }
        [Test, Order(5)]
        public async Task CreateIdea_WithoutRequiredFields_ShouldFail()
        {
            var request = new RestRequest("api/Idea/Create", Method.Post);

            request.AddJsonBody(new
            {
                url = ""
            });

            RestResponse response = await client.ExecuteAsync(request);

            Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.BadRequest));
        }
        [Test, Order(6)]
        public async Task EditNonExistingIdea_ShouldFail()
        {
            var request = new RestRequest("api/Idea/Edit", Method.Put);

            string invalidIdeaId = Guid.NewGuid().ToString();

            request.AddQueryParameter("ideaId", invalidIdeaId);

            request.AddJsonBody(new IdeaDTO
            {
                Title = "Edited Test Idea",
                Description = "This is my edited test idea",
                Url = ""
            });

            RestResponse response = await client.ExecuteAsync(request);

            Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.BadRequest));

            Assert.That(response.Content, Does.Contain("There is no such idea!"));
        }
        [Test, Order(7)]
        public async Task DeleteNonExistingIdea_ShouldFail()
        {
            var request = new RestRequest("api/Idea/Delete", Method.Delete);

            string invalidIdeaId = Guid.NewGuid().ToString();

            request.AddQueryParameter("ideaId", invalidIdeaId);

            RestResponse response = await client.ExecuteAsync(request);

            Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.BadRequest));

            Assert.That(response.Content, Does.Contain("There is no such idea!"));
        }
    }
}
