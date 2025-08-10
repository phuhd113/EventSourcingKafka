using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;
using System.Xml.Serialization;

namespace Post.Query.Domain.Entities
{
    // Ánh xạ lớp này với bảng tên là "Post".
    [Table("Post", Schema = "dbo")]
    public class PostEntity
    {
        // Đánh dấu đây là khóa chính.
        [Key]
        public Guid PostId { get; set; }
        public string Author { get; set; }
        public string Message { get; set; }
        public int Likes { get; set; }
        public DateTime DatePosted { get; set; }

        // Một bài đăng có thể có nhiều bình luận (mối quan hệ một-nhiều).
        public virtual ICollection<CommentEntity> Comments { get; set; }
    }
}
