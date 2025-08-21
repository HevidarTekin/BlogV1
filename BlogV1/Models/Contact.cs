namespace BlogV1.Models
{
    public class Contact
    {
        public int Id { get; set; }
        public DateTime CreatedAt { get; set; }
        public String Name { get; set; }
        public String Email { get; set; }
        public string Message { get; set; }
    }
}
