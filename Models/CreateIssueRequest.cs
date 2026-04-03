using System.ComponentModel.DataAnnotations;

namespace GitHubConnector.Models
{
    public class CreateIssueRequest
    {
        [Required]
        public string Owner { get; set; }

        [Required]
        public string Repo { get; set; }

        [Required]
        public string Title { get; set; }

        public string Body { get; set; }
    }
}