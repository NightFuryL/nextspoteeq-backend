using System.Diagnostics;
using MediatR;

namespace NextSpoteeq.Server.Features.Common.Behavior;

public class LoggingBehavior<TRequest, TResponse> : IPipelineBehavior<TRequest, TResponse>
    where TRequest : notnull
{
    private readonly ILogger<LoggingBehavior<TRequest, TResponse>> _logger;

    public LoggingBehavior(ILogger<LoggingBehavior<TRequest, TResponse>> logger)
    {
        _logger = logger;
    }

    public async Task<TResponse> Handle(
        TRequest request,
        RequestHandlerDelegate<TResponse> next,
        CancellationToken cancellationToken)
    {
        var requestName = typeof(TRequest).Name;
        _logger.LogInformation("Handling {RequestName}", requestName);

        var timer = Stopwatch.StartNew();
        try
        {
            var response = await next(cancellationToken);
            timer.Stop();

            if (timer.ElapsedMilliseconds > 500)
            {
                _logger.LogWarning(
                    "Slow request {RequestName} finished processing in {ElapsedMilliseconds}ms",
                    requestName,
                    timer.ElapsedMilliseconds);
            }
            else
            {
                _logger.LogInformation(
                    "Request {RequestName} finished processing in {ElapsedMilliseconds}ms",
                    requestName,
                    timer.ElapsedMilliseconds);
            }

            return response;
        }
        catch (Exception ex)
        {
            timer.Stop();
            _logger.LogError(
                ex,
                "Error in processing {RequestName} after {ElapsedMilliseconds}ms",
                requestName,
                timer.ElapsedMilliseconds);
            throw;
        }
    }
}
