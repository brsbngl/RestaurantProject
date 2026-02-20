using RestaurantProject.Entities.Common;

namespace RestaurantProject.Entities
{
    public class Product:BaseEntity
    {
        public string ImageUrl { get; set; }
        public string Name { get; set; }
        public string Description { get; set; }
        public string CategoryName { get; set; }
        public string Price { get; set; }
    }
}
