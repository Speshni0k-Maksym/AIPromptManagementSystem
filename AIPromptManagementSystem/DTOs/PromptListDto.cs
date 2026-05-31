namespace AIPromptManagementSystem.DTOs
{
    public class PromptListDto
    {
        public int Id { get; set; }
        public string Title { get; set; }
        public string Category { get; set; }
        public string AITool { get; set; }
        public string Author { get; set; }
        public double AverageRating { get; set; }
        public int CurrentVersion { get; set; }
    }
}