using NETLab.Common;
using NETLab.Common.Extensions;
using NETLab.Common.Interfaces;
using NETLab.Common.Services;
using System.Diagnostics;

namespace NETLab.ConsoleApp
{
    internal class Program
    {
        static async Task Main(string[] args)
        {
            Console.OutputEncoding =
                System.Text.Encoding.UTF8;

            Console.WriteLine("====================================");
            Console.WriteLine("   LABORATORY WORK #2 - LIBRARY");
            Console.WriteLine("====================================");

            string dataDirectory = Path.Combine(
                AppContext.BaseDirectory, "data");

            Directory.CreateDirectory(dataDirectory);

            // Створення CRUD-сервісів
            var books = new CrudServiceAsync<Book>(
                Path.Combine(dataDirectory, "books.json"));

            var magazines = new CrudServiceAsync<Magazine>(
                Path.Combine(dataDirectory, "magazines.json"));

            var readers = new CrudServiceAsync<Reader>(
                Path.Combine(dataDirectory, "readers.json"));

            const int count = 1000;

            // =====================================
            // PARALLEL CREATE
            // =====================================

            Console.WriteLine("\n1. PARALLEL CREATE");

            Stopwatch stopwatch = Stopwatch.StartNew();

            // Паралельне створення книг
            await Parallel.ForEachAsync(
                Enumerable.Range(0, count),
                async (i, cancellationToken) =>
                {
                    Book book = Book.CreateNew();

                    await books.CreateAsync(book);
                });

            // Паралельне створення журналів
            await Parallel.ForEachAsync(
                Enumerable.Range(0, count),
                async (i, cancellationToken) =>
                {
                    Magazine magazine = Magazine.CreateNew();

                    await magazines.CreateAsync(magazine);
                });

            // Паралельне створення читачів
            await Parallel.ForEachAsync(
                Enumerable.Range(0, count),
                async (i, cancellationToken) =>
                {
                    Reader reader = Reader.CreateNew();

                    await readers.CreateAsync(reader);
                });

            stopwatch.Stop();

            Console.WriteLine(
                $"Створено книг: {(await books.ReadAllAsync()).Count()}");

            Console.WriteLine(
                $"Створено журналів: {(await magazines.ReadAllAsync()).Count()}");

            Console.WriteLine(
                $"Створено читачів: {(await readers.ReadAllAsync()).Count()}");

            Console.WriteLine(
                $"Загальна кількість: " +
                $"{(await books.ReadAllAsync()).Count() +
                  (await magazines.ReadAllAsync()).Count() +
                  (await readers.ReadAllAsync()).Count()}");

            Console.WriteLine(
                $"Час виконання: {stopwatch.ElapsedMilliseconds} мс");

            // =====================================
            // LINQ STATISTICS
            // =====================================

            Console.WriteLine("\n2. LINQ STATISTICS");

            var allBooks = await books.ReadAllAsync();

            var bookList = allBooks.ToList();

            // Мінімальна кількість сторінок
            Console.WriteLine(
                $"Мінімальна кількість сторінок: " +
                $"{bookList.Min(x => x.Pages)}");

            // Максимальна кількість сторінок
            Console.WriteLine(
                $"Максимальна кількість сторінок: " +
                $"{bookList.Max(x => x.Pages)}");

            // Середня кількість сторінок
            Console.WriteLine(
                $"Середня кількість сторінок: " +
                $"{bookList.Average(x => x.Pages):F2}");

            // Роки видання
            Console.WriteLine(
                $"Найстаріша книга: " +
                $"{bookList.Min(x => x.YearPublished)}");

            Console.WriteLine(
                $"Найновіша книга: " +
                $"{bookList.Max(x => x.YearPublished)}");

            // =====================================
            // PAGINATION
            // =====================================

            Console.WriteLine("\n3. PAGINATION");

            int page = 1;
            int amount = 10;

            var pageBooks = await books.ReadAllAsync(
                page, amount);

            Console.WriteLine(
                $"Сторінка {page}, кількість записів: {amount}");

            foreach (Book book in pageBooks)
            {
                Console.WriteLine(
                    $"{book.Title} | {book.Author} | {book.Pages} стор.");
            }

            // =====================================
            // IENUMERABLE
            // =====================================

            Console.WriteLine("\n4. IENUMERABLE");

            int counter = 0;

            foreach (Book book in books)
            {
                counter++;

                if (counter <= 5)
                {
                    Console.WriteLine(book.Title);
                }
            }

            Console.WriteLine(
                $"Всього об'єктів через IEnumerable: {counter}");

            // =====================================
            // SAVE
            // =====================================

            Console.WriteLine("\n5. ASYNC SAVE");

            bool booksSaved = await books.SaveAsync();

            bool magazinesSaved = await magazines.SaveAsync();

            bool readersSaved = await readers.SaveAsync();

            Console.WriteLine(
                $"Книги збережено: {booksSaved}");

            Console.WriteLine(
                $"Журнали збережено: {magazinesSaved}");

            Console.WriteLine(
                $"Читачі збережено: {readersSaved}");

            // =====================================
            // SYNCHRONIZATION
            // =====================================

            Console.WriteLine("\n6. SYNCHRONIZATION");

            await SynchronizationExamples.RunAllAsync();

            Console.WriteLine("\n====================================");
            Console.WriteLine("       PROGRAM FINISHED");
            Console.WriteLine("====================================");
        }
    }
}
