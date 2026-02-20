using RestaurantProject.Entities.Common;

namespace RestaurantProject.Entities
{
    public class About : BaseEntity
    {
        public string Title { get; set; }
        public string ImageUrl { get; set; }
        public string Description { get; set; }
    }
}
