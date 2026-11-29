using System.Diagnostics.Metrics;

namespace MonitoringDemo.Metrics
{
    public class CreditMetrics
    {
        private readonly Counter<long> _createdCredits;
        private readonly Counter<long> _rejectedCredits;
        private readonly Histogram<double> _processingDuration;
        private int _activeCreditOperations;
        private readonly ObservableGauge<int> _activeOperations;

        public CreditMetrics()
        {
            var meter = new Meter("Monitoring.Api");

            _createdCredits = meter.CreateCounter<long>(
                "credits.created",
                unit: "{credit}",
                description: "Total number of successfully created credits");

            _rejectedCredits = meter.CreateCounter<long>(
                "credits.rejected",
                unit: "{credit}",
                description: "Total number of rejected credits");

            _processingDuration = meter.CreateHistogram<double>(
                "credits.processing.duration",
                unit: "ms",
                description: "Credit processing duration");

            _activeOperations = meter.CreateObservableGauge(
                "credits.active.operations",
                () => Volatile.Read(ref _activeCreditOperations),
                unit: "{operation}",
                description: "Number of currently active credit operations");
        }

        //public void CreditCreated()
        //{
        //    _createdCredits.Add(1);
        //}

        public void CreditCreated(string operation)
        {
            _createdCredits.Add(
                1,
                new KeyValuePair<string, object?>("operation", operation));
        }

        //similary for danger example, we can add operation name to the rejected credits counter

        //public void CreditCreated(string operation, int userId)
        //{
        //    _createdCredits.Add(
        //         1,
        //         new KeyValuePair<string, object?>("userId", userId));
        //}

        public void CreditRejected(string operation)
        {
            _rejectedCredits.Add(
                1,
                new KeyValuePair<string, object?>("operation", operation));
        }

        public void RecordProcessingDuration(double milliseconds)
        {
            _processingDuration.Record(milliseconds);
        }

        public void OperationStarted()
        {
            Interlocked.Increment(ref _activeCreditOperations);
        }

        public void OperationFinished()
        {
            Interlocked.Decrement(ref _activeCreditOperations);
        }
    }
}
