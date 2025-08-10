using MongoDB.Bson.Serialization.Attributes;
using MongoDB.Bson;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CQRS.Core.Events
{
    public class EventModel
    {
        [BsonId]
        [BsonRepresentation(BsonType.ObjectId)]
        public string Id { get; set; }
        public DateTime TimeStamp { get; set; }
        //Id của Aggregate (ví dụ: PostId). Đây là khóa chính để nhóm các sự kiện lại với nhau.
        public Guid AggregateIdentifier { get; set; }
        public string AggregateType { get; set; }
        public int Version { get; set; }
        //Tên của sự kiện (ví dụ: "PostCreatedEvent").
        public string EventType { get; set; }
        //Đối tượng sự kiện thực tế (ví dụ: một instance của PostCreatedEvent).
        public BaseEvent EventData { get; set; }
    }
}
