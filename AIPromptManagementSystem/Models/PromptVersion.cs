using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace AIPromptManagementSystem.Models
{
    public class PromptVersion
    {
        [Key]
        public int Id { get; set; }

        [ForeignKey("Prompt")]
        public int PromptId { get; set; }

        [Required]
        public int VersionNumber { get; set; }

        [Required]
        [MinLength(20, ErrorMessage = "PromptText must be at least 20 characters")]
        public string PromptText { get; set; }

        [StringLength(500)]
        public string ChangeNote { get; set; }

        [Required]
        public string CreatedBy { get; set; }

        public DateTime CreatedAt { get; set; }

        public virtual Prompt Prompt { get; set; }
    }
}