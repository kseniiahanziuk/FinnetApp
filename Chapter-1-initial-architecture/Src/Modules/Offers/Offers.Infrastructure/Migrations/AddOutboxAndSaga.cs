namespace EvolutionaryArchitecture.Fitnet.Modules.Offers.Infrastructure.Database.Migrations;

using Microsoft.EntityFrameworkCore.Migrations;

public partial class AddOutboxAndSaga : Migration
{
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.EnsureSchema(name: "Offers");

        migrationBuilder.CreateTable(
            name: "OutboxMessages",
            schema: "Offers",
            columns: table => new
            {
                Id = table.Column<Guid>(nullable: false),
                Type = table.Column<string>(maxLength: 256, nullable: false),
                Payload = table.Column<string>(nullable: false),
                CorrelationId = table.Column<string>(maxLength: 128, nullable: false),
                CreatedAt = table.Column<DateTime>(nullable: false),
                ProcessedAt = table.Column<DateTime>(nullable: true)
            },
            constraints: table => table.PrimaryKey("PK_OutboxMessages", x => x.Id));

        migrationBuilder.CreateIndex(
            name: "IX_OutboxMessages_Type_CorrelationId",
            schema: "Offers",
            table: "OutboxMessages",
            columns: ["Type", "CorrelationId"],
            unique: true);

        migrationBuilder.CreateTable(
            name: "OfferSagas",
            schema: "Offers",
            columns: table => new
            {
                SagaId = table.Column<Guid>(nullable: false),
                CorrelationId = table.Column<Guid>(nullable: false),
                Status = table.Column<string>(nullable: false),
                CreatedAt = table.Column<DateTime>(nullable: false),
                UpdatedAt = table.Column<DateTime>(nullable: false)
            },
            constraints: table => table.PrimaryKey("PK_OfferSagas", x => x.SagaId));

        migrationBuilder.CreateIndex(
            name: "IX_OfferSagas_CorrelationId",
            schema: "Offers",
            table: "OfferSagas",
            column: "CorrelationId",
            unique: true);
    }

    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropTable(name: "OutboxMessages", schema: "Offers");
        migrationBuilder.DropTable(name: "OfferSagas", schema: "Offers");
    }
}
