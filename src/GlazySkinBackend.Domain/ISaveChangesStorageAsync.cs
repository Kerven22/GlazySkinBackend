namespace GlazySkin.Domain;

public interface ISaveChangesStorageAsync
{
    Task SaveCahnges(CancellationToken cancellationToken); 
}