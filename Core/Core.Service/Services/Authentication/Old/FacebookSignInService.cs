//using Microsoft.Extensions.Configuration;
//using System.Text.Json;
//using System.Text.Json.Serialization;
//using VatanAI.Core.Common.Network.Http;
//namespace VatanAI.Core.Service.Authentication;

///// <summary>
///// Service for signing in/up users using Facebook (OAuth/OpenID)
///// </summary>
//[AutoRegister]
//public class FacebookSignInService(IServiceProvider serviceProvider, IConfiguration configuration) : SignInServiceBase(serviceProvider)
//{
//    readonly IConfiguration configuration = configuration;
//    readonly string facebookClientId = configuration["Global:Security:Signin:Facebook:ClientId"]!;
//    readonly string facebookSecret = configuration["Global:Security:Signin:Facebook:Secret"]!;
//    readonly string facebookOAuthTokenUrl = configuration["Global:Security:Signin:Facebook:OAuthTokenUrl"]!;
//    readonly string facebookGraphApiUrl = configuration["Global:Security:Signin:Facebook:facebookGraphApiUrl"]!;
//    readonly string host = configuration["Host"]!;

//    public async Task<User> SigninOrSignupAsync(SigninByFacebookModel model)
//    {
//        var token = await GetAccessTokenAsync(model);
//        var facebookUser = await GetUserInfoAsync(token);
//        User user = await DbContext.Users.SingleOrDefaultAsync(x => x.FacebookUserId == facebookUser.Sub);

//        if (user == null)
//        {
//            return await SignUpAsync(
//                isBusinessOwner: model.Business,
//                displayName: facebookUser.Name,
//                firstName: facebookUser.GivenName,
//                lastName: facebookUser.FamilyName,
//                email: facebookUser.Email,
//                userPictureUrl: facebookUser.PictureUrl,
//                facebookUserId: facebookUser.Sub);
//        }
//        else
//        {
//            return await SignInAsync(user);
//        }
//    }

//    private async Task<FacebookAccessTokenResponse> GetAccessTokenAsync(SigninByFacebookModel model)
//    {
//        // We should create redirect url exactly as we did when requesting authorization code
//        var redirectUrl = $"{host}/oauth/facebook";

//        using var http = new HttpClient();
//        var response = await http.PostAsync(
//            facebookOAuthTokenUrl,
//            new FormUrlEncodedContent(new Dictionary<string, string>
//            {
//                { "grant_type", "authorization_code" },
//                { "code", model.Code },
//                { "redirect_uri", redirectUrl },
//                { "client_id", facebookClientId },
//                { "client_secret", facebookSecret}
//            })
//        );

//        if (response.IsSuccessStatusCode)
//        {
//            return await response.Content.ReadAsJsonAsync<FacebookAccessTokenResponse>();
//        }

//        // Check "redirectUrl". 
//        throw new Exception("Failed to get access token from Facebook");
//    }

//    private async Task<FacebookUser> GetUserInfoAsync(FacebookAccessTokenResponse token)
//    {
//        // Facebook doesn't provide JWT tokens like Google - need to call Graph API
//        using var http = new HttpClient();
//        var userInfoUrl = $"{facebookGraphApiUrl}?fields=id,email,name&access_token={token.AccessToken}";

//        var response = await http.GetAsync(userInfoUrl);

//        if (!response.IsSuccessStatusCode)
//        {
//            throw new Exception("Failed to get user information from Facebook");
//        }

//        var userInfoJson = await response.Content.ReadAsStringAsync();
//        var userInfo = JsonSerializer.Deserialize<FacebookGraphResponse>(userInfoJson);

//        if (userInfo == null)
//        {
//            throw new Exception("Failed to deserialize Facebook user information");
//        }

//        return new FacebookUser()
//        {
//            Email = userInfo.Email ?? "",
//            IsEmailVerified = false, // Don't require email verification
//            GivenName = "", // Keep simple - don't split names
//            FamilyName = "", // Keep simple - don't split names
//            PictureUrl = "", // Remove picture requirement
//            Name = userInfo.Name ?? "Facebook User",
//            Sub = userInfo.Id ?? "",
//        };
//    }

//    private class FacebookAccessTokenResponse
//    {
//        [JsonPropertyName("access_token")]
//        public string AccessToken { get; set; }

//        [JsonPropertyName("token_type")]
//        public string TokenType { get; set; }

//        [JsonPropertyName("expires_in")]
//        public int ExpiresIn { get; set; }
//    }

//    private class FacebookUser
//    {
//        public string Sub { get; set; }
//        public bool IsEmailVerified { get; set; }
//        public string Name { get; set; }
//        public string GivenName { get; set; }
//        public string FamilyName { get; set; }
//        public string Email { get; set; }
//        public string PictureUrl { get; set; }
//    }

//    private class FacebookGraphResponse
//    {
//        [JsonPropertyName("id")]
//        public string Id { get; set; }

//        [JsonPropertyName("email")]
//        public string Email { get; set; }

//        [JsonPropertyName("name")]
//        public string Name { get; set; }
//    }
//}