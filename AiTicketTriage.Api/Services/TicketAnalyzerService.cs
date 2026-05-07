using AiTicketTriage.Api.Entities;

namespace AiTicketTriage.Api.Services;

// Lưu danh sách ticket trong RAM + logic phân loại đơn giản
public class TicketService
{
    private readonly List<Ticket> _tickets = new();
    private int _nextId = 1;

    public List<Ticket> GetAll() => _tickets.ToList();

    public Ticket? GetById(int id) =>
        _tickets.FirstOrDefault(t => t.Id == id);

    public Ticket Create(string title, string description)
    {
        var ticket = new Ticket
        {
            Id = _nextId++,
            Title = title,
            Description = description
        };
        _tickets.Add(ticket);
        return ticket;
    }

    // Phân loại tự động bằng từ khóa (rule-based, không cần AI)
    public Ticket? Analyze(int id)
    {
        var ticket = GetById(id);
        if (ticket is null) return null;

        var text = (ticket.Title + " " + ticket.Description).ToLower();

        // Xác định Category
        if (text.Contains("payment") || text.Contains("bill") || text.Contains("charge") || text.Contains("refund"))
            ticket.Category = "Billing";
        else if (text.Contains("login") || text.Contains("password") || text.Contains("account") || text.Contains("email"))
            ticket.Category = "Account";
        else if (text.Contains("error") || text.Contains("crash") || text.Contains("bug") || text.Contains("slow"))
            ticket.Category = "Technical";
        else
            ticket.Category = "Other";

        // Xác định Priority
        if (text.Contains("urgent") || text.Contains("critical") || text.Contains("cannot") || text.Contains("failed"))
            ticket.Priority = "High";
        else if (text.Contains("slow") || text.Contains("issue") || text.Contains("problem"))
            ticket.Priority = "Medium";
        else
            ticket.Priority = "Low";

        ticket.Status = "Analyzed";
        return ticket;
    }

    // Người review ghi đè kết quả AI
    public Ticket? Override(int id, string category, string priority)
    {
        var ticket = GetById(id);
        if (ticket is null) return null;

        ticket.Category = category;
        ticket.Priority = priority;
        ticket.Status = "Reviewed";
        return ticket;
    }

    public object GetSummary()
    {
        return new
        {
            total    = _tickets.Count,
            analyzed = _tickets.Count(t => t.Status != "New"),
            reviewed = _tickets.Count(t => t.Status == "Reviewed")
        };
    }
}
