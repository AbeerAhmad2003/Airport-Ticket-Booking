using FTS.Entities;
using FTS.Entities.Filters;

namespace FTS.Services
{
    interface IBookingService
    {
        List<Booking> GetAllBookings();
        List<Booking> GetBookingsByPassengerId(int passengerId);
        void AddBooking(Booking booking);
        bool RemoveBooking(int bookingId);
        bool UpdateBooking(Booking updatedBooking);
        List<Booking> FilterBookings(BookingFilter filter);
    }
}