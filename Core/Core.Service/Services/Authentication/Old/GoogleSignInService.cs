//using Microsoft.Extensions.Configuration;
//using Microsoft.IdentityModel.JsonWebTokens;
//using System.Text.Json.Serialization;
//using VatanAI.Core.Common.Network.Http;
//namespace VatanAI.Core.Service.Authentication;

///// <summary>
///// Service for signing in/up users using Google (OAuth/OpenID)
///// </summary>
//[AutoRegister]
//public class GoogleSignInService(IServiceProvider serviceProvider, IConfiguration configuration) : SignInServiceBase(serviceProvider)
//{
//    readonly IConfiguration configuration = configuration;
//    readonly string googleClientId = configuration["Global:Security:Signin:Google:ClientId"]!;
//    readonly string googleSecret = configuration["Global:Security:Signin:Google:Secret"]!;
//    readonly string host = configuration["Host"]!;

//    public async Task<User> SigninOrSignupAsync(SigninByGoogleModel model)
//    {
//        var token = await GetAccessTokenAsync(model);
//        var googleUser = GetUserInfoAsync(token);
//        User user = await DbContext.Users.SingleOrDefaultAsync(x => x.GoogleUserId == googleUser.Sub);

//        if (user == null)
//        {
//            return await SignUpAsync(
//                isBusinessOwner: model.Business,
//                displayName: googleUser.Name,
//                firstName: googleUser.GivenName,
//                lastName: googleUser.FamilyName,
//                email: googleUser.Email,
//                userPictureUrl: googleUser.PictureUrl,
//                googleUserId: googleUser.Sub);
//        }
//        else
//        {
//            return await SignInAsync(user);
//        }
//    }

//    private async Task<GoogleAccessTokenResponse> GetAccessTokenAsync(SigninByGoogleModel model)
//    {
//        // We should create redirect url exactly as we did when requesting authorization code
//        var redirectUrl = $"{host}/oauth/google";

//        using var http = new HttpClient();
//        var response = await http.PostAsync(
//            "https://oauth2.googleapis.com/token",
//            new FormUrlEncodedContent(new Dictionary<string, string>
//            {
//                { "grant_type", "authorization_code" },
//                { "code", model.Code },
//                { "redirect_uri", redirectUrl },
//                { "client_id", googleClientId },
//                { "client_secret", googleSecret}
//            })
//        );

//        if (response.IsSuccessStatusCode)
//        {
//            return await response.Content.ReadAsJsonAsync<GoogleAccessTokenResponse>();
//        }


//        // Check "redirectUrl". 
//        throw new Exception("Failed to get access token from Google");
//    }

//    private GoogleUser GetUserInfoAsync(GoogleAccessTokenResponse token)
//    {
//        //TODO: Validate the token audience, issuer, signature, etc.
//        var tokenHandler = new JsonWebTokenHandler();
//        var jwtToken = tokenHandler.ReadJsonWebToken(token.IdToken);

//        return new GoogleUser()
//        {
//            Email = jwtToken.GetClaim("email").Value,
//            IsEmailVerified = jwtToken.GetClaim("email_verified").Value == "true",
//            GivenName = jwtToken.GetClaim("given_name").Value,
//            FamilyName = jwtToken.GetClaim("family_name").Value,
//            PictureUrl = jwtToken.GetClaim("picture").Value,
//            Name = jwtToken.GetClaim("name").Value,
//            Sub = jwtToken.GetClaim("sub").Value,
//        };
//    }

//    private class GoogleAccessTokenResponse
//    {
//        [JsonPropertyName("access_token")]
//        public string AccessToken { get; set; }

//        [JsonPropertyName("expires_in")]
//        public int ExpiresIn { get; set; }

//        [JsonPropertyName("refresh_token")]
//        public string RefreshToken { get; set; }

//        [JsonPropertyName("refresh_token_expires_in")]
//        public int RefreshTokenExpiresIn { get; set; }

//        [JsonPropertyName("scope")]
//        public string Scope { get; set; }

//        [JsonPropertyName("id_token")]
//        public string IdToken { get; set; } // JWT
//    }

//    private class GoogleUser
//    {
//        public string Sub { get; set; }
//        public bool IsEmailVerified { get; set; }
//        public string Name { get; set; }
//        public string GivenName { get; set; }
//        public string FamilyName { get; set; }
//        public string Email { get; set; }
//        public string PictureUrl { get; set; }
//    }
//}