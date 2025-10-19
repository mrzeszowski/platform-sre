using Platform.Infrastructure.Abstractions;
using Platform.SRE.ErrorBudgets.Commands;

namespace Platform.SRE.Api.ErrorBudgets;

public static class ErrorBudgetWindowEndpoints
{
    public static IEndpointRouteBuilder MapErrorBudgetWindowEndpoints(this IEndpointRouteBuilder endpoints)
    {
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