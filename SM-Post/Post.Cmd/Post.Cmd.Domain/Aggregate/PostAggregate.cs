

using CQRS.Core.Domain;
using Post.Common.Events;

namespace Post.Cmd.Domain.Aggregate
{
    public class PostAggregate : AggregateRoot
    {
        private bool _active;
        private string _author;
        public bool Active
        {
            get => _active; set => _active = value;
        }
        private readonly Dictionary<Guid, Tuple<string, string>> _comments = new();

        public PostAggregate()
        {
        }
        // Constructor để tạo một bài đăng mới
        public PostAggregate(Guid id, string author, string message)
        {
            // Phát ra sự kiện "PostCreatedEvent"
            RaiseEvent(new PostCreatedEvent
            {
                Id = id,
                Author = author,
                Message = message,
                DatePosted = DateTime.Now
            });
        }
        // Phương thức Apply để thay đổi trạng thái khi có sự kiện PostCreatedEvent
        public void Apply(PostCreatedEvent @event)
        {
            _id = @event.Id;
            _active = true;
            _author = @event.Author;
        }
        // Phương thức để chỉnh sửa nội dung bài đăng
        public void EditMessage(string message)
        {
            if (!_active)
            {
                throw new InvalidOperationException("You cannot edit the message of an inactive post.");
            }
            if (string.IsNullOrWhiteSpace(message))
            {
                throw new InvalidOperationException("The message cannot be empty.");
            }
            // Phát ra sự kiện "MessageUpdatedEvent"
            RaiseEvent(new MessageUpdatedEvent
            {
                Id = this.Id,
                Message = message
            });
        }
        // Phương thức Apply cho sự kiện MessageUpdatedEvent
        public void Apply(MessageUpdatedEvent @event)
        {
            _id = @event.Id;
        }
        public void LikePost()
        {
            if (!_active)
            {
                throw new InvalidOperationException("You cannot like an inactive post!");
            }
            // Phát ra sự kiện "MessageUpdatedEvent"
            RaiseEvent(new PostLikedEvent
            {
                Id = _id
            });
        }
        // Phương thức Apply cho sự kiện LikePostEvent
        public void Apply(PostLikedEvent @event)
        {
            _id = @event.Id;
        }
        public void AddComment(string comment, string username)
        {
            if (!_active)
            {
                throw new InvalidOperationException("You cannot add a comment to an inactive post!");
            }
            if (string.IsNullOrWhiteSpace(comment))
            {
                throw new InvalidOperationException("The comment cannot be null or emplty!");
            }
            RaiseEvent(new CommentAddedEvent
            {
                Id = _id,
                CommentId = Guid.NewGuid(),
                Comment = comment,
                Username = username,
                CommentDate = DateTime.Now
            });
        }
        public void Apply(CommentAddedEvent @event)
        {
            _id = @event.Id;
            _comments.Add(@event.CommentId, new Tuple<string, string>(@event.Comment, @event.Username));
        }

        public void EditComment(Guid commentId, string comment, string username)
        {
            if (!_active)
            {
                throw new InvalidOperationException("You cannot edit a comment of an inactive post!");
            }
            if (string.IsNullOrWhiteSpace(comment))
            {
                throw new InvalidOperationException("The comment cannot be null or emplty!");
            }
            if (!_comments[commentId].Item2.Equals(username, StringComparison.CurrentCultureIgnoreCase))
            {
                throw new InvalidOperationException("You are not allowed to edit a comment that was made by another user!");
            }
            RaiseEvent(new CommentUpdatedEvent
            {
                Id = _id,
                CommentId = commentId,
                Comment = comment,
                Username = username,
                EditDate = DateTime.Now
            });
        }
        public void Apply(CommentUpdatedEvent @event)
        {
            _id = @event.Id;
            _comments[@event.CommentId] = new Tuple<string, string>(@event.Comment, @event.Username);
        }
        public void RemoveComment(Guid commentId, string username)
        {
            if (!_active)
            {
                throw new InvalidOperationException("You cannot remove a comment of an inactive post!");
            }
            if (!_comments[commentId].Item2.Equals(username, StringComparison.CurrentCultureIgnoreCase))
            {
                throw new InvalidOperationException("You are not allowed to remove a comment that was made by another user!");
            }
            RaiseEvent(new CommentRemovedEvent
            {
                Id = _id,
                CommentId = commentId
            });
        }
        public void Apply(CommentRemovedEvent @event)
        {
            _id = @event.Id;
            _comments.Remove(@event.CommentId);
        }
        public void DeletePost(string username)
        {
            if (!_active)
            {
                throw new InvalidOperationException("The post has already been removed!");
            }
            if (!_author.Equals(username, StringComparison.CurrentCultureIgnoreCase))
            {
                throw new InvalidOperationException("You are not allowed to delete a post that was made by another user!");
            }
            RaiseEvent(new PostRemovedEvent
            {
                Id = _id
            });
        }
        public void Apply(PostRemovedEvent @event)
        {
            _id = @event.Id;
            _active = false;
        }
    }
}
