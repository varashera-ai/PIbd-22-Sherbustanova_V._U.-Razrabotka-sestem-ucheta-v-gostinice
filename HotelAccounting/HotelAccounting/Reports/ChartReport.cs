using HotelAccounting.Repositories.Interfaces;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Linq;

namespace HotelAccounting.Reports
{
    internal class ChartReport
    {
        private readonly IStayRepository _stayRepository;
        private readonly ILogger<ChartReport> _logger;

        public ChartReport(IStayRepository stayRepository, ILogger<ChartReport> logger)
        {
            _stayRepository = stayRepository;
            _logger = logger;
        }

        public bool CreateChart(string filePath, DateTime dateTime)
        {
            try
            {
                var data = _stayRepository.ReadStays()
                    .Where(s => s.CheckInDate.Date == dateTime.Date)
                    .GroupBy(s => s.RoomId)
                    .Select(g => new
                    {
                        RoomId = g.Key,
                        Total = g.Sum(x => x.TotalPaid) 
                    })
                    .ToList();

                if (data.Count == 0)
                {
                    _logger.LogWarning("Нет данных для отчета на выбранную дату.");
                    return false;
                }

                var chartData = data
                    .Select(d => ($"Номер {d.RoomId}", (double)d.Total))
                    .ToList();

                new PdfBuilder(filePath)
                    .AddHeader("Отчет по проживаниям")
                    .AddPieChart($"Распределение оплат на {dateTime:dd.MM.yyyy}", chartData)
                    .Build();

                _logger.LogInformation("Отчет PDF успешно сформирован");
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