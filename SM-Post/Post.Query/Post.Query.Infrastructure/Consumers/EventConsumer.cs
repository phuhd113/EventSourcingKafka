using Confluent.Kafka;
using CQRS.Core.Consumers;
using CQRS.Core.Events;
using Microsoft.Extensions.Options;
using Post.Query.Infrastructure.Converters;
using Post.Query.Infrastructure.Handlers;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;

namespace Post.Query.Infrastructure.Consumers
{
    public class EventConsumer : IEventConsumer
    {
        private readonly ConsumerConfig _config;
        private readonly IEventHandler _eventHandler;

        public EventConsumer(IOptions<ConsumerConfig>  config, IEventHandler eventHandler)
        {
            _config = config.Value;
            _eventHandler = eventHandler;
        }

        public void Consume(string topic)
        {
            // Tạo một consumer mới với cấu hình đã cung cấp.
            using var consumer = new ConsumerBuilder<string, string>(_config)
                .SetKeyDeserializer(Deserializers.Utf8)
                .SetValueDeserializer(Deserializers.Utf8)
                .Build();

            // Đăng ký vào topic.
            consumer.Subscribe(topic);

            // Bắt đầu một vòng lặp vô hạn để liên tục lắng nghe thông điệp.
            while (true)
            {
                try
                {
                    var consumeResult = consumer.Consume();

                    // Nếu không có thông điệp mới, tiếp tục vòng lặp.
                    if (consumeResult?.Message == null) continue;

                    var options = new JsonSerializerOptions { Converters = { new EventJsonConverter() } };
                    // Deserialize chuỗi JSON trong Value thành đối tượng sự kiện C#.
                    var @event = JsonSerializer.Deserialize<BaseEvent>(consumeResult.Message.Value, options);
                    // Tìm phương thức xử lý sự kiện tương ứng trong EventHandler bằng reflection.
                    var handlerMethod = _eventHandler.GetType().GetMethod("On", new Type[] { @event.GetType() });
                                   
                    // Nếu không tìm thấy phương thức xử lý, ném ra ngoại lệ.
                    if (handlerMethod == null)
                    {
                        throw new ArgumentNullException(nameof(handlerMethod), "Could not find event handler method!");
                    }

                    // Gọi phương thức xử lý sự kiện và truyền vào đối tượng sự kiện.
                    handlerMethod.Invoke(_eventHandler, new object[] { @event });

                    // Đánh dấu thông điệp đã được xử lý thành công.
                    consumer.Commit(consumeResult);
                }
                catch (Exception e)
                {
                    // Ghi lại log lỗi (ví dụ)
                    Console.WriteLine($"[EventConsumer] Error: {e.Message}");
                }
            }
        }
    }
}
