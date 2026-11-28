using PdfSharp.Fonts;

namespace HotelAccounting.Reports
{
    /// <summary>
    /// Подключает шрифт Arial из папки Windows, чтобы кириллица в PDF отображалась корректно.
    /// </summary>
    internal class ArialFontResolver : IFontResolver
    {
        private const string FontFamily = "Arial";

        public FontResolverInfo? ResolveTypeface(string familyName, bool isBold, bool isItalic)
        {
            // Любое запрошенное семейство подменяем на Arial
            var faceName = (isBold, isItalic) switch
            {
                (true, true) => "arialbi.ttf",
                (true, false) => "arialbd.ttf",
                (false, true) => "ariali.ttf",
                _ => "arial.ttf"
            };
            return new FontResolverInfo(faceName);
        }

        public byte[]? GetFont(string faceName)
        {
            var path = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.Fonts), faceName);
            return File.ReadAllBytes(path);
        }
    }
}