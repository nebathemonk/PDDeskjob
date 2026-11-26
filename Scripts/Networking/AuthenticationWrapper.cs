using System.Threading.Tasks;
using Unity.Services.Authentication;
using Unity.Services.Core;
using UnityEngine;

public static class AuthenticationWrapper
{
    public static AuthState authState { get; private set; } = AuthState.NotAuthenticated;
    public static async Task<AuthState> DoAuth(int maxTries=5)
    {
        if (authState == AuthState.Authenticated)
        {
            return authState;
        }

        if(authState == AuthState.Authenticating)
        {
            Debug.LogWarning("Already authenticating");
            await Authenticating();
            return authState;
        }

        await SignInAnonymouslyAsync(maxTries);

        return authState;
    }

    private static async Task<AuthState> Authenticating()
    {
        while (authState == AuthState.Authenticating || authState == AuthState.NotAuthenticated)
        {
            await Task.Delay(200);
        }
        return authState;
    }

    private static async Task SignInAnonymouslyAsync(int maxTries = 5)
    {
        authState = AuthState.Authenticating;
        int tries = 0; 
        while (authState==AuthState.Authenticating && tries < maxTries)
        {
            try
            {
                await AuthenticationService.Instance.SignInAnonymouslyAsync();
                if (AuthenticationService.Instance.IsSignedIn && AuthenticationService.Instance.IsAuthorized)
                {
                    authState = AuthState.Authenticated;
                    break;
                }
            }
            catch(AuthenticationException authException)
            {
                authState = AuthState.Error;
                Debug.LogError(authException);
            }
            catch(RequestFailedException requestException)
            {
                authState= AuthState.Error;
                Debug.LogError(requestException);
            }

            tries++;
            await Task.Delay(1000); //wait a second in between tries
        }
        if(authState != AuthState.Authenticated)
        {
            authState = AuthState.TimeOut;
            Debug.LogWarning($"Player was not signed in after {tries} tries");
        }
    }
}

public enum AuthState { NotAuthenticated,Authenticating,Authenticated,Error,TimeOut}
