using Microsoft.AspNetCore.Identity;

namespace BlogV1.Identity
{
    public class BlogIdentityUser : IdentityUser
    {
        public string Name { get; set; }
        public string SurName { get; set; }

        //public static implicit operator BlogIdentityUser(BlogIdentityUser v)
        //{
        //    throw new NotImplementedException();
        //}
    }
}
