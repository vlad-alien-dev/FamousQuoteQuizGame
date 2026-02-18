using Quiz.Api.Domain.Enums;

namespace Quiz.Api.Domain.Entities
{
    public class Attempt
    {
        public Guid Id { get; set; }

        public Guid UserId { get; set; }
        public User User { get; set; } = null!;

        public int QuoteId { get; set; }
        public Quote Quote { get; set; } = null!;

        public QuizMode Mode { get; set; }

        public string? ProposedAuthorName { get; set; }
        public string? OptionsCsv { get; set; }


        public string Answer { get; set; } = null!;

        public bool IsCorrect { get; set; }

        public DateTime PresentedAtUtc { get; set; }
        public DateTime AnsweredAtUtc { get; set; }
    }
}
