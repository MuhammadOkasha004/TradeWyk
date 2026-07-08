using System.ComponentModel.DataAnnotations;

namespace Tradewyk.Domain.Entities
{
    public class ChatMessage
    {
        public int Id { get; set; }

        public int SenderId { get; set; }

        public User Sender { get; set; } = null!;

        public int ReceiverId { get; set; }

        public User Receiver { get; set; } = null!;

        [Required]
        [StringLength(5000)]
        public string MessageText { get; set; } = string.Empty;

        public bool IsRead { get; set; }

        public DateTime SentAt { get; set; } = DateTime.UtcNow;
    }
}
