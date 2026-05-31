using AIPromptManagementSystem.Data;
using AIPromptManagementSystem.DTOs;
using AIPromptManagementSystem.Models;
using Microsoft.EntityFrameworkCore;

namespace AIPromptManagementSystem.Services
{
    /// <summary>
    /// Implementation of IPromptService for managing prompts
    /// </summary>
    public class PromptService : IPromptService
    {
        private readonly ApplicationDbContext _context;

        public PromptService(ApplicationDbContext context)
        {
            _context = context;
        }

        /// <inheritdoc/>
        public async Task<IEnumerable<PromptListDto>> GetAllPromptsAsync(string? searchTerm, string? category, string? aiTool, string? sortBy)
        {
            var query = _context.Prompts
                .Include(p => p.Ratings)
                .Where(p => !p.IsArchived);

            if (!string.IsNullOrEmpty(searchTerm))
            {
                query = query.Where(p => p.Title.Contains(searchTerm) || p.Description.Contains(searchTerm));
            }

            if (!string.IsNullOrEmpty(category))
            {
                query = query.Where(p => p.Category == category);
            }

            if (!string.IsNullOrEmpty(aiTool))
            {
                query = query.Where(p => p.AITool == aiTool);
            }

            var prompts = await query.ToListAsync();

            if (sortBy == "rating")
            {
                prompts = prompts.OrderByDescending(p => p.AverageRating).ToList();
            }
            else
            {
                prompts = prompts.OrderByDescending(p => p.CreatedAt).ToList();
            }

            return prompts.Select(p => new PromptListDto
            {
                Id = p.Id,
                Title = p.Title,
                Category = p.Category,
                AITool = p.AITool,
                Author = p.Author,
                AverageRating = p.AverageRating,
                CurrentVersion = p.CurrentVersion
            });
        }

        /// <inheritdoc/>
        public async Task<Prompt?> GetPromptByIdAsync(int id)
        {
            return await _context.Prompts
                .Include(p => p.Versions)
                .Include(p => p.Ratings)
                .FirstOrDefaultAsync(p => p.Id == id && !p.IsArchived);
        }

        /// <inheritdoc/>
        public async Task<PromptDetailsDto?> GetPromptDetailsAsync(int id)
        {
            var prompt = await GetPromptByIdAsync(id);
            if (prompt == null) return null;

            return new PromptDetailsDto
            {
                Id = prompt.Id,
                Title = prompt.Title,
                Description = prompt.Description,
                CurrentText = prompt.CurrentText,
                Category = prompt.Category,
                AITool = prompt.AITool,
                Author = prompt.Author,
                AverageRating = prompt.AverageRating,
                CurrentVersion = prompt.CurrentVersion,
                CreatedAt = prompt.CreatedAt,
                UpdatedAt = prompt.UpdatedAt,
                IsArchived = prompt.IsArchived
            };
        }

        /// <inheritdoc/>
        public async Task<Prompt> CreatePromptAsync(CreatePromptDto dto)
        {
            var prompt = new Prompt
            {
                Title = dto.Title,
                Description = dto.Description,
                CurrentText = dto.PromptText,
                Category = dto.Category,
                AITool = dto.AITool,
                Author = dto.Author,
                CurrentVersion = 1,
                AverageRating = 0,
                CreatedAt = DateTime.UtcNow,
                UpdatedAt = DateTime.UtcNow,
                IsArchived = false
            };

            _context.Prompts.Add(prompt);
            await _context.SaveChangesAsync();

            var version = new PromptVersion
            {
                PromptId = prompt.Id,
                VersionNumber = 1,
                PromptText = dto.PromptText,
                ChangeNote = "Initial version",
                CreatedBy = dto.Author,
                CreatedAt = DateTime.UtcNow
            };

            _context.PromptVersions.Add(version);
            await _context.SaveChangesAsync();

            return prompt;
        }

        /// <inheritdoc/>
        public async Task<PromptVersion> CreateNewVersionAsync(CreatePromptVersionDto dto)
        {
            var prompt = await _context.Prompts.FindAsync(dto.PromptId);
            if (prompt == null || prompt.IsArchived)
                throw new InvalidOperationException("Prompt not found or archived");

            var newVersionNumber = prompt.CurrentVersion + 1;

            var version = new PromptVersion
            {
                PromptId = dto.PromptId,
                VersionNumber = newVersionNumber,
                PromptText = dto.PromptText,
                ChangeNote = dto.ChangeNote ?? $"Version {newVersionNumber}",
                CreatedBy = dto.CreatedBy,
                CreatedAt = DateTime.UtcNow
            };

            prompt.CurrentText = dto.PromptText;
            prompt.CurrentVersion = newVersionNumber;
            prompt.UpdatedAt = DateTime.UtcNow;

            _context.PromptVersions.Add(version);
            await _context.SaveChangesAsync();

            return version;
        }

        /// <inheritdoc/>
        public async Task<bool> RatePromptAsync(RatePromptDto dto)
        {
            var prompt = await _context.Prompts.AsNoTracking().FirstOrDefaultAsync(p => p.Id == dto.PromptId);
            if (prompt == null || prompt.IsArchived)
                return false;

            var existingRating = await _context.PromptRatings
                .FirstOrDefaultAsync(r => r.PromptId == dto.PromptId && r.UserName == dto.UserName);

            if (existingRating != null)
            {
                existingRating.Rating = dto.Rating;
                existingRating.Comment = dto.Comment;
                existingRating.CreatedAt = DateTime.UtcNow;
                _context.PromptRatings.Update(existingRating);
            }
            else
            {
                var rating = new PromptRating
                {
                    PromptId = dto.PromptId,
                    UserName = dto.UserName,
                    Rating = dto.Rating,
                    Comment = dto.Comment,
                    CreatedAt = DateTime.UtcNow
                };
                _context.PromptRatings.Add(rating);
            }

            await _context.SaveChangesAsync();
            await UpdateAverageRatingAsync(dto.PromptId);

            return true;
        }

        /// <inheritdoc/>
        public async Task<bool> ArchivePromptAsync(int id)
        {
            var prompt = await _context.Prompts.FindAsync(id);
            if (prompt == null) return false;

            prompt.IsArchived = true;
            prompt.UpdatedAt = DateTime.UtcNow;
            await _context.SaveChangesAsync();

            return true;
        }

        /// <inheritdoc/>
        public async Task<double> UpdateAverageRatingAsync(int promptId)
        {
            var ratings = await _context.PromptRatings
                .Where(r => r.PromptId == promptId)
                .ToListAsync();

            var average = ratings.Any() ? ratings.Average(r => r.Rating) : 0;
            var roundedAverage = Math.Round(average, 2);

            var prompt = await _context.Prompts.FindAsync(promptId);
            if (prompt != null)
            {
                prompt.AverageRating = roundedAverage;
                await _context.SaveChangesAsync();
            }

            return roundedAverage;
        }

        /// <inheritdoc/>
        public async Task<IEnumerable<PromptVersion>> GetVersionsByPromptIdAsync(int promptId)
        {
            return await _context.PromptVersions
                .Where(v => v.PromptId == promptId)
                .OrderByDescending(v => v.VersionNumber)
                .ToListAsync();
        }
    }
}