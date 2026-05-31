using AIPromptManagementSystem.DTOs;
using AIPromptManagementSystem.Models;

namespace AIPromptManagementSystem.Services
{
    /// <summary>
    /// Service interface for Azure Table Storage operations
    /// </summary>
    public interface IAzureTableService
    {
        /// <summary>
        /// Logs prompt usage to Azure Table Storage
        /// </summary>
        /// <param name="usage">Usage data to log</param>
        Task LogUsageAsync(UsePromptDto usage);

        /// <summary>
        /// Gets total number of usage records
        /// </summary>
        /// <returns>Count of usage records</returns>
        Task<int> GetTotalUsagesCountAsync();

        /// <summary>
        /// Gets all usage records from Azure Table Storage
        /// </summary>
        /// <returns>Collection of usage records</returns>
        Task<IEnumerable<PromptUsageHistoryEntity>> GetAllUsagesAsync();
    }
}