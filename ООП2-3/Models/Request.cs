namespace OopMonitoringLab;

public class Request
{
    public string ServiceName { get; set; } = string.Empty;
    public int PayloadSize { get; set; }
    public int? DeadlineMs { get; set; }

    public Request(string serviceName, int payloadSize, int? deadlineMs = null)
    {
        ServiceName = serviceName;
        PayloadSize = payloadSize;
        DeadlineMs = deadlineMs;
    }
}