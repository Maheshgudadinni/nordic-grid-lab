# Nordic Utility Portal - Interview Lab Standards (Angular 22 + .NET 10 Web API)
## Domain Context
- Application: Nordic Utility Customer & Metering Portal supporting Electricity (kWh), Gas (m3), and Water (m3) metering points across Nordic grid areas (e.g., NO1, SE3, DK1, FI).

## Backend (ackend/)
- Stack: .NET 10 Web API + SQL Server (Microsoft.EntityFrameworkCore.SqlServer) + xUnit tests.
- Connection: Server=localhost;Database=NordicGridDb;Trusted_Connection=True;TrustServerCertificate=True;
- Always use DTO records, proper HTTP status codes, and ProblemDetails for validation/error responses.
- Verify backend changes with dotnet build and dotnet test inside ackend/.

## Frontend (rontend/)
- Stack: Angular 22 (Standalone Components, Zoneless + OnPush change detection, Signals signal()/computed()/input()/output(), httpResource(), Signal Forms @angular/forms/signals, @if/@for/@switch control flow, functional inject() and HttpInterceptorFn).
- Never use legacy NgModules, *ngIf, *ngFor, or constructor-based DI.
- API Integration: Call relative /api/... endpoints proxied via proxy.conf.json to the .NET 10 backend.
- Verify frontend changes with 
pm run build inside rontend/.
