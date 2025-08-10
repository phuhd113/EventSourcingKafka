
using CQRS.Core.Handler;
using Post.Cmd.Domain.Aggregate;

namespace Post.Cmd.Api.Commands
{
    public class CommandHandler : ICommandHandler
    {
        private readonly IEventSourcingHandler<PostAggregate> _eventSourcingHandler;

        public CommandHandler(IEventSourcingHandler<PostAggregate> eventSourcingHandler)
        {
            _eventSourcingHandler = eventSourcingHandler;
        }

        public async Task HandleAsyc(NewPostCommand command)
        {
            // Tạo một aggregate mới bằng cách gọi constructor của nó
            var aggregate = new PostAggregate(command.Id, command.Author, command.Message);

            // Lưu các sự kiện mới vào Event Store
            await _eventSourcingHandler.SaveAsync(aggregate);
        }

        public async Task HandleAsyc(EditMessageCommand command)
        {
            // Tải aggregate từ Event Store
            var aggregate = await _eventSourcingHandler.GetByIdAsync(command.Id);

            // Gọi phương thức nghiệp vụ trên aggregate
            aggregate.EditMessage(command.Message);

            // Lưu các sự kiện mới vào Event Store
            await _eventSourcingHandler.SaveAsync(aggregate);
        }

        public async Task HandleAsyc(LikePostCommand command)
        {
            var aggregate = await _eventSourcingHandler.GetByIdAsync(command.Id);
            aggregate.LikePost();
            await _eventSourcingHandler.SaveAsync(aggregate);


        }

        public async Task HandleAsyc(AddCommentCommand command)
        {
            var aggregate = await _eventSourcingHandler.GetByIdAsync(command.Id);
            aggregate.AddComment(command.Comment, command.Username);
            await _eventSourcingHandler.SaveAsync(aggregate);

        }

        public async Task HandleAsyc(EditCommentCommand command)
        {
            var aggregate = await _eventSourcingHandler.GetByIdAsync(command.Id);
            aggregate.EditComment(command.CommentId, command.Comment,command.Username);
            await _eventSourcingHandler.SaveAsync(aggregate);
        }

        public async Task HandleAsyc(RemoveCommentCommand command)
        {
            var aggregate = await _eventSourcingHandler.GetByIdAsync(command.Id);
            aggregate.RemoveComment(command.CommentId, command.Username);
            await _eventSourcingHandler.SaveAsync(aggregate);
        }

        public async Task HandleAsyc(DeletePostCommand command)
        {
            var aggregate = await _eventSourcingHandler.GetByIdAsync(command.Id);
            aggregate.DeletePost(command.Username);
            await _eventSourcingHandler.SaveAsync(aggregate);

        }

        public async Task HandleAsyc(RestoreReadDbCommand command)
        {
           await _eventSourcingHandler.RepublishEventsAsync();
        }
    }
}
