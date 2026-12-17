namespace Integration.Bale.PublicApi.Dto;

public class BusinessConfigurationDto
{
    public string BusinessBotToken { get; set; }
    public bool IsStarted { get; set; }
    //public DateTime? StatusChangedAt { get; set; }
}


public class BusinessBotInfoDto
{
    public string? BotUserName { get; set; }
}
