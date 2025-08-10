using Post.Query.Domain.Entities;

namespace Post.Query.Api.Queries
{
    public interface IQueryHandler
    {
        // Xử lý query tìm tất cả bài đăng.
        Task<List<PostEntity>> HandleAsync(FindAllPostsQuery query);
        // Xử lý query tìm bài đăng bằng ID.
        Task<List<PostEntity>> HandleAsync(FindPostByIdQuery query);
        // Xử lý query tìm bài đăng theo tác giả.
        Task<List<PostEntity>> HandleAsync(FindPostsByAuthorQuery query);
        // Xử lý query tìm bài đăng có bình luận.
        Task<List<PostEntity>> HandleAsync(FindPostsWithCommentsQuery query);
        // Xử lý query tìm bài đăng có số lượt thích nhất định.
        Task<List<PostEntity>> HandleAsync(FindPostsWithLikesQuery query);
    }
}
