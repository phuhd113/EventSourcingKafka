using CQRS.Core.Domain;
using CQRS.Core.Events;
using Microsoft.Extensions.Options;
using MongoDB.Driver;
using Post.Cmd.Infrastructure.Config;

namespace Post.Cmd.Infrastructure.Repositories
{
    public class EventStoreRepostiory : IEventStoreRepository
    {
        private readonly IMongoCollection<EventModel> _eventStoreCollection;

        public EventStoreRepostiory(IOptions<MongoDbConfig> config)
        {
            var mongoClient = new MongoClient(config.Value.ConnectionString);
            var mongoDatabase = mongoClient.GetDatabase(config.Value.Database);
            _eventStoreCollection = mongoDatabase.GetCollection<EventModel>(config.Value.Collection);
        }

        public async Task<List<EventModel>> FindAllAsync()
        {
            return await _eventStoreCollection.Find(x=> true).ToListAsync().ConfigureAwait(false);
        }

        public async Task<List<EventModel>> FindByAggregateId(Guid aggregateId)
        {
            /* .ConfigureAwait(false)
             Đây là một kỹ thuật tối ưu hóa hiệu suất quan trọng.
             Nó nói với await rằng: "Sau khi xong việc, anh không cần phải quay lại đúng luồng ban đầu, cứ tìm luồng nào đang rảnh mà chạy tiếp là được."
             Trong các ứng dụng phía máy chủ như API, việc này giúp tránh được các vấn đề về deadlock và cho phép .NET linh hoạt hơn trong việc quản lý luồng, từ đó cải thiện hiệu suất.
             */
            return await _eventStoreCollection.Find(x => x.AggregateIdentifier == aggregateId).ToListAsync().ConfigureAwait(false);
        }

        public async Task SaveAsync(EventModel @event)
        {
            await _eventStoreCollection.InsertOneAsync(@event).ConfigureAwait(false);
        }
    }
}
