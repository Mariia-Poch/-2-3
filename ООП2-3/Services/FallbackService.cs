namespace OopMonitoringLab;

public class FallbackService : IService
{
    private readonly IService _primary;
    private readonly IService _fallback;

    public string Name => _primary.Name + "WithFallback";
    public int BaseLatencyMs => _primary.BaseLatencyMs;
    public double FailureProbability => _primary.FailureProbability;

    public FallbackService(IService primary, IService fallback)
    {
        _primary = primary;
        _fallback = fallback;
    }

    public Response Process(Request request)
    {
        //пробуем основной сервис
        var primaryResponse = _primary.Process(request);

        //если успех — возвращаем
        if (primaryResponse.IsSuccess)
            return primaryResponse;

        //если провал — пробуем fallback
        Console.WriteLine($"⚠️ Primary {_primary.Name} failed. Trying fallback {_fallback.Name}...");
        var fallbackResponse = _fallback.Process(request);

        // Если fallback успешен — меняем флаг
        if (fallbackResponse.IsSuccess)
        {
            // новый ответ с пометкой, что это fallback
            return new Response(true, fallbackResponse.LatencyMs, null, "[Fallback Success]");
        }

        // Если и fallback упал — возвращаем его ошибку
        return fallbackResponse;
    }
}