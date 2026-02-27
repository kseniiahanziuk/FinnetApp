namespace EvolutionaryArchitecture.Fitnet.Modules.Offers.Infrastructure.Database;

using Domain;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

internal sealed class OfferEntityConfiguration : IEntityTypeConfiguration<Offer>
{
    public void Configure(EntityTypeBuilder<Offer> builder)
    {
        builder.ToTable("Offers");
        builder.HasKey(offer => offer.Id);
        builder.Property(offer => offer.PreparedAt).IsRequired();
        builder.Property(offer => offer.OfferedFromTo).IsRequired();
        builder.Property(offer => offer.OfferedFromDate).IsRequired();
        builder.Property(offer => offer.Discount).IsRequired();
        builder.Property(offer => offer.CustomerId).IsRequired();
    }
}
