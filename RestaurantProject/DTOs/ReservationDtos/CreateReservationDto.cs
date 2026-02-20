namespace RestaurantProject.DTOs.ReservationDtos
{
    public class CreateReservationDto
    {
        public string PhoneNo { get; set; }

        public string NameSurname { get; set; }
        public string PeopleCount { get; set; }
        public DateTime ReservationTime { get; set; }
    }
}
