using System.ComponentModel.DataAnnotations;

namespace AIPromptManagementSystem.DTOs
{
    public class CreatePromptDto
    {
        [Required(ErrorMessage = "Title cannot be empty")]
        [StringLength(200)]
        public string Title { get; set; }

        [StringLength(500)]
        public string Description { get; set; }

        [Required]
        [MinLength(20, ErrorMessage = "PromptText must be at least 20 characters")]
        public string PromptText { get; set; }

        [Required]
        public string Category { get; set; }

        [Required]
        public string AITool { get; set; }

        [Required]
        public string Author { get; set; }
    }
}