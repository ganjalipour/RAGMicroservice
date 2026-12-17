using System.ComponentModel.DataAnnotations;
namespace VatanAI.Integration.Bale.Common.Service.Models;

public class BusinessBotSetupModel
{
    [Required]
    //[Length(40, 60)]
    //[RegularExpression(@"^\d{5,20}:[A-Za-z0-9_-]{30,80}$")]
    public string Token { get; set; }
}

public class BusinessBotUpdateTokenModel
{
    [Required]
    //[Length(40, 60)]
    //[RegularExpression(@"^\d{5,20}:[A-Za-z0-9_-]{30,80}$")]
    public string Token { get; set; }
}
