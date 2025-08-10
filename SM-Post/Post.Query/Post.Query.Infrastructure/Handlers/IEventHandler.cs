using Post.Common.Events;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Post.Query.Infrastructure.Handlers
{
    public interface IEventHandler
    {
        // Xử lý sự kiện PostCreatedEvent
        Task On(PostCreatedEvent @event);
        // Xử lý sự kiện MessageUpdatedEvent
        Task On(MessageUpdatedEvent @event);
        // Xử lý sự kiện PostLikedEvent
        Task On(PostLikedEvent @event);
        // Xử lý sự kiện CommentAddedEvent
        Task On(CommentAddedEvent @event);
        // Xử lý sự kiện CommentUpdatedEvent
        Task On(CommentUpdatedEvent @event);
        // Xử lý sự kiện CommentRemovedEvent
        Task On(CommentRemovedEvent @event);
        // Xử lý sự kiện PostRemovedEvent
        Task On(PostRemovedEvent @event);
    }
}
