using HotelAccounting.Repositories.Interfaces;
using Microsoft.Extensions.Logging;

namespace HotelAccounting.Reports
{
    internal class DirectoryReport
    {
        private static readonly Dictionary<string, string> Translations = new()
        {
            ["None"] = "Не задан",
            ["Free"] = "Свободен",
            ["Booked"] = "Забронирован",
            ["Occupied"] = "Занят",
            ["Cleaning"] = "Уборка",
            ["MiniBar"] = "Мини-бар",
            ["Laundry"] = "Прачечная",
            ["Transfer"] = "Трансфер"
        };

        private readonly IGuestRepository _guestRepository;
        private readonly IRoomCategoryRepository _categoryRepository;
        private readonly IRoomRepository _roomRepository;
        private readonly IServiceRepository _serviceRepository;
        private readonly ILogger<DirectoryReport> _logger;

        public DirectoryReport(IGuestRepository guestRepository, IRoomCategoryRepository categoryRepository,
            IRoomRepository roomRepository, IServiceRepository serviceRepository, ILogger<DirectoryReport> logger)
        {
            _guestRepository = guestRepository;
            _categoryRepository = categoryRepository;
            _roomRepository = roomRepository;
            _serviceRepository = serviceRepository;
            _logger = logger;
        }

        /// <param name="includeRooms">Необязательный параметр: старые вызовы с двумя флагами продолжат работать.</param>
        public bool CreateDoc(string filePath, bool includeGuests, bool includeCategories,
            bool includeRooms = false, bool includeServices = false)
        {
            try
            {
                _logger.LogInformation(
                    "Формирование Word-отчета: гости {Guests}, категории {Categories}, номера {Rooms}, услуги {Services}, файл {Path}",
                    includeGuests, includeCategories, includeRooms, includeServices, filePath);

                if (!includeGuests && !includeCategories && !includeRooms && !includeServices)
                {
                    _logger.LogWarning("Не выбрано ни одного справочника");
                    return false;
                }

                var builder = new WordBuilder(filePath)
                    .AddHeader("Отчет по справочникам", 16)
                    .AddParagraph($"Сформирован: {DateTime.Now:dd.MM.yyyy HH:mm}");

                if (includeGuests)
                {
                    var rows = _guestRepository.ReadGuests()
                        .OrderBy(g => g.Id)
                        .Select(g => new[] { g.Id.ToString(), g.FullName, g.PassportNumber, g.Phone, g.IsRegularClient ? "Да" : "Нет" })
                        .ToList();

                    builder.AddHeader("Гости")
                           .AddTable(new[] { 600, 2900, 2000, 2200, 1300 },
                               Prepend(new[] { "ID", "ФИО", "Паспорт", "Телефон", "Постоянный" }, rows));
                }

                if (includeCategories)
                {
                    var rows = _categoryRepository.ReadRoomCategories()
                        .OrderBy(c => c.Id)
                        .Select(c => new[] { c.Id.ToString(), c.Name, c.Capacity.ToString(), c.PricePerNight.ToString("F2") })
                        .ToList();

                    builder.AddHeader("Категории номеров")
                           .AddTable(new[] { 600, 3000, 2400, 3000 },
                               Prepend(new[] { "ID", "Название", "Вместимость", "Цена за ночь" }, rows));
                }

                if (includeRooms)
                {
                    var categories = _categoryRepository.ReadRoomCategories()
                        .GroupBy(c => c.Id)
                        .ToDictionary(g => g.Key, g => g.First().Name);

                    var rows = _roomRepository.ReadRooms()
                        .OrderBy(r => r.Id)
                        .Select(r => new[]
                        {
                            r.Id.ToString(),
                            r.RoomNumber.ToString(),
                            r.Floor.ToString(),
                            Translate(r.Status.ToString()),
                            categories.GetValueOrDefault(r.CategoryId, "—")
                        })
                        .ToList();

                    builder.AddHeader("Номера")
                           .AddTable(new[] { 600, 1700, 1200, 2400, 3100 },
                               Prepend(new[] { "ID", "Номер", "Этаж", "Статус", "Категория" }, rows));
                }

                if (includeServices)
                {
                    var rows = _serviceRepository.ReadServices()
                        .OrderBy(s => s.Id)
                        .Select(s => new[] { s.Id.ToString(), s.Name, s.Price.ToString("F2"), Translate(s.ServiceType.ToString()) })
                        .ToList();

                    builder.AddHeader("Услуги")
                           .AddTable(new[] { 600, 3300, 2000, 3100 },
                               Prepend(new[] { "ID", "Название", "Цена", "Тип услуги" }, rows));
                }

                builder.Build();
                _logger.LogInformation("Отчет Word успешно сформирован: {Path}", filePath);
                return true;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Ошибка при формировании отчета Word");
                return false;
            }
        }

        private static List<string[]> Prepend(string[] header, List<string[]> rows)
        {
            return new List<string[]> { header }.Concat(rows).ToList();
        }

        private static string Translate(string value)
        {
            return Translations.Aggregate(value, (current, pair) => current.Replace(pair.Key, pair.Value));
        }
    }
}