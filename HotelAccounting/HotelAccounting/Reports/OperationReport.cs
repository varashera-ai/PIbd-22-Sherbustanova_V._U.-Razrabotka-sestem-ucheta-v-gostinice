using HotelAccounting.Repositories.Interfaces;
using Microsoft.Extensions.Logging;

namespace HotelAccounting.Reports
{
    internal class OperationReport
    {
        private readonly IBookingRepository _bookingRepository;
        private readonly IStayRepository _stayRepository;
        private readonly IGuestRepository _guestRepository;
        private readonly IRoomRepository _roomRepository;
        private readonly IRoomCategoryRepository _categoryRepository;
        private readonly ILogger<OperationReport> _logger;

        private record OperationRow(string Type, DateTime CheckIn, DateTime? CheckOut,
            string Guest, string Room, int Nights, decimal? Amount);

        public OperationReport(IBookingRepository bookingRepository, IStayRepository stayRepository,
            IGuestRepository guestRepository, IRoomRepository roomRepository,
            IRoomCategoryRepository categoryRepository, ILogger<OperationReport> logger)
        {
            _bookingRepository = bookingRepository;
            _stayRepository = stayRepository;
            _guestRepository = guestRepository;
            _roomRepository = roomRepository;
            _categoryRepository = categoryRepository;
            _logger = logger;
        }

        /// <summary>
        /// Отчет по гостю (справочник), который встречается в бронированиях и заселениях.
        /// Если guestId не указан, берутся все гости.
        /// </summary>
        public bool CreateReport(string filePath, DateTime startDate, DateTime endDate, int? guestId = null)
        {
            try
            {
                _logger.LogInformation(
                    "Формирование Excel-отчета: период {From} - {To}, гость {GuestId}, файл {Path}",
                    startDate.ToString("dd.MM.yyyy"), endDate.ToString("dd.MM.yyyy"),
                    guestId?.ToString() ?? "все", filePath);

                var from = startDate.Date;
                var to = endDate.Date.AddDays(1); // конечная дата включается целиком

                var guests = _guestRepository.ReadGuests()
                    .GroupBy(g => g.Id).ToDictionary(g => g.Key, g => g.First().FullName);
                var rooms = _roomRepository.ReadRooms()
                    .GroupBy(r => r.Id).ToDictionary(g => g.Key, g => g.First());
                var prices = _categoryRepository.ReadRoomCategories()
                    .GroupBy(c => c.Id).ToDictionary(g => g.Key, g => g.First().PricePerNight);

                string GuestName(int id) => guests.GetValueOrDefault(id, $"ID {id}");
                string RoomNumber(int id) => rooms.TryGetValue(id, out var room) ? room.RoomNumber.ToString() : $"ID {id}";
                decimal NightPrice(int roomId) => rooms.TryGetValue(roomId, out var room) ? prices.GetValueOrDefault(room.CategoryId) : 0m;

                var bookingRows = _bookingRepository.ReadBookings()
                    .Where(b => b.CheckInDate >= from && b.CheckInDate < to && (guestId == null || b.GuestId == guestId))
                    .Select(b => new OperationRow("Бронирование", b.CheckInDate, b.CheckOutDate,
                        GuestName(b.GuestId), RoomNumber(b.RoomId),
                        CountNights(b.CheckInDate, b.CheckOutDate), null))
                    .ToList();

                var stayRows = _stayRepository.ReadStays()
                    .Where(s => s.CheckInDate >= from && s.CheckInDate < to && (guestId == null || s.GuestId == guestId))
                    .Select(s =>
                    {
                        var nights = CountNights(s.CheckInDate, s.CheckOutDate ?? DateTime.Today);
                        return new OperationRow("Заселение", s.CheckInDate, s.CheckOutDate,
                            GuestName(s.GuestId), RoomNumber(s.RoomId), nights, nights * NightPrice(s.RoomId));
                    })
                    .ToList();

                var allRows = bookingRows.Concat(stayRows).OrderBy(r => r.CheckIn).ToList();
                if (allRows.Count == 0)
                {
                    _logger.LogWarning("Нет операций за период {From} - {To}", from.ToString("dd.MM.yyyy"), endDate.ToString("dd.MM.yyyy"));
                    return false;
                }

                // Разные операции заполняют одни и те же колонки; сумма есть только у заселений
                var table = new List<string[]>
                {
                    new[] { "Тип операции", "Гость", "Номер", "Дата заезда", "Дата выезда", "Ночей", "Сумма" }
                };
                table.AddRange(allRows.Select(r => new[]
                {
                    r.Type,
                    r.Guest,
                    r.Room,
                    r.CheckIn.ToString("dd.MM.yyyy"),
                    r.CheckOut?.ToString("dd.MM.yyyy") ?? string.Empty,
                    r.Nights.ToString(),
                    r.Amount?.ToString("F2") ?? string.Empty
                }));

                var totalRow = new[]
                {
                    "Итого",
                    $"Бронирований: {bookingRows.Count}",
                    $"Заселений: {stayRows.Count}",
                    string.Empty,
                    string.Empty,
                    stayRows.Sum(r => r.Nights).ToString(),
                    stayRows.Sum(r => r.Amount ?? 0m).ToString("F2")
                };

                var builder = new ExcelBuilder(filePath)
                    .AddHeader($"Отчет по операциям за период с {from:dd.MM.yyyy} по {endDate:dd.MM.yyyy}", 7);

                if (guestId != null)
                {
                    builder.AddText($"Гость: {GuestName(guestId.Value)}");
                }

                builder.AddText("Сумма рассчитана как количество ночей × цена категории номера (итоги по заселениям).")
                       .AddEmptyRow()
                       .AddTable(table, new[] { 5, 6 }) // «Ночей» и «Сумма» - числа
                       .AddTotalRow(totalRow)
                       .Build();

                _logger.LogInformation("Отчет Excel успешно сформирован: {Path}", filePath);
                return true;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Ошибка при формировании отчета Excel");
                return false;
            }
        }

        private static int CountNights(DateTime checkIn, DateTime checkOut)
        {
            return Math.Max(1, (checkOut.Date - checkIn.Date).Days);
        }
    }
}