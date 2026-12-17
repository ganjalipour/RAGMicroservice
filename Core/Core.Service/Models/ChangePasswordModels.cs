namespace VatanAI.Core.Service.Models;

public class ChangePasswordModel
{
    public string CurrentPassword { get; set; }
    public string NewPassword { get; set; }
}

public class ForgetPasswordModel
{
    public string Otp { get; set; }
    public string NewPassword { get; set; }
}

