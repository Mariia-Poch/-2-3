using System.Security.Cryptography;

namespace OopMonitoringLab;

public abstract class ServiceBase : IService
{
    public string Name { get; protected set; }
    public int BaseLatencyMs { get; protected set; }
    public double FailureProbability { get; protected set; }
    protected static readonly Random Random = new();

    protected ServiceBase(string name, int baseLatencyMs, double failureProbability)
    {
        Name = name;
        BaseLatencyMs = baseLatencyMs;
        FailureProbability = failureProbability;
    }

    public abstract Response Process(Request request);

    protected virtual void Log(Request request, Response response)
    {
        Console.WriteLine($"[{Name}] Request(payload={request.PayloadSize}) → " +
                          $"Success: {response.IsSuccess}, Latency: {response.LatencyMs}ms");
    }

    // Метод для имитации задержки
    protected int SimulateLatency()
    {
        // ±30% 
        int variation = (int)(BaseLatencyMs * 0.3);
        return BaseLatencyMs + Random.Next(-variation, variation + 1);
    }

    // Метод для имитации ошибки
    protected bool ShouldFail()
    {   //случайное число от 0 до 1
        return Random.NextDouble() < FailureProbability;
    }
}