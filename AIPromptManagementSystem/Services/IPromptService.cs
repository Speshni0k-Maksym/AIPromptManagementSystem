using AIPromptManagementSystem.DTOs;
using AIPromptManagementSystem.Models;

namespace AIPromptManagementSystem.Services
{
    /// <summary>
    /// Service interface for managing prompts, versions, and ratings
    /// </summary>
    public interface IPromptService
    {
        /// <summary>
        /// Gets all non-archived prompts with optional filtering and sorting
        /// </summary>
        /// <param name="searchTerm">Optional search term for title/description</param>
        /// <param name="category">Optional category filter</param>
        /// <param name="aiTool">Optional AI tool filter</param>
        /// <param name="sortBy">Sorting option (newest/rating)</param>
        /// <returns>Collection of prompt DTOs for list view</returns>
        Task<IEnumerable<PromptListDto>> GetAllPromptsAsync(string? searchTerm, string? category, string? aiTool, string? sortBy);

        /// <summary>
        /// Gets a single prompt by ID with all related data
        /// </summary>
        /// <param name="id">Prompt ID</param>
        /// <returns>Prompt entity or null if not found</returns>
        Task<Prompt?> GetPromptByIdAsync(int id);

        /// <summary>
        /// Gets detailed information about a prompt
        /// </summary>
        /// <param name="id">Prompt ID</param>
        /// <returns>Prompt details DTO or null if not found</returns>
        Task<PromptDetailsDto?> GetPromptDetailsAsync(int id);

        /// <summary>
        /// Creates a new prompt with initial version
        /// </summary>
        /// <param name="dto">Create prompt data</param>
        /// <returns>Created prompt entity</returns>
        Task<Prompt> CreatePromptAsync(CreatePromptDto dto);

        /// <summary>
        /// Creates a new version of an existing prompt
        /// </summary>
        /// <param name="dto">New version data</param>
        /// <returns>Created version entity</returns>
        /// <exception cref="InvalidOperationException">Thrown when prompt is archived or not found</exception>
        Task<PromptVersion> CreateNewVersionAsync(CreatePromptVersionDto dto);

        /// <summary>
        /// Rates a prompt (creates or updates user rating)
        /// </summary>
        /// <param name="dto">Rating data</param>
        /// <returns>True if successful, false otherwise</returns>
        Task<bool> RatePromptAsync(RatePromptDto dto);

        /// <summary>
        /// Archives a prompt (makes it unavailable for use)
        /// </summary>
        /// <param name="id">Prompt ID</param>
        /// <returns>True if successful, false otherwise</returns>
        Task<bool> ArchivePromptAsync(int id);

        /// <summary>
        /// Updates the average rating for a prompt based on all user ratings
        /// </summary>
        /// <param name="promptId">Prompt ID</param>
        /// <returns>Updated average rating</returns>
        Task<double> UpdateAverageRatingAsync(int promptId);

        /// <summary>
        /// Gets all versions of a prompt
        /// </summary>
        /// <param name="promptId">Prompt ID</param>
        /// <returns>Collection of prompt versions</returns>
        Task<IEnumerable<PromptVersion>> GetVersionsByPromptIdAsync(int promptId);
    }
}