using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using SafeVault.Api.Data;
using SafeVault.Api.Models;

namespace SafeVault.Api.Services
{
    public interface INotesService
    {
        Task<SecretNote> CreateNoteAsync(int userId, string title, string content);
        Task<List<SecretNote>> GetNotesByUserIdAsync(int userId);
        Task<List<SecretNote>> GetAllNotesAsync();
        Task<bool> DeleteNoteAsync(int id);
    }

    public class NotesService : INotesService
    {
        private readonly SafeVaultDbContext _dbContext;
        private readonly IValidationService _validationService;

        public NotesService(SafeVaultDbContext dbContext, IValidationService validationService)
        {
            _dbContext = dbContext;
            _validationService = validationService;
        }

        public async Task<SecretNote> CreateNoteAsync(int userId, string title, string content)
        {
            // Sanitize input before persisting to prevent XSS
            string sanitizedTitle = _validationService.SanitizeInput(title);
            string sanitizedContent = _validationService.SanitizeInput(content);

            var note = new SecretNote
            {
                UserId = userId,
                Title = sanitizedTitle,
                Content = sanitizedContent,
                CreatedAt = DateTime.UtcNow
            };

            _dbContext.SecretNotes.Add(note);
            await _dbContext.SaveChangesAsync();

            return note;
        }

        public async Task<List<SecretNote>> GetNotesByUserIdAsync(int userId)
        {
            // Fully parameterized query via EF Core LINQ
            return await _dbContext.SecretNotes
                .Where(n => n.UserId == userId)
                .ToListAsync();
        }

        public async Task<List<SecretNote>> GetAllNotesAsync()
        {
            return await _dbContext.SecretNotes.ToListAsync();
        }

        public async Task<bool> DeleteNoteAsync(int id)
        {
            var note = await _dbContext.SecretNotes.FindAsync(id);
            if (note == null)
                return false;

            _dbContext.SecretNotes.Remove(note);
            await _dbContext.SaveChangesAsync();
            return true;
        }
    }
}
