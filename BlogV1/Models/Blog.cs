
using System.Data;

namespace BlogV1.Models
{
    public class Blog
    {
        public int Id { get; set; }
        public required string Name  { get; set; }
      

        public string? Description { get; set; } //Tanım
        public string? ImageUrl { get; set; }
        public DateTime PublishDate { get; set; } //yayınlanma tarihi
        public string? Tags { get; set; } //Etiketler
        public int LikeCount { get; set; }
        public int CommentCount { get; set; } //yorum sayısı
        public int ViewCount { get; set; }
        public int Status { get; set; } //Durum

        
    }
}
