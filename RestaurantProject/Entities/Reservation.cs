using RestaurantProject.Entities.Common;

namespace RestaurantProject.Entities
{
    public class Reservation : BaseEntity
    {

        public string PhoneNo { get; set; }

        public string NameSurname { get; set; }
        public string PeopleCount { get; set; }
        public DateTime ReservationTime { get; set; }

    }
}
