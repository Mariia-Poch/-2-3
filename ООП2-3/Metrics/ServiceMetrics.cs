namespace OopMonitoringLab;

public class ServiceMetrics
{
    public string ServiceName { get; }
    public int TotalRequests { get; private set; }
    public int SuccessfulRequests { get; private set; }
    public int FailedRequests { get; private set; }
    public double AverageLatencyMs { get; private set; }
    public int MaxLatencyMs { get; private set; }

    public ServiceMetrics(string serviceName)
    {
        ServiceName = serviceName;
    }

    public double ErrorRate => TotalRequests == 0 ? 0.0 : (double)FailedRequests / TotalRequests;

    public void Update(Response response)
    {
        TotalRequests++;
        if (response.IsSuccess)
            SuccessfulRequests++;
        else
            FailedRequests++;

        // Обновляем среднюю задержку: (старая * кол-во + новая) / (кол-во + 1)
        AverageLatencyMs = (AverageLatencyMs * (TotalRequests - 1) + response.LatencyMs) / TotalRequests;
        if (response.LatencyMs > MaxLatencyMs)
            MaxLatencyMs = response.LatencyMs;
    }
}