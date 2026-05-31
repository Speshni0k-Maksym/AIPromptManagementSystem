using System;

namespace AIPromptManagementSystem.DTOs
{
    public class PromptDetailsDto
    {
        public int Id { get; set; }
        public string Title { get; set; }
        public string Description { get; set; }
        public string CurrentText { get; set; }
        public string Category { get; set; }
        public string AITool { get; set; }
        public string Author { get; set; }
        public double AverageRating { get; set; }
        public int CurrentVersion { get; set; }
        public DateTime CreatedAt { get; set; }
        public DateTime UpdatedAt { get; set; }
        public bool IsArchived { get; set; }
    }
}