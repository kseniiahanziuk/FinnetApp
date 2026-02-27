namespace EvolutionaryArchitecture.Fitnet.Modules.Offers.Domain;

public sealed class OfferSaga
{
    public Guid SagaId { get; private init; }
    public Guid CorrelationId { get; private init; }
    public SagaStatus Status { get; private set; }
    public DateTime CreatedAt { get; private init; }
    public DateTime UpdatedAt { get; private set; }

    private OfferSaga() { }

    public static OfferSaga Start(Guid correlationId) =>
        new()
        {
            SagaId = Guid.NewGuid(),
            CorrelationId = correlationId,
            Status = SagaStatus.Started,
            CreatedAt = DateTime.UtcNow,
            UpdatedAt = DateTime.UtcNow
        };

    public void Complete()
    {
        if (Status is SagaStatus.Completed or SagaStatus.Failed)
        {
            return;
        }

        Status = SagaStatus.Completed;
        UpdatedAt = DateTime.UtcNow;
    }

    public void Fail()
    {
        if (Status is SagaStatus.Completed or SagaStatus.Failed)
        {
            return;
        }

        Status = SagaStatus.Failed;
        UpdatedAt = DateTime.UtcNow;
    }

    public bool IsFinished => Status is SagaStatus.Completed or SagaStatus.Failed;
}
