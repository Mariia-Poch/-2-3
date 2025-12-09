namespace OopMonitoringLab;

public class ServiceHealthEvaluator
{
    public double MaxHealthyErrorRate { get; set; } = 0.05; // 5%
    public double MaxDegradedErrorRate { get; set; } = 0.20; // 20%
    public int MaxHealthyLatencyMs { get; set; } = 150;
    public int MaxDegradedLatencyMs { get; set; } = 400;

    public ServiceHealth Evaluate(ServiceMetrics metrics)
    {
        var errorRate = metrics.ErrorRate;
        var avgLatency = metrics.AverageLatencyMs;

        bool highErrors = errorRate > MaxDegradedErrorRate;
        bool highLatency = avgLatency > MaxDegradedLatencyMs;

        if (highErrors || highLatency)
            return ServiceHealth.Unhealthy;

        bool someErrors = errorRate > MaxHealthyErrorRate;
        bool someLatency = avgLatency > MaxHealthyLatencyMs;

        if (someErrors || someLatency)
            return ServiceHealth.Degraded;

        return ServiceHealth.Healthy;
    }
}