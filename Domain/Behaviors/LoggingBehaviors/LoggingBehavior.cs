using MediatR;
using System.Text.Json;

namespace Application.Behaviors.LoggingBehaviors
{

    public class LoggingBehavior<TRequest, TResponse>
    : IPipelineBehavior<TRequest, TResponse>
    {
        public async Task<TResponse> Handle(
            TRequest request,
            RequestHandlerDelegate<TResponse> next,
            CancellationToken cancellationToken)
        {
            var logPath = Path.Combine(
                Directory.GetCurrentDirectory(),
                "Logs",
                "requests.txt");

            Directory.CreateDirectory(
                Path.GetDirectoryName(logPath)!);

            var requestLog =
                $"[{DateTime.Now:yyyy-MM-dd HH:mm:ss}] " +
                $"REQUEST => {typeof(TRequest).Name} " +
                $"{JsonSerializer.Serialize(request)}";

            await File.AppendAllTextAsync(
                logPath,
                requestLog + Environment.NewLine,
                cancellationToken);

            var response = await next();

            var responseLog =
                $"[{DateTime.Now:yyyy-MM-dd HH:mm:ss}] " +
                $"RESPONSE => {typeof(TResponse).Name} " +
                $"{JsonSerializer.Serialize(response)}";

            await File.AppendAllTextAsync(
                logPath,
                responseLog + Environment.NewLine,
                cancellationToken);

            return response;
        }
    }
}
