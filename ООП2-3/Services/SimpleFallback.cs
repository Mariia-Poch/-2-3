namespace OopMonitoringLab;

public class SimpleFallback : ServiceBase
{
    public SimpleFallback() : base("SimpleFallback", 30, 0.01) { }

    public override Response Process(Request request)
    {
        int latency = SimulateLatency(); // но очень быстрый и почти не падает
        bool success = !ShouldFail();

        var response = new Response(success, latency,
            success ? null : "ERR_FALLBACK",
            success ? null : "Fallback failed (rare)");

        Log(request, response);
        return response;
    }
}