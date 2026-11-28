using Microsoft.Extensions.Logging;
using HotelAccounting.Data;
using HotelAccounting.Models;
using HotelAccounting.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace HotelAccounting.Repositories.Implementations;

internal class BookingRepository : IBookingRepository
{
    private readonly DataContext _context;
    private readonly ILogger<BookingRepository> _logger;

    public BookingRepository(DataContext context, ILogger<BookingRepository> logger)
    {
        _context = context;
        _logger = logger;
    }

    public void CreateBooking(Booking booking)
    {
        var from = booking.CheckInDate.Date;
        var to = booking.CheckOutDate.Date;

        _logger.LogInformation("Добавление бронирования: номер {RoomId}, гость {GuestId}, {From} - {To}",
            booking.RoomId, booking.GuestId, from.ToString("dd.MM.yyyy"), to.ToString("dd.MM.yyyy"));

        if (from >= to)
            throw new InvalidOperationException("Дата выезда должна быть позже даты заезда");

        // Промежутки считаются полуоткрытыми: выезд и заезд в один день не конфликтуют
        var bookedByOther = _context.Bookings.Any(b => b.RoomId == booking.RoomId
            && b.CheckInDate.Date < to && from < b.CheckOutDate.Date);
        if (bookedByOther)
            throw new InvalidOperationException("Номер уже забронирован на выбранные даты");

        var occupiedByStay = _context.Stays.Any(s => s.RoomId == booking.RoomId
            && s.CheckInDate.Date < to
            && (s.CheckOutDate == null || s.CheckOutDate.Value.Date > from));
        if (occupiedByStay)
            throw new InvalidOperationException("В выбранные даты в этом номере проживает гость");

        try
        {
            _context.Bookings.Add(booking);
            _context.SaveChanges();
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Ошибка при добавлении бронирования");
            throw;
        }
    }

    public void DeleteBooking(int id)
    {
        _logger.LogInformation("Удаление бронирования {Id}", id);
        var booking = _context.Bookings.Find(id);
        if (booking != null)
        {
            _context.Bookings.Remove(booking);
            _context.SaveChanges();
        }
    }

    /// <summary>Фильтр по периоду: дата заезда попадает в [dateFrom; dateTo] включительно.</summary>
    public IEnumerable<Booking> ReadBookings(DateTime? dateFrom = null, DateTime? dateTo = null, int? roomId = null, int? guestId = null)
    {
        _logger.LogInformation("Получение бронирований");
        var query = _context.Bookings.AsQueryable();

        if (dateFrom.HasValue) query = query.Where(b => b.CheckInDate >= dateFrom.Value.Date);
        if (dateTo.HasValue)
        {
            var dateToExclusive = dateTo.Value.Date.AddDays(1);
            query = query.Where(b => b.CheckInDate < dateToExclusive);
        }
        if (roomId.HasValue) query = query.Where(b => b.RoomId == roomId);
        if (guestId.HasValue) query = query.Where(b => b.GuestId == guestId);

        return query.ToList();
    }
}