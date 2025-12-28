namespace GlazySkin.Domain.UseCases.Exceptions;

public class IntentionManagerException:Exception
{
    public IntentionManagerException():base("Action is not Allowed!")
    {

    }
}