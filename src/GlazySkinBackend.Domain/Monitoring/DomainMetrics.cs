using System.Collections.Concurrent;
using System.Diagnostics;
using System.Diagnostics.Metrics;

namespace GlazySkin.Domain.Monitoring;

public class DomainMetrics()
{
    private readonly Meter _meter = new("GlazySkin.Domain"); 
     
    
    private readonly ConcurrentDictionary<string, Counter<int>> _counters = new();
    
    internal static readonly ActivitySource ActivitySource = new("My.Activity"); 
   
    public void IncrementCounter(string name, int value, IDictionary<string, object?> additionalTags = null)
    {
        var newName = RemoveWords(name);
        var counter = _counters.GetOrAdd(newName, _ => _meter.CreateCounter<int>(newName));
        counter.Add(value, additionalTags?.ToArray() ?? ReadOnlySpan<KeyValuePair<string, object?>>.Empty);
    }

    public static IDictionary<string, object?> ResutlTags(bool success) => new Dictionary<string, object?>()
    {
        ["success"] = success
    };

    
    private string RemoveWords(string input)
    {
        string[] wordsToRemove = { "command", "query" };
        var result = ""; 
        
        foreach (var word in wordsToRemove)
        {
            result = input.ToLower().Replace(word, "");
        }
        return result;
    }
}