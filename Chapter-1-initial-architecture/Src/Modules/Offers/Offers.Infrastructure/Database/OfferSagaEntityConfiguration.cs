namespace EvolutionaryArchitecture.Fitnet.Modules.Offers.Infrastructure.Database;

using Domain;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

internal sealed class OfferSagaEntityConfiguration : IEntityTypeConfiguration<OfferSaga>
{
    public void Configure(EntityTypeBuilder<OfferSaga> builder)
    {
        builder.ToTable("OfferSagas");
        builder.HasKey(s => s.SagaId);
        builder.Property(s => s.CorrelationId).IsRequired();
        builder.Property(s => s.Status).IsRequired()
            .HasConversion<string>();
        builder.Property(s => s.CreatedAt).IsRequired();
        builder.Property(s => s.UpdatedAt).IsRequired();

        builder.HasIndex(s => s.CorrelationId)
            .IsUnique()
            .HasDatabaseName("IX_OfferSagas_CorrelationId");
    }
}
