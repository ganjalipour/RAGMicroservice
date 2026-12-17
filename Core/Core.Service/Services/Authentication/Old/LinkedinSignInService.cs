//using Microsoft.Extensions.Configuration;
//using Microsoft.IdentityModel.JsonWebTokens;
//using System.Text.Json.Serialization;
//using VatanAI.Core.Common.Network.Http;
//namespace VatanAI.Core.Service.Authentication;

///// <summary>
///// Service for signing in/up users using Linkedin (OAuth/OpenID)
///// </summary>
//[AutoRegister]
//public class LinkedinSignInService(IServiceProvider serviceProvider, IConfiguration configuration) : SignInServiceBase(serviceProvider)
//{
//    readonly IConfiguration configuration = configuration;
//    readonly string linkedInClientId = configuration["Security:Signin:LinkedIn:ClientId"]!;
//    readonly string linkedInSecret = configuration["Security:Signin:LinkedIn:Secret"]!;
//    readonly string host = configuration["Host"]!;

//    public async Task<User> SigninOrSignupAsync(SigninByLinkedinModel model)
//    {
//        var token = await GetAccessTokenAsync(model.Code, model);
//        var linkedinUser = await GetUserInfoAsync(token);
//        User user = await DbContext.Users.SingleOrDefaultAsync(x => x.LinkedinUserId == linkedinUser.Sub);

//        if (user == null)
//        {
//            return await SignUpAsync(
//                isBusinessOwner: model.Business,
//                displayName: linkedinUser.Name,
//                firstName: linkedinUser.GivenName,
//                lastName: linkedinUser.FamilyName,
//                email: linkedinUser.Email,
//                userPictureUrl: linkedinUser.PictureUrl,
//                linkedinUserId: linkedinUser.Sub);
//        }
//        else
//        {
//            return await SignInAsync(user);
//        }
//    }

//    private async Task<LinkedinAccessTokenResponse> GetAccessTokenAsync(string authorizationCode, SigninByLinkedinModel model)
//    {
//        // We should create redirect url exactly as we did when requesting authorization code
//        var redirectUrl = $"{host}/oauth/linkedin?business={model.Business.ToString().ToLower()}";

//        using var http = new HttpClient();
//        var response = await http.PostAsync(
//            "https://www.linkedin.com/oauth/v2/accessToken",
//            new FormUrlEncodedContent(new Dictionary<string, string>
//            {
//                { "grant_type", "authorization_code" },
//                { "code", authorizationCode },
//                { "redirect_uri", redirectUrl },
//                { "client_id", linkedInClientId },
//                { "client_secret", linkedInSecret }
//            })
//        );

//        if (response.IsSuccessStatusCode)
//        {
//            return await response.Content.ReadAsJsonAsync<LinkedinAccessTokenResponse>();
//        }

//        // Check "redirectUrl". 
//        throw new Exception("Failed to get access token from Linkedin");
//    }

//    private async Task<LinkedinUser> GetUserInfoAsync(LinkedinAccessTokenResponse token)
//    {
//        //TODO: Validate the token audience, issuer, signature, etc.
//        var tokenHandler = new JsonWebTokenHandler();
//        var jwtToken = tokenHandler.ReadJsonWebToken(token.IdToken);

//        return new LinkedinUser()
//        {
//            Email = jwtToken.GetClaim("email").Value,
//            IsEmailVerified = jwtToken.GetClaim("email_verified").Value == "true",
//            GivenName = jwtToken.GetClaim("given_name").Value,
//            FamilyName = jwtToken.GetClaim("family_name").Value,
//            PictureUrl = jwtToken.GetClaim("picture").Value,
//            Name = jwtToken.GetClaim("name").Value,
//            Sub = jwtToken.GetClaim("sub").Value,
//            Locale = jwtToken.GetClaim("locale").Value,
//        };
//    }

//    private class LinkedinAccessTokenResponse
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

//    private class LinkedinUser
//    {
//        public string Sub { get; set; }
//        public bool IsEmailVerified { get; set; }
//        public string Name { get; set; }
//        public string Locale { get; set; }
//        public string GivenName { get; set; }
//        public string FamilyName { get; set; }
//        public string Email { get; set; }
//        public string PictureUrl { get; set; }
//    }
//}