using RestaurantProject.Entities.Common;

namespace RestaurantProject.Entities
{
    public class Contact : BaseEntity
    {
        public string MapUrl { get; set; }
        public string Title { get; set; }
        public string Description { get; set; }
        public string PhoneNumber { get; set; }
        public string Address { get; set; }
        public string Mail { get; set; }
    }
}
