namespace AIPromptManagementSystem.DTOs
{
    public class UsePromptDto
    {
        public int PromptId { get; set; }
        public string PromptTitle { get; set; }
        public string UserName { get; set; }
        public string AITool { get; set; }
        public string Category { get; set; }
        public DateTime UsedAt { get; set; }
    }
}