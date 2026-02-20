using Mapster;
using MongoDB.Driver;
using MongoDB.Driver.Linq;
using RestaurantProject.DTOs.ReservationDtos;
using RestaurantProject.Entities;
using RestaurantProject.Settings;

namespace RestaurantProject.Services.ReservationServices
{
    public class ReservationService : IReservationService
    {
        private readonly IMongoCollection<Reservation> _reservationCollection;
        public ReservationService(IDatabaseSettings databaseSettings)
        {
            var client = new MongoClient(databaseSettings.ConnectionString);
            var database = client.GetDatabase(databaseSettings.DatabaseName);
            _reservationCollection = database.GetCollection<Reservation>(databaseSettings.ReservationCollectionName);
        }
        public async Task CreateAsync(CreateReservationDto reservationDto)
        {
            reservationDto.ReservationTime = DateTime.SpecifyKind(reservationDto.ReservationTime, DateTimeKind.Local);
            var reservation = reservationDto.Adapt<Reservation>();
            await _reservationCollection.InsertOneAsync(reservation);
        }

        public async Task DeleteAsync(string id)
        {
            await _reservationCollection.DeleteOneAsync(x=> x.Id == id);
        }

        public async Task<List<ResultReservationDto>> GetAllAsync()
        {
            var reservations = await _reservationCollection.AsQueryable().ToListAsync();
            return reservations.Adapt<List<ResultReservationDto>>();

        }

        public async Task<UpdateReservationDto> GetByIdAsync(string id)
        {
            var reservation = await _reservationCollection.Find(x => x.Id == id).FirstOrDefaultAsync();
            return reservation.Adapt<UpdateReservationDto>();
        }

        public async Task UpdateAsync(UpdateReservationDto reservationDto)
        {
            var reservation = reservationDto.Adapt<Reservation>();
            await _reservationCollection.FindOneAndReplaceAsync(x => x.Id == reservation.Id, reservation);
        }
    }
}
