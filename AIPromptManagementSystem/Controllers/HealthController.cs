using AIPromptManagementSystem.Data;
using AIPromptManagementSystem.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace AIPromptManagementSystem.Controllers
{
    [ApiController]
    public class HealthController : ControllerBase
    {
        private readonly ApplicationDbContext _context;
        private readonly IAzureTableService _azureTableService;
        private readonly IConfiguration _configuration;

        public HealthController(ApplicationDbContext context, IAzureTableService azureTableService, IConfiguration configuration)
        {
            _context = context;
            _azureTableService = azureTableService;
            _configuration = configuration;
        }

        [HttpGet("/health")]
        public async Task<IActionResult> Health()
        {
            var totalPrompts = await _context.Prompts.CountAsync(p => !p.IsArchived);
            var totalUsages = await _azureTableService.GetTotalUsagesCountAsync();

            var healthData = new
            {
                ApplicationName = "AI Prompt Management System",
                Environment = _configuration["ASPNETCORE_ENVIRONMENT"] ?? "Development",
                UTCTime = DateTime.UtcNow,
                TotalPrompts = totalPrompts,
                TotalUsages = totalUsages
            };

            return Ok(healthData);
        }
    }
}