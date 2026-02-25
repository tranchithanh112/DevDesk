using Domain.Enum;
using Domain.Strategies;

namespace Domain.Services
{
    public class PriorityService
    {
        private readonly IReadOnlyList<ITicketPriorityRule> _rules;
        public PriorityService(IEnumerable<ITicketPriorityRule> rules)
        {
            _rules = rules?.ToList() ?? throw new ArgumentNullException(nameof(rules));
            if (_rules.Count == 0)
                throw new ArgumentException("At least one priority rule must be provided.", nameof(rules));
        }
        public TicketPriority Evaluate(string title, string description)
        {
            title = title?.Trim() ?? "";
            description = description?.Trim() ?? "";
            var bestPriority = TicketPriority.Low;
            foreach (var rule in _rules)
            {
                var priority = rule.Evaluate(title, description);
                if (priority > bestPriority)
                    bestPriority = priority;
            }
            return bestPriority;
        }
    }
}
