namespace OopMonitoringLab;

public class SlowService : ServiceBase
{
    public SlowService() : base("SlowService", 200, 0.15) { }

    public override Response Process(Request request)
    {
        int latency = SimulateLatency();
        bool success = !ShouldFail();

        var response = new Response(success, latency,
            success ? null : "ERR_SLOW_FAIL",
            success ? null : "SlowService failed randomly");

        Log(request, response);
        return response;
    }
}