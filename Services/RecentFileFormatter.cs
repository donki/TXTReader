using System.Globalization;

namespace TXTReader.Services
{
    /// <summary>
    /// Textos de una fila de recientes (tamaño y cuándo se abrió), aparte de la página para poder
    /// probarlos sin interfaz (constitución, General 8.6). Mismo formato que la biblioteca de
    /// PDF Reader; los números y las horas siguen la cultura actual.
    /// </summary>
    public static class RecentFileFormatter
    {
        /// <summary>Tamaño en MB con un decimal desde 1 MB; si no, en KB enteros (nunca menos de 1 KB).</summary>
        public static string Size(long bytes)
        {
            const long megabyte = 1024 * 1024;

            if (bytes >= megabyte)
                return string.Format(CultureInfo.CurrentCulture, "{0:0.0} MB", (double)bytes / megabyte);

            return string.Format(CultureInfo.CurrentCulture, "{0:0} KB", Math.Max(1, bytes / 1024d));
        }

        /// <summary>«Hoy 10:30», «Ayer 18:05» o la fecha corta, respecto a <paramref name="now"/> (hora local).</summary>
        public static string LastOpened(DateTime lastOpened, DateTime now, Func<string, string> text)
        {
            var today = now.Date;

            if (lastOpened.Date == today)
                return $"{text("RecentToday")} {lastOpened.ToString("t", CultureInfo.CurrentCulture)}";

            if (lastOpened.Date == today.AddDays(-1))
                return $"{text("RecentYesterday")} {lastOpened.ToString("t", CultureInfo.CurrentCulture)}";

            return lastOpened.ToString("d", CultureInfo.CurrentCulture);
        }

        /// <summary>Tamaño del fichero, o vacío si no se puede leer (por ejemplo, ya no está).</summary>
        public static string Details(string filePath)
        {
            try
            {
                var info = new FileInfo(filePath);
                return info.Exists ? Size(info.Length) : string.Empty;
            }
            catch (Exception)
            {
                return string.Empty;
            }
        }
    }
}
