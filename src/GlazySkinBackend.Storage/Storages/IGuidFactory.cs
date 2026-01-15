namespace GlazySkinBackend.Storage.Storages;

internal interface IGuidFactory
{
    Guid Create { get; } 
}

internal class GuidFactory:IGuidFactory
{
    public Guid Create => Guid.NewGuid();
}