namespace EvolutionaryArchitecture.Fitnet.UnitTests.Offers.Prepare;

using EvolutionaryArchitecture.Fitnet.Modules.Offers.Application.Outbox;
using EvolutionaryArchitecture.Fitnet.Modules.Offers.Application.Prepare;
using EvolutionaryArchitecture.Fitnet.Modules.Offers.Application.Sagas;
using EvolutionaryArchitecture.Fitnet.Modules.Offers.Domain;
using NSubstitute;
using Shouldly;
using Xunit;

public sealed class PrepareOfferHandlerIdempotencyTests
{
    private readonly IOfferRepository _offerRepository = Substitute.For<IOfferRepository>();
    private readonly IOutboxRepository _outboxRepository = Substitute.For<IOutboxRepository>();
    private readonly ISagaRepository _sagaRepository = Substitute.For<ISagaRepository>();
    private readonly TimeProvider _timeProvider = TimeProvider.System;

    private PrepareOfferHandler CreateHandler() =>
        new(_offerRepository, _outboxRepository, _sagaRepository, _timeProvider);

    [Fact]
    internal async Task Given_no_existing_saga_Then_offer_outbox_and_saga_are_created()
    {
        // Arrange
        var customerId = Guid.NewGuid();
        _sagaRepository.FindByCorrelationIdAsync(customerId, TestContext.Current.CancellationToken)
            .Returns((OfferSaga?)null);

        var handler = CreateHandler();

        // Act
        await handler.HandleAsync(customerId, TestContext.Current.CancellationToken);

        // Assert
        _offerRepository.Received(1).Add(Arg.Any<Offer>());
        _outboxRepository.Received(1).Add(Arg.Any<OutboxMessage>());
        _sagaRepository.Received(1).Add(Arg.Any<OfferSaga>());
        await _offerRepository.Received(1).SaveChangesAsync(Arg.Any<CancellationToken>());
    }

    [Fact]
    internal async Task Given_saga_already_exists_Then_nothing_is_created()
    {
        // Arrange
        var customerId = Guid.NewGuid();
        var existingSaga = OfferSaga.Start(customerId);
        existingSaga.Complete();

        _sagaRepository.FindByCorrelationIdAsync(customerId, TestContext.Current.CancellationToken)
            .Returns(existingSaga);

        var handler = CreateHandler();

        // Act
        await handler.HandleAsync(customerId, TestContext.Current.CancellationToken);

        // Assert
        _offerRepository.DidNotReceive().Add(Arg.Any<Offer>());
        _outboxRepository.DidNotReceive().Add(Arg.Any<OutboxMessage>());
        _sagaRepository.DidNotReceive().Add(Arg.Any<OfferSaga>());
        await _offerRepository.DidNotReceive().SaveChangesAsync(Arg.Any<CancellationToken>());
    }

    [Fact]
    internal void Given_saga_already_completed_Then_calling_complete_again_does_not_change_state()
    {
        // Arrange
        var saga = OfferSaga.Start(Guid.NewGuid());
        saga.Complete();

        // Act
        saga.Complete();

        // Assert
        saga.Status.ShouldBe(SagaStatus.Completed);
    }
}
