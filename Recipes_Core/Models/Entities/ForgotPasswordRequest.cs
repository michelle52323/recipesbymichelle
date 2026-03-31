namespace Recipes_Core.Models.Entities
{
    public class ForgotPasswordRequest
    {
        public int Id { get; set; } // Primary Key

        public int UserId { get; set; } // Foreign key ignored in model logic

        public Guid Token { get; set; } // Unique identifier for reset

        public bool Updated { get; set; } // Indicates if request was acted upon

        public DateTime ExpiresAt { get; set; } // Expiration timestamp
    }
}
