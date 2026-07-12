using GlazySkin.Domain.Authentication;

namespace GlazySkin.Domain.Authorization;

internal class IntentionManager:IIntentionManager
{
    private readonly IEnumerable<IIntentionResolver> _resolvers;
    private readonly IIdentityProvider _identityProvider;
    
    public IntentionManager(
        IEnumerable<IIntentionResolver> resolvers,
        IIdentityProvider identityProvider)
    {
        _identityProvider = identityProvider;
        _resolvers = resolvers;
    }
    public bool IsAllowed<TIntention>(TIntention intention) where TIntention : struct
    {
        var matchingResolver = _resolvers.OfType<IIntentionResolver<TIntention>>().FirstOrDefault();
        return matchingResolver?.IsAllowed(intention, _identityProvider.Current) ?? false;
    }

    public bool IsAllowed<TIntention, TObject>(TIntention intention, TObject target) where TIntention : struct
    {
        var matchingResolver = _resolvers.OfType<IIntentionResolver<TIntention>>().FirstOrDefault();
        
        return matchingResolver?.IsAllowed(intention, _identityProvider.Current, target) ?? false; 
    }
}