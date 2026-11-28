using Microsoft.Extensions.Logging;
using HotelAccounting.Data;
using HotelAccounting.Models;
using HotelAccounting.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace HotelAccounting.Repositories.Implementations;

internal class GuestRepository : IGuestRepository
{
    private readonly DataContext _context;
    private readonly ILogger<GuestRepository> _logger;

    public GuestRepository(DataContext context, ILogger<GuestRepository> logger)
    {
        _context = context;
        _logger = logger;
    }

    public void CreateGuest(Guest guest)
    {
        _logger.LogInformation("Добавление гостя");
        _context.Guests.Add(guest);
        _context.SaveChanges();
    }

    public void UpdateGuest(Guest guest)
    {
        _logger.LogInformation("Редактирование гостя");
        try
        {
            var existing = _context.Guests.Find(guest.Id);
            if (existing != null)
            {
                _context.Entry(existing).State = EntityState.Detached;
            }

            _context.Guests.Update(guest);
            _context.SaveChanges();
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Ошибка при редактировании гостя");
            throw;
        }
    }

    public void DeleteGuest(int id)
    {
        _logger.LogInformation("Удаление гостя");
        var guest = _context.Guests.Find(id);
        if (guest == null) return;

        if (_context.Stays.Any(s => s.GuestId == id) || _context.Bookings.Any(b => b.GuestId == id))
            throw new InvalidOperationException("Нельзя удалить гостя: у него есть бронирования или заселения");

        try
        {
            _context.Guests.Remove(guest);
            _context.SaveChanges();
        }
        catch (DbUpdateException ex)
        {
            _logger.LogError(ex, "Ошибка при удалении гостя");
            throw new InvalidOperationException("Нельзя удалить гостя: на него ссылаются другие записи", ex);
        }
    }

    public Guest ReadGuestById(int id) => _context.Guests.Find(id);

    public IEnumerable<Guest> ReadGuests() => _context.Guests.ToList();
}