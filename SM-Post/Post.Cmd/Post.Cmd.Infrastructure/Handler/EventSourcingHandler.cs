using CQRS.Core.Domain;
using CQRS.Core.Handler;
using CQRS.Core.Infrastructure;
using CQRS.Core.Producer;
using Post.Cmd.Domain.Aggregate;


namespace Post.Cmd.Infrastructure.Handler
{
    public class EventSourcingHandler : IEventSourcingHandler<PostAggregate>
    {
        private readonly IEventStore _eventStore;
        private readonly IEventProducer _eventProducer;

        public EventSourcingHandler(IEventStore eventStore, IEventProducer eventProducer)
        {
            _eventStore = eventStore;
            _eventProducer = eventProducer;
        }

        public async Task<PostAggregate> GetByIdAsync(Guid aggregateId)
        {
            // 1. Tạo một instance aggregate mới, trống.
            var aggregate = new PostAggregate();

            // 2. Lấy toàn bộ lịch sử sự kiện của aggregate từ Event Store.
            var events = await _eventStore.GetEventsAsync(aggregateId);

            // Nếu không có sự kiện nào, trả về aggregate rỗng (trường hợp tạo mới).
            if (events == null || !events.Any())
            {
                return aggregate;
            }

            // 3. "Phát lại" (replay) các sự kiện lên instance aggregate rỗng để tái tạo lại trạng thái cuối cùng của nó.
            aggregate.ReplayEvents(events);

            // 4. Cập nhật phiên bản của aggregate bằng phiên bản của sự kiện cuối cùng.
            aggregate.Version = events.Select(x => x.Version).Max();

            return aggregate;
        }

        public async Task RepublishEventsAsync()
        {
            var aggregateIds = await _eventStore.GetAggregateIdsAsync();

            if(aggregateIds == null || !aggregateIds.Any()) { return; }
            foreach (var aggregateId in aggregateIds)
            {
                var aggregate = await GetByIdAsync(aggregateId);
                if (aggregate == null || !aggregate.Active) continue;
                var events = await _eventStore.GetEventsAsync(aggregateId);
                foreach(var @event  in events)
                {
                    var topic = Environment.GetEnvironmentVariable("KAFKA_TOPIC");
                    _eventProducer.ProduceAsync(topic, @event);
                }
            }
        }

        public async Task SaveAsync(AggregateRoot aggregate)
        {
            // 1. Gọi Event Store để lưu các sự kiện mới (chưa được commit) trong aggregate.
            await _eventStore.SaveEventsAsync(aggregate.Id, aggregate.GetUncommittedChanges(), aggregate.Version);

            // 2. Sau khi đã lưu thành công, xóa danh sách các sự kiện mới để aggregate trở lại trạng thái "sạch".
            aggregate.MarkChangesAsCommitted();
        }
    }
}
