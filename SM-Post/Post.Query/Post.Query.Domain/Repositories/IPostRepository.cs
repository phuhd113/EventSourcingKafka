using Post.Query.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Post.Query.Domain.Repositories
{
    public interface IPostRepository
    {
        // Tạo một bài đăng mới.
        Task CreateAsync(PostEntity post);
        // Cập nhật một bài đăng đã có.
        Task UpdateAsync(PostEntity post);
        // Xóa một bài đăng dựa trên ID.
        Task DeleteAsync(Guid postId);
        // Lấy một bài đăng bằng ID.
        Task<PostEntity> GetByIdAsync(Guid postId);
        // Lấy tất cả các bài đăng.
        Task<List<PostEntity>> ListAllAsync();
        // Lấy các bài đăng theo tác giả.
        Task<List<PostEntity>> ListByAuthorAsync(string author);
        // Lấy các bài đăng có số lượt thích lớn hơn một con số cho trước.
        Task<List<PostEntity>> ListWithLikesAsync(int numberOfLikes);
        // Lấy các bài đăng có bình luận.
        Task<List<PostEntity>> ListWithCommentsAsync();
    }
}
