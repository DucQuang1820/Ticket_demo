# Lab 1 - AI Ticket Triage

Mini lab to demonstrate enterprise features: ticket creation, AI classification, manual override, and quality metrics.

## Tech Stack
- Backend: ASP.NET Core Web API (.NET 10), EF Core, Swagger
- Frontend: Angular 21, TypeScript
- AI: OpenAI-compatible endpoint (optional). Rule-based fallback works without key.

## Folder Structure
- `AiTicketTriage.Api`: backend API
- `ai-ticket-triage-ui`: Angular frontend

## Step-by-step Run
1. Start backend API:
   - `cd Lab1-AI-Ticket-Triage/AiTicketTriage.Api`
   - `dotnet run`
2. Confirm backend URL:
   - Swagger should be at `http://localhost:5240/swagger`
3. Start frontend:
   - `cd Lab1-AI-Ticket-Triage/ai-ticket-triage-ui`
   - `npm run start`
4. Open UI:
   - `http://localhost:4200`

## Functional Flow
1. Create ticket (title + description)
2. Analyze to auto-fill predicted category/priority
3. Override final category/priority manually
4. View summary metrics (total, reviewed, overridden, estimated accuracy)

## AI Configuration (Optional)
Edit `AiTicketTriage.Api/appsettings.json`:
- `TicketAnalyzer:Endpoint`
- `TicketAnalyzer:ApiKey`
- `TicketAnalyzer:Model`

If these values are empty, backend automatically uses rule-based classification so the lab still runs.

## API Endpoints
- `POST /api/tickets`
- `GET /api/tickets`
- `GET /api/tickets/{id}`
- `POST /api/tickets/{id}/analyze`
- `PUT /api/tickets/{id}/override`
- `GET /api/tickets/metrics/summary`

