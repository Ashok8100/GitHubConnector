using Newtonsoft.Json;

namespace GitHubConnector.Models
{
    public class RepositoryModel
    {
        [JsonProperty("name")]
        public string? Name { get; set; }

        [JsonProperty("html_url")]
        public string? HtmlUrl { get; set; }
    }
}