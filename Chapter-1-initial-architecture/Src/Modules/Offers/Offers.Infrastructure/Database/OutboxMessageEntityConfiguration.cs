namespace EvolutionaryArchitecture.Fitnet.Modules.Offers.Infrastructure.Database;

using Domain;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

internal sealed class OutboxMessageEntityConfiguration : IEntityTypeConfiguration<OutboxMessage>
{
    public void Configure(EntityTypeBuilder<OutboxMessage> builder)
    {
        builder.ToTable("OutboxMessages");
        builder.HasKey(m => m.Id);
        builder.Property(m => m.Type).IsRequired().HasMaxLength(256);
        builder.Property(m => m.Payload).IsRequired();
        builder.Property(m => m.CorrelationId).IsRequired().HasMaxLength(128);
        builder.Property(m => m.CreatedAt).IsRequired();
        builder.Property(m => m.ProcessedAt).IsRequired(false);

        builder.HasIndex(m => new { m.Type, m.CorrelationId })
            .IsUnique()
            .HasDatabaseName("IX_OutboxMessages_Type_CorrelationId");
    }
}
