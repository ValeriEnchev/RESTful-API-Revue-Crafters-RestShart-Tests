using RestSharp;
using RestSharp.Authenticators;
using RevueCraftersTests.Models;
using System.Net;
using System.Text.Json;
//using Newtonsoft.Json;

namespace RevueCraftersTests
{
    public class RevueCraftersTests
    {
        private RestClient client;
        private RestRequest? request;
        private RestResponse? response;
        private const string BaseUrl = "https://d2925tksfvgq8c.cloudfront.net";

        private const string Email = "valee70@example.com";
        private const string Password = "121314";

        private static string lastCreatedRevueId = "";
        private static Random random = new Random();

        [OneTimeSetUp]
        public void Setup()
        {
            string jwtToken = GetJwtToken(Email, Password);
            RestClientOptions? options = new RestClientOptions(BaseUrl)
            {
                Authenticator = new JwtAuthenticator(jwtToken),
            };
            client = new RestClient(options);
        }

        [OneTimeTearDown]
        public void TearDown()
        {
            client.Dispose();
        }

        // Get a new JWT Token from App
        private string GetJwtToken(string email, string password)
        {
            RestClient tmpClient = new RestClient(BaseUrl);
            request = new RestRequest("/api/User/Authentication");
            request.AddJsonBody(new { email, password });
            response = tmpClient.Post(request);

            JsonElement content = JsonSerializer.Deserialize<JsonElement>(response.Content);
            //var content = JsonConvert.DeserializeObject<JObject>(response.Content);
            string token = content.GetProperty("accessToken").ToString() ?? String.Empty;
            return token;
        }

        private static string GetRandomString(int length)
        {
            const string? chars = "ABCDEFGHIJKLMNOPQRSTUVWXYZabcdefghijklmnopqrstuvwxyz0123456789";
            char[] stringChars = new char[length];

            for (int i = 0; i < length; i++)
            {
                stringChars[i] = chars[random.Next(chars.Length)];
            }

            return new string(stringChars);
        }

        [Test, Order(1)]
        public void Test1_CreateRevue_PushRevueWithRequiredFields_ShouldReturnStatusOK()
        {
            string title = $"Revue_{GetRandomString(6)}";
            RevueDTO? revue = new RevueDTO
            {
                Title = title,
                Description = $"Description {GetRandomString(10)}"
            };
            request = new RestRequest("/api/Revue/Create");
            request.AddJsonBody(revue);
            response = client.Post(request);

            Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.OK));

            ApiResponseDTO? responseJson = JsonSerializer.Deserialize<ApiResponseDTO>(response.Content);
            Assert.That(responseJson?.Msg, Is.EqualTo("Successfully created!"));
        }

        [Test, Order(2)]
        public void Test2_GetAllRevues_ShouldReturnNotEmptyArrayWithAllRevuesWithStatusOK()
        {
            request = new RestRequest("/api/Revue/All");
            response = client.Get(request);

            Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.OK));

            List<ApiResponseDTO>? jsonResponse = JsonSerializer.Deserialize<List<ApiResponseDTO>>(response.Content);
            
            Assert.That(jsonResponse, Is.InstanceOf<List<ApiResponseDTO>>());
            Assert.That(jsonResponse.Count, Is.GreaterThan(0));
            Assert.That(jsonResponse, Is.Not.Empty);

            lastCreatedRevueId = jsonResponse[jsonResponse.Count() - 1].RevueId ?? "";
            Console.WriteLine(lastCreatedRevueId);
        }

        [Test, Order(3)]
        public void Test3_EditLastCreatedRevue_ShouldReturnOK()
        {
            string title = $"Edited_{GetRandomString(8)}";
            RevueDTO? revue = new RevueDTO
            {
                Title = title,
                Description = $"Description edited {GetRandomString(5)}"
            };
            request = new RestRequest("/api/Revue/Edit");
            request.AddQueryParameter("revueId", lastCreatedRevueId);
            request.AddJsonBody(revue);
            response = client.Put(request);

            Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.OK));

            ApiResponseDTO? responseJson = JsonSerializer.Deserialize<ApiResponseDTO>(response.Content);
            Assert.That(responseJson?.Msg, Is.EqualTo("Edited successfully"));
        }

        [Test, Order(4)]
        public void Test4_DeleteRevue_ShouldReturnOK()
        {
            request = new RestRequest("/api/Revue/Delete");
            request.AddQueryParameter("revueId", lastCreatedRevueId);
            response = client.Delete(request);

            Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.OK));

            ApiResponseDTO? responseJson = JsonSerializer.Deserialize<ApiResponseDTO>(response.Content);
            Assert.That(responseJson?.Msg, Is.EqualTo("The revue is deleted!"));
        }

        [Test, Order(5)]
        public void Test5_CreateRevue_TryPushRevueWithoutRequiredFields_ShouldReturnStatusBadRequest()
        {
            RevueDTO? revue = new RevueDTO
            {
                Title = "",
                Description = ""
            };
            request = new RestRequest("/api/Revue/Create");
            request.AddJsonBody(revue);
            response = client.Execute(request, Method.Post);

            Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.BadRequest));
        }

        [Test, Order(6)]
        public void Test6_EditLastCreatedRevue_ShouldReturnStatusBadRequest()
        {
            RevueDTO? revue = new RevueDTO
            {
                Title = "Unexisting title",
                Description = "Unexisting description"
            };
            request = new RestRequest("/api/Revue/Edit");
            request.AddQueryParameter("revueId", lastCreatedRevueId);
            request.AddJsonBody(revue);
            response = client.Execute(request, Method.Put);

            Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.BadRequest));

            ApiResponseDTO? responseJson = JsonSerializer.Deserialize<ApiResponseDTO>(response.Content);
            Assert.That(responseJson?.Msg, Is.EqualTo("There is no such revue!"));
        }

        [Test, Order(7)]
        public void Test7DeleteRevue_ShouldReturnBadRequest()
        {
            request = new RestRequest("/api/Revue/Delete");
            request.AddQueryParameter("revueId", lastCreatedRevueId);
            response = client.Execute(request, Method.Delete);

            Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.BadRequest));

            ApiResponseDTO? responseJson = JsonSerializer.Deserialize<ApiResponseDTO>(response.Content);
            Assert.That(responseJson?.Msg, Is.EqualTo("There is no such revue!"));
        }
    }
}