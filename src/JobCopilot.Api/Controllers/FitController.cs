using Microsoft.AspNetCore.Mvc;
namespace JobCopilot.Api.Controllers;
[ApiController][Route("api/[controller]")]
public class FitController : ControllerBase
{
    public record FitRequest(string JobDescription, string[] Skills, double Years, int NoticeDays);
    [HttpPost] public IActionResult Score(FitRequest r)
    {
        // v0.1: keyword overlap scoring; v0.2: LLM extraction + tailored bullets
        var jd = r.JobDescription.ToLowerInvariant();
        var matched = r.Skills.Where(s => jd.Contains(s.ToLowerInvariant())).ToArray();
        var score = r.Skills.Length == 0 ? 0 : matched.Length * 40 / r.Skills.Length;
        return Ok(new { score, matched, missing = r.Skills.Except(matched) });
    }
}
