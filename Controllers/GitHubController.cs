using GitHubConnector.Models;
using GitHubConnector.Services;
using Microsoft.AspNetCore.Mvc;

namespace GitHubConnector.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class GitHubController : ControllerBase
    {
        private readonly GitHubService _service;

        public GitHubController(GitHubService service)
        {
            _service = service;
        }

       
        [HttpGet("repos")]
        public async Task<IActionResult> GetRepositories([FromQuery] string username)
        {
            if (string.IsNullOrEmpty(username))
                return BadRequest(new { error = "Username is required" });
        
            try
            {
                var repos = await _service.GetRepositories(username);
                return Ok(new { count = repos.Count, data = repos });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { error = ex.Message });
            }
        }

        
        [HttpPost("create-issue")]
        public async Task<IActionResult> CreateIssue([FromBody] CreateIssueRequest request)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            try
            {
                var result = await _service.CreateIssue(request);
                return Ok(new { message = result });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { error = ex.Message });
            }
        }
    }
}