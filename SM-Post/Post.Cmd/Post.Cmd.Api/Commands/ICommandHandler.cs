namespace Post.Cmd.Api.Commands
{
    public interface ICommandHandler
    {
        Task HandleAsyc(NewPostCommand command);
        Task HandleAsyc(EditMessageCommand command);
        Task HandleAsyc(LikePostCommand command);
        Task HandleAsyc(AddCommentCommand command);
        Task HandleAsyc(EditCommentCommand command);
        Task HandleAsyc(RemoveCommentCommand command);
        Task HandleAsyc(DeletePostCommand command);
        Task HandleAsyc(RestoreReadDbCommand command);
    }
}
