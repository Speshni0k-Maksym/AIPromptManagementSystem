using AIPromptManagementSystem.DTOs;
using AIPromptManagementSystem.Services;
using AIPromptManagementSystem.ViewModels;
using Microsoft.AspNetCore.Mvc;

namespace AIPromptManagementSystem.Controllers
{
    /// <summary>
    /// Controller for managing AI prompts
    /// </summary>
    public class PromptsController : Controller
    {
        private readonly IPromptService _promptService;
        private readonly IAzureTableService _azureTableService;

        public PromptsController(IPromptService promptService, IAzureTableService azureTableService)
        {
            _promptService = promptService;
            _azureTableService = azureTableService;
        }

        /// <summary>
        /// Displays list of all prompts with search and filter options
        /// </summary>
        public async Task<IActionResult> Index(string? searchTerm, string? category, string? aiTool, string? sortBy)
        {
            var prompts = await _promptService.GetAllPromptsAsync(searchTerm, category, aiTool, sortBy);

            ViewBag.Categories = GetCategories();
            ViewBag.AITools = GetAITools();
            ViewBag.SelectedCategory = category;
            ViewBag.SelectedAITool = aiTool;
            ViewBag.SearchTerm = searchTerm;
            ViewBag.SortBy = sortBy;

            return View(prompts);
        }

        /// <summary>
        /// Displays form for creating a new prompt
        /// </summary>
        public IActionResult Create()
        {
            ViewBag.Categories = GetCategories();
            ViewBag.AITools = GetAITools();
            return View();
        }

        /// <summary>
        /// Handles creation of a new prompt
        /// </summary>
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(CreatePromptDto dto)
        {
            if (!ModelState.IsValid)
            {
                ViewBag.Categories = GetCategories();
                ViewBag.AITools = GetAITools();
                return View(dto);
            }

            var prompt = await _promptService.CreatePromptAsync(dto);
            return RedirectToAction(nameof(Details), new { id = prompt.Id });
        }

        /// <summary>
        /// Displays detailed view of a specific prompt
        /// </summary>
        public async Task<IActionResult> Details(int id)
        {
            var prompt = await _promptService.GetPromptDetailsAsync(id);
            if (prompt == null)
                return NotFound();

            var versions = await _promptService.GetVersionsByPromptIdAsync(id);

            var viewModel = new PromptDetailsViewModel
            {
                Prompt = prompt,
                Versions = versions.ToList(),
                RatePrompt = new RatePromptDto { PromptId = id },
                CreateVersion = new CreatePromptVersionDto { PromptId = id }
            };

            return View(viewModel);
        }

        /// <summary>
        /// Displays form for creating a new version of a prompt
        /// </summary>
        public async Task<IActionResult> CreateVersion(int id)
        {
            var prompt = await _promptService.GetPromptDetailsAsync(id);
            if (prompt == null)
                return NotFound();

            ViewBag.CurrentVersion = prompt.CurrentVersion;
            ViewBag.CurrentText = prompt.CurrentText;

            return View(new CreatePromptVersionDto { PromptId = id });
        }

        /// <summary>
        /// Handles creation of a new prompt version
        /// </summary>
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> CreateVersion(CreatePromptVersionDto dto)
        {
            if (!ModelState.IsValid)
            {
                var prompt = await _promptService.GetPromptDetailsAsync(dto.PromptId);
                ViewBag.CurrentVersion = prompt?.CurrentVersion;
                ViewBag.CurrentText = prompt?.CurrentText;
                return View(dto);
            }

            try
            {
                await _promptService.CreateNewVersionAsync(dto);
                return RedirectToAction(nameof(Details), new { id = dto.PromptId });
            }
            catch (InvalidOperationException ex)
            {
                ModelState.AddModelError("", ex.Message);
                return View(dto);
            }
        }

        /// <summary>
        /// Handles rating submission for a prompt
        /// </summary>
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Rate(int id, RatePromptDto dto)
        {
            dto.PromptId = id;

            if (!ModelState.IsValid)
                return RedirectToAction(nameof(Details), new { id });

            await _promptService.RatePromptAsync(dto);
            return RedirectToAction(nameof(Details), new { id });
        }

        /// <summary>
        /// Archives a prompt (makes it unavailable)
        /// </summary>
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Archive(int id)
        {
            await _promptService.ArchivePromptAsync(id);
            return RedirectToAction(nameof(Index));
        }

        /// <summary>
        /// Logs prompt usage to Azure Table Storage
        /// </summary>
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> UsePrompt(int id, string userName, string aiTool)
        {
            var prompt = await _promptService.GetPromptDetailsAsync(id);
            if (prompt == null || prompt.IsArchived)
                return NotFound();

            var usage = new UsePromptDto
            {
                PromptId = id,
                PromptTitle = prompt.Title,
                UserName = string.IsNullOrEmpty(userName) ? "Anonymous" : userName,
                AITool = aiTool,
                Category = prompt.Category,
                UsedAt = DateTime.UtcNow
            };

            await _azureTableService.LogUsageAsync(usage);
            TempData["Success"] = $"Prompt \"{prompt.Title}\" usage logged successfully!";

            return RedirectToAction(nameof(Details), new { id });
        }

        private List<string> GetCategories()
        {
            return new List<string>
            {
                "Code Generation", "Bug Fixing", "Testing", "Documentation",
                "UI Design", "Business Analysis", "Learning", "Prompt Details"
            };
        }

        private List<string> GetAITools()
        {
            return new List<string>
            {
                "ChatGPT", "Copilot", "Claude", "Gemini"
            };
        }
    }
}