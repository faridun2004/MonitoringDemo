using MonitoringDemo.Metrics;
using System.Diagnostics;

namespace MonitoringDemo.Services;

public class CreditService(
    ILogger<CreditService> logger,
    CreditMetrics metrics)
{
    private static readonly ActivitySource ActivitySource =
        new("Monitoring.Api");

    public string CreateCredit(int userId, decimal amount)
    {
        using var activity =
            ActivitySource.StartActivity("CreditService.CreateCredit");

        var stopwatch = Stopwatch.StartNew();

        metrics.OperationStarted();
        try
        {
            logger.LogInformation(
                "Credit creation started for user {UserId}",
                userId);
            Thread.Sleep(5000);

            var isValid = ValidateAmount(amount);

            if (!isValid)
            {
                activity?.SetStatus(
                    ActivityStatusCode.Error,
                    "Invalid credit amount");

                metrics.CreditRejected("RejectCredit");

                logger.LogWarning(
                    "Invalid credit amount {Amount} for user {UserId}",
                    amount,
                    userId);

                return "Invalid credit amount";
            }

            metrics.CreditCreated("CreateCredit");

            logger.LogInformation(
                "Credit successfully created for user {UserId}",
                userId);

            return "Credit created successfully";
        }
        finally
        {
            stopwatch.Stop();

            metrics.RecordProcessingDuration(
                stopwatch.Elapsed.TotalMilliseconds);

            metrics.OperationFinished();
        }
    }

    private static bool ValidateAmount(decimal amount)
    {
        using var activity =
            ActivitySource.StartActivity("CreditService.ValidateAmount");

        activity?.SetTag("credit.amount", amount);

        return amount > 0;
    }
}