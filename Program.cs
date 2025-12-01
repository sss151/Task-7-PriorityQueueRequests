using System;
using System.Collections.Generic;
using System.IO;
using Task6;

namespace Task7
{
    class Program
    {
        private static readonly Random random = new Random();
        private static int requestCounter = 1;

        static void Main(string[] args)
        {
            Console.WriteLine("=== Система обработки заявок в приоритетной очереди ===");

            // Ввод количества шагов
            Console.Write("Введите количество шагов добавления заявок (N): ");
            int N;
            while (!int.TryParse(Console.ReadLine(), out N) || N <= 0)
            {
                Console.Write("Ошибка! Введите положительное целое число: ");
            }

            // Создаем очередь с приоритетами
            var priorityQueue = new MyPriorityQueue<Request>();
            var allRequests = new List<Request>();
            var logEntries = new List<string>();

            string logFile = "log.txt";

            Console.WriteLine($"\nНачинаем обработку {N} шагов...");

            // Шаги добавления заявок
            for (int step = 1; step <= N; step++)
            {
                ProcessStep(priorityQueue, allRequests, logEntries, step, true);
            }

            Console.WriteLine($"\nЗавершено {N} шагов добавления. Продолжаем удаление...");

            // Шаги только удаления
            int removalStep = N + 1;
            while (!priorityQueue.IsEmpty())
            {
                ProcessStep(priorityQueue, allRequests, logEntries, removalStep, false);
                removalStep++;
            }

            Console.WriteLine("\nОчередь пуста. Анализируем результаты...");

            // Анализ результатов
            AnalyzeResults(allRequests, logEntries, logFile);

            Console.WriteLine($"\nЛоги сохранены в файл: {logFile}");
            Console.WriteLine("Нажмите любую клавишу для выхода...");
            Console.ReadKey();
        }

        static void ProcessStep(MyPriorityQueue<Request> queue, List<Request> allRequests,
                              List<string> logEntries, int step, bool addRequests)
        {
            // Добавление заявок (только на шагах 1..N)
            if (addRequests)
            {
                int requestsToAdd = random.Next(1, 11); // От 1 до 10 заявок

                for (int i = 0; i < requestsToAdd; i++)
                {
                    int priority = random.Next(1, 6); // Приоритет от 1 до 5
                    var request = new Request(priority, requestCounter, step);

                    queue.Add(request);
                    allRequests.Add(request);

                    // Логгирование добавления
                    string addLog = $"ADD {request.RequestId} {request.Priority} {step}";
                    logEntries.Add(addLog);
                    Console.WriteLine($"  {addLog}");

                    requestCounter++;
                }
            }

            // Удаление заявки с наивысшим приоритетом (если очередь не пуста)
            if (!queue.IsEmpty())
            {
                var removedRequest = queue.Poll();
                removedRequest.StepRemoved = step;

                // Логгирование удаления
                string removeLog = $"REMOVE {removedRequest.RequestId} {removedRequest.Priority} {step}";
                logEntries.Add(removeLog);
                Console.WriteLine($"  {removeLog}");
            }
        }

        static void AnalyzeResults(List<Request> allRequests, List<string> logEntries, string logFile)
        {
            // Поиск заявки с максимальным временем ожидания
            Request maxWaitRequest = null;
            int maxWaitTime = 0;

            foreach (var request in allRequests)
            {
                if (request.StepRemoved.HasValue)
                {
                    int waitTime = request.GetWaitTime();
                    if (waitTime > maxWaitTime)
                    {
                        maxWaitTime = waitTime;
                        maxWaitRequest = request;
                    }
                }
            }

            // Вывод результатов
            if (maxWaitRequest != null)
            {
                Console.WriteLine("\n=== РЕЗУЛЬТАТЫ ===");
                Console.WriteLine($"Максимальное время ожидания: {maxWaitTime} шагов");
                Console.WriteLine($"Информация о заявке:");
                Console.WriteLine($"  Номер заявки: {maxWaitRequest.RequestId}");
                Console.WriteLine($"  Приоритет: {maxWaitRequest.Priority}");
                Console.WriteLine($"  Шаг добавления: {maxWaitRequest.StepAdded}");
                Console.WriteLine($"  Шаг удаления: {maxWaitRequest.StepRemoved}");
                Console.WriteLine($"  Время ожидания: {maxWaitTime} шагов");
            }
            else
            {
                Console.WriteLine("Нет данных для анализа.");
            }

            // Статистика
            Console.WriteLine($"\n=== СТАТИСТИКА ===");
            Console.WriteLine($"Всего обработано заявок: {allRequests.Count}");
            Console.WriteLine($"Всего выполнено операций: {logEntries.Count}");

            // Сохранение логов в файл
            try
            {
                File.WriteAllLines(logFile, logEntries);
                Console.WriteLine($"Логи успешно сохранены в {logFile}");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Ошибка при сохранении логов: {ex.Message}");
            }
        }
    }
}