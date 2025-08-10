using CQRS.Core.Commands;
using CQRS.Core.Infrastructure;


namespace Post.Cmd.Infrastructure.Dispatchers
{
    public class CommandDispatcher : ICommandDispatcher
    {
        // Dùng một Dictionary để lưu trữ các handler đã được đăng ký
        private readonly Dictionary<Type, Func<BaseCommand, Task>> _handlers = new();
        public void RegisterHandler<T>(Func<T, Task> handler) where T : BaseCommand
        {
            if (_handlers.ContainsKey(typeof(T)))
            {
                throw new IndexOutOfRangeException("Handler already registered for this command type.");
            }
            // Lưu handler vào Dictionary
            _handlers.Add(typeof(T), cmd => handler((T)cmd));
        }

        public async Task SendAsync(BaseCommand command)
        {
            if (_handlers.TryGetValue(command.GetType(), out Func<BaseCommand, Task> handler))
            {
                // Tìm và thực thi handler tương ứng
                await handler(command);
            }
            else
            {
                throw new ArgumentNullException("No handler registered for this command type.");
            }
        }
    }
}
