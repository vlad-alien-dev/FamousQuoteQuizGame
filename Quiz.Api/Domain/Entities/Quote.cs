namespace Quiz.Api.Domain.Entities
{
    public class Quote
    {
        public int Id { get; set; }
        public string Text { get; set; } = null!;
        public string AuthorName { get; set; } = null!;

        public DateTime CreatedAtUtc { get; set; }
        public DateTime UpdatedAtUtc { get; set; }

        public ICollection<Attempt> Attempts { get; set; } = new List<Attempt>();
    }
}
