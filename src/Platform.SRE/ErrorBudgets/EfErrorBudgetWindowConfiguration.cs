using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Platform.SRE.ErrorBudgets;

public class EfErrorBudgetWindowConfiguration : IEntityTypeConfiguration<ErrorBudgetWindow>
{
    public void Configure(EntityTypeBuilder<ErrorBudgetWindow> builder)
    {
        builder.HasKey(e => e.Id);
        builder.Property(e => e.Id).ValueGeneratedNever();
        builder.Property(e => e.ServiceId).IsRequired();
        builder.Property(e => e.SloTarget).IsRequired();
        builder.Property(e => e.Budget).IsRequired();
        builder.Property(e => e.StartUtc).IsRequired();
        builder.Property(e => e.EndUtc).IsRequired();
        builder.Property(e => e.Consumed).IsRequired();
        builder.Property(e => e.BurnRate).IsRequired();
        builder.Property(e => e.State).IsRequired();
    }
}