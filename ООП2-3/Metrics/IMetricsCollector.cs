// IMetricsCollector.cs
namespace OopMonitoringLab;

public interface IMetricsCollector
{
    void RegisterService(IService service);
    void Record(Request request, Response response);
    IReadOnlyCollection<ServiceMetrics> GetCurrentMetrics();
}