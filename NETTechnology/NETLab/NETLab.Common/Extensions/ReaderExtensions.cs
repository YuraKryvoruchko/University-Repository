using NETLab.Common.Models;

namespace NETLab.Common.Extensions
{
    public static class ReaderExtensions
    {
        // Метод розширення
        public static void SendMessage(
            this Reader reader,
            string message)
        {
            ArgumentNullException.ThrowIfNull(reader);

            Console.WriteLine(
                $"Повідомлення для {reader.FullName} " +
                $"({reader.Email}): {message}");
        }
    }
}
