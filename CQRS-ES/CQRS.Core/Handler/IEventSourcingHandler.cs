using CQRS.Core.Domain;


namespace CQRS.Core.Handler
{
    public interface IEventSourcingHandler<T>
    {
        public Task SaveAsync(AggregateRoot aggregate);

        public Task<T> GetByIdAsync(Guid aggregateId);

        Task RepublishEventsAsync();
    }
}
