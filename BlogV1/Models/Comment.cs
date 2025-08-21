namespace BlogV1.Models
{
    public class Comment
    {
        public int Id { get; set; } 
        public int BlogId { get; set; } 
        public DateTime PublishDate { get; set; } 
        public string Name { get; set; } required
        public string Email { get; set; } required
        public string Message { get; set; } 

    }
}
