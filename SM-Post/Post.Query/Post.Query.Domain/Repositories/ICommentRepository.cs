using Post.Query.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Post.Query.Domain.Repositories
{
    public interface ICommentRepository
    {
        // Tạo một bình luận mới.
        Task CreateAsync(CommentEntity comment);
        // Cập nhật một bình luận đã có.
        Task UpdateAsync(CommentEntity comment);
        // Xóa một bình luận bằng ID.
        Task DeleteAsync(Guid commentId);
        // Lấy một bình luận bằng ID.
        Task<CommentEntity> GetByIdAsync(Guid commentId);
    }
}
