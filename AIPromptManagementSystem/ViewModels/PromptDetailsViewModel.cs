using AIPromptManagementSystem.DTOs;
using AIPromptManagementSystem.Models;
using System.Collections.Generic;

namespace AIPromptManagementSystem.ViewModels
{
    public class PromptDetailsViewModel
    {
        public PromptDetailsDto Prompt { get; set; }
        public List<PromptVersion> Versions { get; set; }
        public RatePromptDto RatePrompt { get; set; }
        public CreatePromptVersionDto CreateVersion { get; set; }
    }
}