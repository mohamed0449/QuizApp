namespace QuizApp.Models.Entity
{
    public class Option
    {
        public Guid Id { get; init; }
        public required string Text { get; init; }
        // Relationship
        public Guid QuestionId { get; init; }
    }
}
