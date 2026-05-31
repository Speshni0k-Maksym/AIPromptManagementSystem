using AIPromptManagementSystem.Models;
using AIPromptManagementSystem.Services;
using Microsoft.AspNetCore.Mvc;

namespace AIPromptManagementSystem.Controllers
{
    /// <summary>
    /// Controller for displaying prompt usage history
    /// </summary>
    public class HistoryController : Controller
    {
        private readonly IAzureTableService _azureTableService;

        public HistoryController(IAzureTableService azureTableService)
        {
            _azureTableService = azureTableService;
        }

        /// <summary>
        /// Displays the usage history page with records from Azure Table Storage
        /// </summary>
        public async Task<IActionResult> Index()
        {
            var usages = await _azureTableService.GetAllUsagesAsync();
            return View(usages);
        }
    }
}