using Microsoft.Extensions.Logging;
using Newtonsoft.Json;
using HotelAccounting.Data;
using HotelAccounting.Enums;
using HotelAccounting.Models;
using HotelAccounting.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace HotelAccounting.Repositories.Implementations;

internal class StayRepository : IStayRepository
{
    private readonly DataContext _context;
    private readonly ILogger<StayRepository> _logger;

    public StayRepository(DataContext context, ILogger<StayRepository> logger)
    {
        _context = context;
        _logger = logger;
    }

    public void CreateStay(Stay stay)
    {
        _logger.LogInformation("Добавление проживания (с транзакцией)");
        _logger.LogDebug("Объект: {json}", JsonConvert.SerializeObject(stay));

        var room = _context.Rooms.Find(stay.RoomId)
            ?? throw new InvalidOperationException("Выбранный номер не найден");
        var today = stay.CheckInDate.Date;

        // В номере уже кто-то живет (заселение без даты выезда или с выездом позже даты заезда)
        var occupied = _context.Stays.Any(s => s.RoomId == stay.RoomId
            && (s.CheckOutDate == null || s.CheckOutDate.Value.Date > today));
        if (occupied)
            throw new InvalidOperationException("Номер уже занят другим гостем");

        // Номер забронирован на эту дату другим гостем
        var reservedByOther = _context.Bookings.Any(b => b.RoomId == stay.RoomId
            && b.GuestId != stay.GuestId
            && b.CheckInDate.Date <= today && today < b.CheckOutDate.Date);
        if (reservedByOther)
            throw new InvalidOperationException("Номер забронирован другим гостем на эту дату");

        using var transaction = _context.Database.BeginTransaction();
        try
        {
            _context.Stays.Add(stay);
            _context.Entry(room).Property(r => r.Status).CurrentValue = RoomStatus.Occupied;
            _context.SaveChanges();
            transaction.Commit();
        }
        catch (Exception ex)
        {
            transaction.Rollback();
            _logger.LogError(ex, "Ошибка при добавлении проживания (транзакция отменена)");
            throw;
        }
    }

    public void CheckOutStay(int id)
    {
        _logger.LogInformation("Выселение: заселение {Id}", id);

        var stay = _context.Stays.Find(id)
            ?? throw new InvalidOperationException("Заселение не найдено");
        if (stay.CheckOutDate != null)
            throw new InvalidOperationException("Гость уже выселен");

        using var transaction = _context.Database.BeginTransaction();
        try
        {
            _context.Entry(stay).Property(s => s.CheckOutDate).CurrentValue = DateTime.Now;

            var room = _context.Rooms.Find(stay.RoomId);
            if (room != null)
            {
                _context.Entry(room).Property(r => r.Status).CurrentValue = RoomStatus.Free;
            }

            _context.SaveChanges();
            transaction.Commit();
        }
        catch (Exception ex)
        {
            transaction.Rollback();
            _logger.LogError(ex, "Ошибка при выселении (транзакция отменена)");
            throw;
        }
    }

    public void DeleteStay(int id)
    {
        _logger.LogInformation("Удаление проживания {Id}", id);
        var stay = _context.Stays.Find(id);
        if (stay == null) return;

        // Если гость еще не выселен, освобождаем номер
        if (stay.CheckOutDate == null)
        {
            var room = _context.Rooms.Find(stay.RoomId);
            if (room != null && room.Status == RoomStatus.Occupied)
            {
                _context.Entry(room).Property(r => r.Status).CurrentValue = RoomStatus.Free;
            }
        }

        _context.Stays.Remove(stay);
        _context.SaveChanges();
    }

    /// <summary>Фильтр по периоду: дата заезда попадает в [dateFrom; dateTo] включительно.</summary>
    public IEnumerable<Stay> ReadStays(DateTime? dateFrom = null, DateTime? dateTo = null, int? roomId = null, int? guestId = null)
    {
        _logger.LogInformation("Получение проживаний");
        var query = _context.Stays.AsQueryable();

        if (dateFrom.HasValue) query = query.Where(s => s.CheckInDate >= dateFrom.Value.Date);
        if (dateTo.HasValue)
        {
            var dateToExclusive = dateTo.Value.Date.AddDays(1);
            query = query.Where(s => s.CheckInDate < dateToExclusive);
        }
        if (roomId.HasValue) query = query.Where(s => s.RoomId == roomId);
        if (guestId.HasValue) query = query.Where(s => s.GuestId == guestId);

        return query.ToList();
    }
}