using CQRS.Core.Events;
using Post.Common.Events;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace Post.Query.Infrastructure.Converters
{
    public class EventJsonConverter : JsonConverter<BaseEvent>
    {
        public override bool CanConvert(Type typeToConvert)
        {
            // Trả về true nếu kiểu dữ liệu cần chuyển đổi là BaseEvent
            // hoặc một lớp bất kỳ kế thừa từ BaseEvent.
            return typeToConvert.IsAssignableFrom(typeof(BaseEvent));
        }
        public override BaseEvent? Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
        {
            // 1. Kiểm tra xem chuỗi JSON có hợp lệ không và phân tích nó thành một tài liệu JSON để có thể truy cập các thuộc tính.
            if (!JsonDocument.TryParseValue(ref reader, out var doc))
            {
                throw new JsonException($"Failed to parse {nameof(JsonDocument)}");
            }

            // 2. Cố gắng tìm thuộc tính "Type" trong tài liệu JSON. Đây là thuộc tính định danh của chúng ta.
            if (!doc.RootElement.TryGetProperty("Type", out var type))
            {
                throw new JsonException("Could not detect the Type discriminator property!");
            }

            // 3. Lấy giá trị chuỗi của thuộc tính "Type" (ví dụ: "PostCreatedEvent").
            var typeDiscriminator = type.GetString();
            // Lấy lại toàn bộ chuỗi JSON gốc để deserialize lại.
            var json = doc.RootElement.GetRawText();

            // 4. Dùng một switch expression để quyết định deserialize thành kiểu nào dựa trên giá trị của typeDiscriminator.
            return typeDiscriminator switch
            {
                nameof(PostCreatedEvent) => JsonSerializer.Deserialize<PostCreatedEvent>(json, options),
                nameof(MessageUpdatedEvent) => JsonSerializer.Deserialize<MessageUpdatedEvent>(json, options),
                nameof(PostLikedEvent) => JsonSerializer.Deserialize<PostLikedEvent>(json, options),
                nameof(CommentAddedEvent) => JsonSerializer.Deserialize<CommentAddedEvent>(json, options),
                nameof(CommentUpdatedEvent) => JsonSerializer.Deserialize<CommentUpdatedEvent>(json, options),
                nameof(CommentRemovedEvent) => JsonSerializer.Deserialize<CommentRemovedEvent>(json, options),
                nameof(PostRemovedEvent) => JsonSerializer.Deserialize<PostRemovedEvent>(json, options),

                // Nếu không nhận dạng được loại sự kiện, ném ra một ngoại lệ.
                _ => throw new JsonException($"{typeDiscriminator} is not supported yet")
            };
        }

        public override void Write(Utf8JsonWriter writer, BaseEvent value, JsonSerializerOptions options)
        {
            throw new NotImplementedException();
        }
    }
}
