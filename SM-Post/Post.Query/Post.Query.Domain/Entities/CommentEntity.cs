using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;

namespace Post.Query.Domain.Entities
{
    // Ánh xạ lớp này với bảng tên là "Comment" trong database.
    [Table("Comment", Schema = "dbo")]
    public class CommentEntity
    {
        // Đánh dấu đây là khóa chính của bảng.
        [Key]
        public Guid CommentId { get; set; }
        public string Comment { get; set; }
        public bool Edited { get; set; }
        public string Username { get; set; }
        public DateTime CommentDate { get; set; }

        // Khóa ngoại để liên kết với PostEntity.
        public Guid PostId { get; set; }

        // Tạo mối quan hệ điều hướng (navigation property) đến PostEntity.
        [JsonIgnore]
        [ForeignKey("PostId")]
        public virtual PostEntity Post { get; set; }
    }
}
