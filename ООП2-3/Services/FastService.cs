namespace OopMonitoringLab;

public class FastService : ServiceBase
{
    public FastService() : base("FastService", 50, 0.05) { } //имя, задержка и вероятность ошибки

    public override Response Process(Request request)
    {
        int latency = SimulateLatency();
        bool success = !ShouldFail();

        var response = new Response(success, latency,
            success ? null : "ERR_FAST_FAIL",
            success ? null : "FastService failed randomly");

        Log(request, response);
        return response;
    }
}