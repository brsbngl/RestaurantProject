using RestaurantProject.Entities.Common;

namespace RestaurantProject.Entities
{
    public class Testimonial : BaseEntity
    {
        public string StarRate { get; set; }
        public string Title { get; set; }
        public string Comment{ get; set; }
    }
}
