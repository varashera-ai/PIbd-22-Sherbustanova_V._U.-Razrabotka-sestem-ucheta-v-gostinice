using HotelAccounting.Models;
using HotelAccounting.Repositories.Interfaces;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Linq;

namespace HotelAccounting.Reports
{
    internal class OperationReport
    {
        private readonly IBookingRepository _bookingRepository;
        private readonly IStayRepository _stayRepository;
        private readonly ILogger<OperationReport> _logger;

        public OperationReport(IBookingRepository bookingRepository, IStayRepository stayRepository, ILogger<OperationReport> logger)
        {
            _bookingRepository = bookingRepository;
            _stayRepository = stayRepository;
            _logger = logger;
        }

        public bool CreateReport(string filePath, DateTime startDate, DateTime endDate)
        {
            try
            {
                var bookings = _bookingRepository.ReadBookings()
                    .Where(b => b.CheckInDate >= startDate && b.CheckInDate <= endDate)
                    .Select(b => new string[] { "Бронирование", b.GuestId.ToString(), b.RoomId.ToString(), b.CheckInDate.ToString("dd.MM.yyyy"), "" })
                    .ToList();

                var stays = _stayRepository.ReadStays()
                    .Where(s => s.CheckInDate >= startDate && s.CheckInDate <= endDate)
                    .Select(s => new string[] { "Проживание", s.GuestId.ToString(), s.RoomId.ToString(), s.CheckInDate.ToString("dd.MM.yyyy"), s.TotalPaid.ToString("F2") })
                    .ToList();

                var allData = new List<string[]> { new string[] { "Тип операции", "Гость ID", "Номер ID", "Дата", "Сумма" } };
                allData.AddRange(bookings);
                allData.AddRange(stays);

                decimal totalSum = stays
                    .Select(s => decimal.Parse(s[4]))
                    .Sum();

                allData.Add(new string[] { "Итого", "", "", "", totalSum.ToString("F2") });

                new ExcelBuilder(filePath)
                    .AddHeader("Отчет по операциям за период", 5)
                    .AddTable(allData)
                    .Build();

                _logger.LogInformation("Отчет Excel успешно сформирован");
                return true;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Ошибка при формировании отчета Excel");
                return false;
            }
        }
    }
}