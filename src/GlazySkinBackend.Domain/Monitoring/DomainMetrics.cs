using System.Collections.Concurrent;
using System.Diagnostics.Metrics;

namespace GlazySkin.Domain.Monitoring;

internal class DomainMetrics
{
    private readonly Meter _meter = new ("GlazySkin.Domain");
    private readonly ConcurrentDictionary<string, Counter<int>> _counters = new();


    public void CategoriesFetch(bool success) => IncrementCounter("get_categories", 1, new Dictionary<string, object?>()
    {
        ["success"] = success
    });
    private void IncrementCounter(string name, int value, IDictionary<string, object?> additionalTags = null)
    {
        var counter = _counters.GetOrAdd(name, _ => _meter.CreateCounter<int>(name));
        counter.Add(value, additionalTags?.ToArray() ?? ReadOnlySpan<KeyValuePair<string, object?>>.Empty);
    }
}