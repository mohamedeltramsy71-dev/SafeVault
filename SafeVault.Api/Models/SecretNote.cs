using System;
using System.ComponentModel.DataAnnotations;

namespace SafeVault.Api.Models
{
    public class SecretNote
    {
        public int Id { get; set; }
        public int UserId { get; set; }

        [MaxLength(200)]
        public string Title { get; set; } = string.Empty;

        [MaxLength(10000)]
        public string Content { get; set; } = string.Empty;

        public DateTime CreatedAt { get; set; }
    }
}
