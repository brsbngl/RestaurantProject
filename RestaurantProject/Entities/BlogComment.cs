using RestaurantProject.Entities.Common;
using System.ComponentModel.DataAnnotations;

namespace RestaurantProject.Entities
{
    public class BlogComment : BaseEntity
    {
        
        public string FullName { get; set; }
        public string Email { get; set; }
        public string Description { get; set; }
        public DateTime CommentTime { get; set; }
    }
}
