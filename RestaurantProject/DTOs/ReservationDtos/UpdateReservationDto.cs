namespace RestaurantProject.DTOs.ReservationDtos
{
    public class UpdateReservationDto
    {
        public string Id { get; set; }
        public string PhoneNo { get; set; }
        public string NameSurname { get; set; }
        public string PeopleCount { get; set; }
        public DateTime ReservationTime { get; set; }
    }
}
