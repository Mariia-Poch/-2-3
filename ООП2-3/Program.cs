using OopMonitoringLab;                  // ← говорит: все наши классы — в этом пространстве имён
using System;
using System.Collections.Generic;

namespace OopMonitoringLab
{
    public class Program
    {
        public static void Main(string[] args)     
        {
            // Создаём экземпляры сервисов

            IService fastService = new FastService();
            IService slowService = new SlowService();
            IService fallbackService = new SimpleFallback();

            // Оборачиваем медленный сервис в Fallback-обёртку
            IService slowWithFallback = new FallbackService(slowService, fallbackService);

            // сбор метрик
            IMetricsCollector metricsCollector = new InMemoryMetricsCollector();
            // Регистрируем сервисы, за которыми будем следить
            metricsCollector.RegisterService(fastService);
            metricsCollector.RegisterService(slowWithFallback); //регистрируем ОБЁРТКУ

            // будет оценивать здоровье сервисов
            ServiceHealthEvaluator healthEvaluator = new ServiceHealthEvaluator();

            // Генерируем 20 случайных запросов 
            var requests = new List<Request>();
            var random = new Random();

            for (int i = 0; i < 100; i++)
            {
                // Случайно выбираем: 50% — к FastService, 50% — к SlowServiceWithFallback
                string serviceName = random.Next(2) == 0
                    ? fastService.Name
                    : slowWithFallback.Name;

                int payloadSize = random.Next(10, 1000); // случайный размер данных

                requests.Add(new Request(serviceName, payloadSize));
            }

            // Обрабатываем каждый запрос
            foreach (var request in requests)
            {
                // Выбираем, к какому сервису отправить запрос
                IService service = request.ServiceName switch
                {
                    "FastService" => fastService,
                    _ => slowWithFallback   // потому что имя fallback-обёртки = "SlowServiceWithFallback"
                };

                // Обрабатываем запрос, получаем ответ
                Response response = service.Process(request);

                // Записываем результат в сборщик метрик
                metricsCollector.Record(request, response);
            }

            // Выводим итоговый отчёт
            Console.WriteLine("\n ИТОГОВЫЙ ОТЧЁТ: ");
            foreach (var metrics in metricsCollector.GetCurrentMetrics())
            {
                ServiceHealth health = healthEvaluator.Evaluate(metrics);

                Console.WriteLine($"\nСервис: {metrics.ServiceName}");
                Console.WriteLine($"  Всего запросов: {metrics.TotalRequests}");
                Console.WriteLine($"  Успешно: {metrics.SuccessfulRequests}, Ошибок: {metrics.FailedRequests}");
                Console.WriteLine($"  Процент ошибок: {metrics.ErrorRate:P2}"); // P2 = процент с 2 знаками
                Console.WriteLine($"  Средняя задержка: {metrics.AverageLatencyMs:F1} мс");
                Console.WriteLine($"  Макс. задержка: {metrics.MaxLatencyMs} мс");
                Console.WriteLine($"  Состояние: {health}");
            }

            Console.WriteLine("\nМоделирование завершено. Нажмите Enter для выхода...");
            Console.ReadLine(); // чтобы не закрывалось сразу
        }
    }
}