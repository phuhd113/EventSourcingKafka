using Confluent.Kafka;
using CQRS.Core.Events;
using CQRS.Core.Producer;
using Microsoft.Extensions.Options;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;

namespace Post.Cmd.Infrastructure.Producers
{
    public class EventProducer : IEventProducer
    {
        private readonly ProducerConfig _config;

        public EventProducer(IOptions<ProducerConfig> config)
        {
            _config = config.Value;
            var testConfig = new ProducerConfig
            {
                BootstrapServers = "localhost:9092"
            };
        }

        public async Task ProduceAsync<T>(string topic, T @event) where T : BaseEvent
        {
            // Tạo một producer mới sử dụng cấu hình đã cung cấp.
            using var producer = new ProducerBuilder<string, string>(_config)
                .SetKeySerializer(Serializers.Utf8)
                .SetValueSerializer(Serializers.Utf8)
                .Build();

            // Serialize đối tượng sự kiện C# thành một chuỗi JSON.
            var eventMessage = JsonSerializer.Serialize(@event, @event.GetType());

            // Tạo một thông điệp Kafka với key là kiểu của sự kiện và value là chuỗi JSON.
            // Creates a Kafka message with the event type as the key and the JSON string as the value.
            var message = new Message<string, string> { Key = Guid.NewGuid().ToString(), Value = eventMessage };

            // Gửi thông điệp đến topic được chỉ định một cách bất đồng bộ.
            // Asynchronously sends the message to the specified topic.
            var deliveryResult = await producer.ProduceAsync(topic, message);

            // Kiểm tra nếu thông điệp không được gửi thành công.
            // Checks if the message was not delivered successfully.
            if (deliveryResult.Status == PersistenceStatus.NotPersisted)
            {
                throw new Exception($"Could not produce {@event.GetType().Name} message to topic {topic} due to the following reason: {deliveryResult.Message}.");
            }
        }
    }
}
