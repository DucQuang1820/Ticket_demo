using AiTicketTriage.Api.Services;
using Microsoft.AspNetCore.Mvc;

namespace AiTicketTriage.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class TicketsController(TicketService ticketService) : ControllerBase
{
    // GET api/tickets
    [HttpGet]
    public IActionResult GetAll() => Ok(ticketService.GetAll());

    // POST api/tickets
    [HttpPost]
    public IActionResult Create([FromBody] CreateRequest req)
    {
        if (string.IsNullOrWhiteSpace(req.Title) || string.IsNullOrWhiteSpace(req.Description))
            return BadRequest("Title and description are required.");

        var ticket = ticketService.Create(req.Title.Trim(), req.Description.Trim());
        return Ok(ticket);
    }

    // POST api/tickets/5/analyze
    [HttpPost("{id}/analyze")]
    public IActionResult Analyze(int id)
    {
        var ticket = ticketService.Analyze(id);
        return ticket is null ? NotFound() : Ok(ticket);
    }

    // PUT api/tickets/5/override
    [HttpPut("{id}/override")]
    public IActionResult Override(int id, [FromBody] OverrideRequest req)
    {
        var ticket = ticketService.Override(id, req.Category, req.Priority);
        return ticket is null ? NotFound() : Ok(ticket);
    }

    // GET api/tickets/summary
    [HttpGet("summary")]
    public IActionResult Summary() => Ok(ticketService.GetSummary());
}

// Request models đơn giản (record = class chỉ có data, không có method)
public record CreateRequest(string Title, string Description);
public record OverrideRequest(string Category, string Priority);
