using HotelAccounting.Models;
using HotelAccounting.Repositories.Interfaces;
using Microsoft.Extensions.Logging;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;

namespace HotelAccounting.Reports
{
    internal class DirectoryReport
    {
        private readonly IGuestRepository _guestRepository;
        private readonly IRoomCategoryRepository _categoryRepository;
        private readonly ILogger<DirectoryReport> _logger;

        public DirectoryReport(IGuestRepository guestRepository, IRoomCategoryRepository categoryRepository, ILogger<DirectoryReport> logger)
        {
            _guestRepository = guestRepository;
            _categoryRepository = categoryRepository;
            _logger = logger;
        }

        public bool CreateDoc(string filePath, bool includeGuests, bool includeCategories)
        {
            try
            {
                var builder = new WordBuilder(filePath).AddHeader("Отчет по справочникам");

                if (includeGuests)
                {
                    var guests = _guestRepository.ReadGuests()
                        .Select(g => new string[] { g.Id.ToString(), g.FullName, g.PassportNumber, g.Phone })
                        .ToList();

                    builder.AddParagraph("Гости")
                           .AddTable(new[] { 500, 2000, 1500, 1000 },
                           new List<string[]> { new[] { "ID", "ФИО", "Паспорт", "Телефон" } }
                           .Concat(guests).ToList());
                }

                if (includeCategories)
                {
                    var categories = _categoryRepository.ReadRoomCategories()
                        .Select(c => new string[] { c.Id.ToString(), c.Name, c.Capacity.ToString(), c.PricePerNight.ToString("F2") })
                        .ToList();

                    builder.AddParagraph("Категории номеров")
                           .AddTable(new[] { 500, 1500, 1000, 1000 },
                           new List<string[]> { new[] { "ID", "Название", "Вместимость", "Цена" } }
                           .Concat(categories).ToList());
                }

                builder.Build();
                _logger.LogInformation("Отчет Word успешно сформирован: {path}", filePath);
                return true;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Ошибка при формировании отчета Word");
                return false;
            }
        }
    }
}