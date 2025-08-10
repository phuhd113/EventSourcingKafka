using CQRS.Core.Domain;
using CQRS.Core.Events;
using CQRS.Core.Exceptions;
using CQRS.Core.Infrastructure;
using CQRS.Core.Producer;
using Post.Cmd.Domain.Aggregate;
using System.Data;

namespace Post.Cmd.Infrastructure.Stores
{
    public class EventStore : IEventStore
    {
        private readonly IEventStoreRepository _eventStoreRepository;
        private readonly IEventProducer _eventProducer;

        public EventStore(IEventStoreRepository eventStoreRepository, IEventProducer eventProducer)
        {
            _eventStoreRepository = eventStoreRepository;
            _eventProducer = eventProducer;
        }

        public async Task<List<Guid>> GetAggregateIdsAsync()
        {
            var eventStream = await _eventStoreRepository.FindAllAsync();
            if (eventStream == null || !eventStream.Any())
            {
                throw new ArgumentException(nameof(eventStream), "Could not retrieve event stream from the event store!");
            }
            return eventStream.Select(x => x.AggregateIdentifier).Distinct().ToList();
        }

        public async Task<List<BaseEvent>> GetEventsAsync(Guid aggregateId)
        {
            var eventStream = await _eventStoreRepository.FindByAggregateId(aggregateId);
            if (eventStream == null || !eventStream.Any())
            {
                throw new AggregateNotFoundException("Incorrect post ID provided !");
            }
            return eventStream.OrderBy(x => x.Version).Select(x => x.EventData).ToList();

        }

        public async Task SaveEventsAsync(Guid aggregateId, IEnumerable<BaseEvent> events, int expectedVersion)
        {
            var eventStream = await _eventStoreRepository.FindByAggregateId(aggregateId);
            // Đây là bước kiểm tra xung đột (Concurrency Check).
            // Nếu version mong đợi không khớp với version cuối cùng trong DB, ai đó đã thay đổi aggregate này.
            if (expectedVersion != -1 && eventStream[^1].Version != expectedVersion)
            {
                throw new ConcurrencyException();
            }

            var version = expectedVersion;

            // Lặp qua từng sự kiện mới (chưa được lưu) mà aggregate vừa phát ra.           
            foreach (var @event in events)
            {
                version++;
                @event.Version = version;
                var eventType = @event.GetType().Name;
                var eventModel = new EventModel
                {
                    TimeStamp = DateTime.Now,
                    AggregateIdentifier = aggregateId,
                    AggregateType = nameof(PostAggregate), // Hoặc tên Aggregate của bạn
                    Version = version,
                    EventType = eventType,
                    EventData = @event
                };

                // Gọi repository để lưu từng sự kiện vào MongoDB.
                await _eventStoreRepository.SaveAsync(eventModel);

                // LẤY TÊN TOPIC TỪ CẤU HÌNH (ví dụ: appsettings.json)
                var topic = Environment.GetEnvironmentVariable("KAFKA_TOPIC");

                // SAU KHI LƯU DB THÀNH CÔNG, ĐẨY SỰ KIỆN LÊN KAFKA.
                await _eventProducer.ProduceAsync(topic, @event);
            }
        }
    }
}
