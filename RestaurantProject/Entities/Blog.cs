using RestaurantProject.Entities.Common;

namespace RestaurantProject.Entities
{
    public class Blog : BaseEntity
    {
        public string Title { get; set; }
        public string Description { get; set; }
        public string ImageUrl { get; set; }
        public List<String>Tags  { get; set; }
        public string CreateTime { get; set; }
    }
}
