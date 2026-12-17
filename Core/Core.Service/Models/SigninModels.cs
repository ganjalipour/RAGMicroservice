namespace VatanAI.Core.Service.Models;

public class SigninByBaleModel
{
    public long BaleUserId { get; set; }

    public bool Token { get; set; }
}

public class SigninByGoogleModel
{
    public string Code { get; set; }

    public bool Business { get; set; }
}

public class SigninByLinkedinModel
{
    public string Code { get; set; }

    public bool Business { get; set; }
}

public class SigninByFacebookModel
{
    public string Code { get; set; }

    public bool Business { get; set; }
}


public class ChangeUsernameModel
{
    [MinLength(6)]
    [MaxLength(20)]
    [RegularExpression(@"^[a-zA-Z0-9]+$")]
    public string NewUsername { get; set; }
}
