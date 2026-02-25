using Domain.Enum;

namespace Domain.Strategies
{
    public class KeywordPriorityRule : ITicketPriorityRule
    {
        public string Name => "KeywordPriorityRule";

        public TicketPriority Evaluate(string title, string description)
        {
            // Simple keyword-based priority evaluation
            var text = $"{title} {description}".ToLowerInvariant();
            if (text.Contains("urgent") || text.Contains("immediately") || text.Contains("asap"))
            {
                return TicketPriority.High;
            }
            return TicketPriority.Medium;
        }
    }
}
