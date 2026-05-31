using Azure;
using Azure.Data.Tables;

namespace AIPromptManagementSystem.Models
{
    public class PromptUsageHistoryEntity : ITableEntity
    {
        public string PromptId { get; set; }
        public string PromptTitle { get; set; }
        public string UserName { get; set; }
        public string AITool { get; set; }
        public string Category { get; set; }
        public DateTime UsedAt { get; set; }

        public string PartitionKey { get; set; }
        public string RowKey { get; set; }
        public DateTimeOffset? Timestamp { get; set; }
        public ETag ETag { get; set; }
    }
}