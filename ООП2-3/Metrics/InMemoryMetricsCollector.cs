using System.Collections.ObjectModel;

namespace OopMonitoringLab;

public class InMemoryMetricsCollector : IMetricsCollector
{
    private readonly Dictionary<string, ServiceMetrics> _metrics = new();

    public void RegisterService(IService service)
    {
        if (!_metrics.ContainsKey(service.Name))
            _metrics[service.Name] = new ServiceMetrics(service.Name);
    }

    public void Record(Request request, Response response)
    {
        if (_metrics.TryGetValue(request.ServiceName, out var metrics))
            metrics.Update(response);
    }

    public IReadOnlyCollection<ServiceMetrics> GetCurrentMetrics()
    {
        return new ReadOnlyCollection<ServiceMetrics>(_metrics.Values.ToList());
    }
}