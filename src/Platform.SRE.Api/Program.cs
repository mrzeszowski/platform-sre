using Platform.SRE;
using Platform.SRE.Api;
using Platform.SRE.Api.ErrorBudgets;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();
builder.Services.AddSre(builder.Configuration);

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();
app.MapErrorBudgetWindowEndpoints();

app.Run();

public partial class Program;