namespace VatanAI.Core.Service.Models;

public class SignUpDto
{
    [Required]
    public string NationalCode { get; set; }

    [Required]
    public string MobileNumber { get; set; }

    [Required]
    public string Password { get; set; }

    //[Required]
    public string CaptchaValue { get; set; }
}

public class SignUpResult
{
    public Guid Token { get; set; }

    public SignUpResult()
    {
    }

    public SignUpResult(Guid token)
    {
        Token = token;
    }
}