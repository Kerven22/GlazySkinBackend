namespace GlazySkinBackend.Authentication;

public class AuthTokenStorage:IAuthTokenStorage
{
    private const string HeaderKey = "Auth-Token";
    
    public bool TryExtract(HttpContext httpContext, out string token)
    {
        if (httpContext.Request.Headers.TryGetValue(HeaderKey, out var value) &&
            !string.IsNullOrWhiteSpace(value.FirstOrDefault()))
        {
            token = value;
            return true;
        }

        token = string.Empty;
        return false;
    }

    public void Store(HttpContext httpContext, string token) =>
        httpContext.Response.Headers[HeaderKey] = token; 
}