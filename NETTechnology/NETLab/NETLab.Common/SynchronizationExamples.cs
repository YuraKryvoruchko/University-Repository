using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace NETLab.Common
{
    public static class SynchronizationExamples
    {
        // LOCK
        private static readonly object _lockObject = new();

        private static int _counter = 0;

        // SEMAPHORE
        private static readonly SemaphoreSlim _semaphore =
            new(2, 2);

        // AUTO RESET EVENT
        private static readonly AutoResetEvent _autoResetEvent =
            new(false);

        public static async Task RunAllAsync()
        {
            await TestLockAsync();

            await TestSemaphoreAsync();

            await TestAutoResetEventAsync();
        }

        // =================================
        // LOCK
        // =================================

        private static async Task TestLockAsync()
        {
            Console.WriteLine("\n--- LOCK ---");

            _counter = 0;

            await Task.Run(() =>
            {
                Parallel.For(0, 1000, i =>
                {
                    lock (_lockObject)
                    {
                        _counter++;
                    }
                });
            });

            Console.WriteLine(
                $"Результат лічильника: {_counter}");

            Console.WriteLine(
                "Lock забезпечив безпечний доступ до змінної.");
        }

        // =================================
        // SEMAPHORE
        // =================================

        private static async Task TestSemaphoreAsync()
        {
            Console.WriteLine("\n--- SEMAPHORE ---");

            var tasks = Enumerable.Range(1, 5)
                .Select(async i =>
                {
                    await _semaphore.WaitAsync();

                    try
                    {
                        Console.WriteLine(
                            $"Задача {i} почала виконання.");

                        await Task.Delay(500);

                        Console.WriteLine(
                            $"Задача {i} завершила виконання.");
                    }
                    finally
                    {
                        _semaphore.Release();
                    }
                });

            await Task.WhenAll(tasks);

            Console.WriteLine(
                "Semaphore обмежив одночасне виконання двома задачами.");
        }

        // =================================
        // AUTO RESET EVENT
        // =================================

        private static async Task TestAutoResetEventAsync()
        {
            Console.WriteLine("\n--- AUTO RESET EVENT ---");

            // Очікування сигналу в окремому потоці
            Task waitingTask = Task.Run(() =>
            {
                Console.WriteLine(
                    "Потік очікує сигнал...");

                _autoResetEvent.WaitOne();

                Console.WriteLine(
                    "Потік отримав сигнал!");
            });

            await Task.Delay(1000);

            Console.WriteLine(
                "Надсилаємо сигнал...");

            _autoResetEvent.Set();

            await waitingTask;

            Console.WriteLine(
                "AutoResetEvent завершив роботу.");
        }
    }
}
