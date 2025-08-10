using CQRS.Core.Queries;


namespace CQRS.Core.Infrastructure
{
    public interface IQueryDispatcher<TEntity>
    {
        // Đăng ký một handler cho một loại query cụ thể.
        void RegisterHandler<TQuery>(Func<TQuery, Task<List<TEntity>>> handler) where TQuery : BaseQuery;
        // Gửi một query để được xử lý và trả về kết quả.
        Task<List<TEntity>> SendAsync(BaseQuery query);
    }
}
