using Domain.Enum;


namespace Domain.Strategies
{
    public class LengthPriorityRule : ITicketPriorityRule
    {
        public string Name => "LengthPriorityRule";

        public TicketPriority Evaluate(string title, string description)
        {
            if (description.Length > 200)
            {
                return TicketPriority.High;
            }
            return TicketPriority.Low;
        }
    }
}
