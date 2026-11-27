using HotelAccounting.Repositories.Interfaces;
using Microsoft.Extensions.Logging;

namespace HotelAccounting.Reports
{
    internal class ChartReport
    {
        private readonly IStayRepository _stayRepository;
        private readonly IRoomRepository _roomRepository;
        private readonly IRoomCategoryRepository _categoryRepository;
        private readonly ILogger<ChartReport> _logger;

        public ChartReport(IStayRepository stayRepository, IRoomRepository roomRepository,
            IRoomCategoryRepository categoryRepository, ILogger<ChartReport> logger)
        {
            _stayRepository = stayRepository;
            _roomRepository = roomRepository;
            _categoryRepository = categoryRepository;
            _logger = logger;
        }

        /// <summary>Диаграмма: сколько номеров каждой категории занято на выбранную дату.</summary>
        public bool CreateChart(string filePath, DateTime dateTime)
        {
            try
            {
                var date = dateTime.Date;
                _logger.LogInformation("Формирование PDF-отчета: дата {Date}, файл {Path}",
                    date.ToString("dd.MM.yyyy"), filePath);

                var rooms = _roomRepository.ReadRooms()
                    .GroupBy(r => r.Id).ToDictionary(g => g.Key, g => g.First());
                var categories = _categoryRepository.ReadRoomCategories()
                    .GroupBy(c => c.Id).ToDictionary(g => g.Key, g => g.First().Name);

                // Заселения, действующие на выбранную дату
                var chartData = _stayRepository.ReadStays()
                    .Where(s => s.CheckInDate.Date <= date
                                && (s.CheckOutDate == null || s.CheckOutDate.Value.Date > date)
                                && rooms.ContainsKey(s.RoomId))
                    .GroupBy(s => categories.GetValueOrDefault(rooms[s.RoomId].CategoryId, "Без категории"))
                    .Select(g =>
                    {
                        var occupied = g.Select(x => x.RoomId).Distinct().Count();
                        return (Caption: $"{g.Key} ({occupied})", Value: (double)occupied);
                    })
                    .ToList();

                if (chartData.Count == 0)
                {
                    _logger.LogWarning("Нет занятых номеров на дату {Date}", date.ToString("dd.MM.yyyy"));
                    return false;
                }

                new PdfBuilder(filePath)
                    .AddHeader("Загрузка номеров")
                    .AddText($"Дата: {date:dd.MM.yyyy}")
                    .AddText($"Всего занято номеров: {chartData.Sum(x => (int)x.Value)}")
                    .AddPieChart("Занятые номера по категориям", chartData)
                    .Build();

                _logger.LogInformation("Отчет PDF успешно сформирован: {Path}", filePath);
                return true;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Ошибка при формировании отчета PDF");
                return false;
            }
        }
    }
}