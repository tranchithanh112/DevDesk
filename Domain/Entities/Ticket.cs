using Domain.Enum;

namespace Domain.Entities
{
    public class Ticket
    {
        public Guid Id { get; }
        public string Title { get; private set; }
        public string Description { get; private set; }
        public TicketStatus Status { get; private set; }
        public TicketPriority Priority { get; private set; }
        public Ticket(Guid id, string title, string description, TicketStatus status, TicketPriority priority)
        {
            Id = id;
            Title = title.Trim();
            Description = description?.Trim() ?? "";
            Status = status;
            Priority = priority;
        }
        public void UpdateDetail(string title, string description)
        {
            if (string.IsNullOrWhiteSpace(title))
                throw new ArgumentException("Title cannot be empty.");
            Title = title.Trim();
            Description = description?.Trim() ?? "";
        }
        public void Close()
        {
            if (Status == TicketStatus.Closed)
                throw new InvalidOperationException("Ticket is already closed.");
            Status = TicketStatus.Closed;
        }
        public void SetPriority(TicketPriority priority)
        {
            Priority = priority;
        }
    }
}
