using GlazySkin.Domain.UseCases.Exceptions;

namespace GlazySkin.Domain.Authorization;

public interface IIntentionManager
{
    bool IsAllowed<TIntention>(TIntention intention) where TIntention : struct;
    bool IsAllowed<TIntention, TObject>(TIntention intention, TObject target) where TIntention : struct;
}

internal static class IntentionManagerExtentions
{
    public static void ThrowIfForbidden<TIntention>(this IIntentionManager intentionManager, TIntention intention)
        where TIntention : struct
    {
        if (!intentionManager.IsAllowed(intention))
            throw new IntentionManagerException(); 
    }

    public static void ThrowIfForbiden<TIntention, TObject>(this IIntentionManager intentionManager,
        TIntention intention, TObject target) where TIntention: struct
    {
        if (!intentionManager.IsAllowed(intention, target))
            throw new IntentionManagerException();
    }
}