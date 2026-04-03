using GitHubConnector.Configurations;
using GitHubConnector.Models;
using Microsoft.Extensions.Options;
using Newtonsoft.Json;
using System.Net.Http.Headers;
using System.Text;

namespace GitHubConnector.Services
{
    public class GitHubService
    {
        private readonly HttpClient _httpClient;
        private readonly GitHubSettings _settings;

        public GitHubService(HttpClient httpClient, IOptions<GitHubSettings> settings)
        {
            _httpClient = httpClient;
            _settings = settings.Value;
            var token = Environment.GetEnvironmentVariable(_settings.TokenName);

            _httpClient.BaseAddress = new Uri(_settings.BaseUrl);

           
            _httpClient.DefaultRequestHeaders.UserAgent.ParseAdd("DotNetApp");

            
            _httpClient.DefaultRequestHeaders.Authorization =
                new AuthenticationHeaderValue("Bearer", token);
        }

       
        public async Task<List<RepositoryModel>> GetRepositories(string username)
        {
            var response = await _httpClient.GetAsync($"users/{username}/repos");

            if (!response.IsSuccessStatusCode)
            {
                var error = await response.Content.ReadAsStringAsync();
                throw new ApplicationException($"GitHub API failed: {error}");
            }

            var json = await response.Content.ReadAsStringAsync();

            return JsonConvert.DeserializeObject<List<RepositoryModel>>(json) ?? new List<RepositoryModel>();
        }

       
        public async Task<string> CreateIssue(CreateIssueRequest request)
        {
            var payload = new
            {
                title = request.Title,
                body = request.Body
            };

            var content = new StringContent(
                JsonConvert.SerializeObject(payload),
                Encoding.UTF8,
                "application/json");

            var response = await _httpClient.PostAsync(
                $"repos/{request.Owner}/{request.Repo}/issues",
                content);

            if (!response.IsSuccessStatusCode)
            {
                var error = await response.Content.ReadAsStringAsync();
                throw new Exception($"GitHub Error: {error}");
            }

            return "Issue created successfully";
        }
    }
}