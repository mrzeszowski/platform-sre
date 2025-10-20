using Microsoft.EntityFrameworkCore;
using Platform.Infrastructure.Abstractions;
using Platform.SRE.ErrorBudgets;
using Platform.SRE.ErrorBudgets.Commands;

namespace Platform.SRE.Api.ErrorBudgets;

public static class ErrorBudgetWindowEndpoints
{
    public static IEndpointRouteBuilder MapErrorBudgetWindowEndpoints(this IEndpointRouteBuilder endpoints)
    {
        endpoints.MapGet("/error-budget-window/{id}",
            async (Guid id,
                AppContext appContext,
                CancellationToken ct) =>
            {
                var result = await appContext.Set<ErrorBudgetWindow>()
                    .FirstOrDefaultAsync(x => x.Id == id, cancellationToken: ct);
                
                return result is not null ? Results.Ok(result) : Results.NotFound();
            });

        endpoints.MapPost("/error-budget-window/open",
            async (OpenErrorBudgetWindowRequest request,
                ICommandHandler<OpenErrorBudgetWindow> handler,
                CancellationToken ct) =>
            {
                var command = new OpenErrorBudgetWindow
                {
                    ServiceId = request.ServiceId,
                    SloTarget = request.SloTarget,
                    Length = request.Length,
                    ErrorBudget = request.ErrorBudget,
                    StartUtc = request.StartUtc
                };
                await handler.HandleAsync(command, ct);
                return Results.Ok();
            });

        endpoints.MapPost("/error-budget-window/close", 
            async (CloseErrorBudgetWindowRequest request,
            ICommandHandler<CloseErrorBudgetWindow> handler,
            CancellationToken ct) =>
        {
            var command = new CloseErrorBudgetWindow
            {
                Id = request.Id
            };
            await handler.HandleAsync(command, ct);
            return Results.Ok();
        });

        return endpoints;
    }
}