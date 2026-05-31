using AIPromptManagementSystem.DTOs;
using AIPromptManagementSystem.Models;
using Azure.Data.Tables;

namespace AIPromptManagementSystem.Services
{
    /// <summary>
    /// Implementation of IAzureTableService for Azure Table Storage
    /// </summary>
    public class AzureTableService : IAzureTableService
    {
        private readonly TableClient _tableClient;

        public AzureTableService(TableServiceClient tableServiceClient)
        {
            _tableClient = tableServiceClient.GetTableClient("PromptUsageHistory");
            _tableClient.CreateIfNotExists();
        }

        /// <inheritdoc/>
        public async Task LogUsageAsync(UsePromptDto usage)
        {
            var entity = new PromptUsageHistoryEntity
            {
                PartitionKey = DateTime.UtcNow.ToString("yyyy-MM-dd"),
                RowKey = Guid.NewGuid().ToString(),
                PromptId = usage.PromptId.ToString(),
                PromptTitle = usage.PromptTitle,
                UserName = usage.UserName,
                AITool = usage.AITool,
                Category = usage.Category,
                UsedAt = usage.UsedAt,
                Timestamp = DateTimeOffset.UtcNow,
                ETag = new Azure.ETag()
            };

            await _tableClient.AddEntityAsync(entity);
        }

        /// <inheritdoc/>
        public async Task<int> GetTotalUsagesCountAsync()
        {
            var count = 0;
            await foreach (var _ in _tableClient.QueryAsync<PromptUsageHistoryEntity>())
            {
                count++;
            }
            return count;
        }

        /// <inheritdoc/>
        public async Task<IEnumerable<PromptUsageHistoryEntity>> GetAllUsagesAsync()
        {
            var usages = new List<PromptUsageHistoryEntity>();
            await foreach (var entity in _tableClient.QueryAsync<PromptUsageHistoryEntity>())
            {
                usages.Add(entity);
            }
            return usages.OrderByDescending(u => u.UsedAt);
        }
    }
}