using Domain.Enum;

namespace Domain.Strategies
{
    public interface ITicketPriorityRule
    {
        string Name { get; }
        TicketPriority Evaluate(string title, string description);
    }
}
