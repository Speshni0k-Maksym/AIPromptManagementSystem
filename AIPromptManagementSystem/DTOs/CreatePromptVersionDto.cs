using System.ComponentModel.DataAnnotations;

namespace AIPromptManagementSystem.DTOs
{
    public class CreatePromptVersionDto
    {
        [Required]
        public int PromptId { get; set; }

        [Required]
        [MinLength(20, ErrorMessage = "PromptText must be at least 20 characters")]
        public string PromptText { get; set; }

        [StringLength(500)]
        public string ChangeNote { get; set; }

        [Required]
        public string CreatedBy { get; set; }
    }
}