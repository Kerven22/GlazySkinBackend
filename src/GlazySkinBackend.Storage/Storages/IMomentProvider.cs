namespace GlazySkinBackend.Storage.Storages;

internal interface IMomentProvider
{
     DateTimeOffset GetTime { get; }
}

internal class MomentProvider:IMomentProvider
{
     public DateTimeOffset GetTime => DateTimeOffset.Now;
}