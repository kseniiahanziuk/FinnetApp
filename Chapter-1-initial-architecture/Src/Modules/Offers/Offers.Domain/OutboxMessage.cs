namespace EvolutionaryArchitecture.Fitnet.Modules.Offers.Domain;

public sealed class OutboxMessage
{
    public Guid Id { get; private init; }
    public string Type { get; private init; } = string.Empty;
    public string Payload { get; private init; } = string.Empty;
    public string CorrelationId { get; private init; } = string.Empty;
    public DateTime CreatedAt { get; private init; }
    public DateTime? ProcessedAt { get; private set; }

    private OutboxMessage() { }

    public static OutboxMessage Create(string type, string payload, string correlationId) =>
        new()
        {
            Id = Guid.NewGuid(),
            Type = type,
            Payload = payload,
            CorrelationId = correlationId,
            CreatedAt = DateTime.UtcNow
        };

    public void MarkAsProcessed() => ProcessedAt = DateTime.UtcNow;

    public bool IsProcessed => ProcessedAt.HasValue;
}
