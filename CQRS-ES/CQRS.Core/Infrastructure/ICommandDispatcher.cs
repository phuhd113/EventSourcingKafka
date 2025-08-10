
using CQRS.Core.Commands;

namespace CQRS.Core.Infrastructure
{
    public interface ICommandDispatcher
    {
        // Một phương thức để đăng ký một Handler cho một loại Command cụ thể
        void RegisterHandler<T>(Func<T, Task> hander) where T : BaseCommand;
        // Một phương thức để gửi một Command đi để được xử lý
        Task SendAsync(BaseCommand command);

    }
}
