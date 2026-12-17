namespace Integration.Bale.PublicApi.Controllers.user;

using Dot0.TelegramBot.ClientFactory;
using Integration.Bale.PublicApi.Dto;
using Telegram.Bot;
using VatanAI.Integration.Bale.Common.Service;
using VatanAI.Integration.Bale.Common.Service.Models;
using VatanAI.Shared.Common.VatanAIApplication.Mvc;

[ApiController]
[Route("integrations/bale/api/user/businessbot")]
public class BusinessBotController(
    BusinessConfigurationService businessConfigurationService,
    ITelegramBotClientFactory botClientFactory,
    ILogger<BusinessBotController> logger)
    : AppControllerBase
{
    [HttpGet("config")]
    public async Task<BusinessConfigurationDto?> GetBusinessConfigurationAsync()
    {
        var result = await businessConfigurationService.GetBusinessConfigurationAsync(BusinessMember.BusinessId);
        return result != null ? Mapper.Map<BusinessConfigurationDto>(result) : null;
    }

    [HttpGet("info")]
    public async Task<BusinessBotInfoDto?> GetBusinessBotInfoAsync()
    {
        var config = await businessConfigurationService.GetBusinessConfigurationAsync(BusinessMember.BusinessId);
        var businessBot = botClientFactory.CreateBotClient(config.BotToken);
        var me = await businessBot.GetMe();
        return new() { BotUserName = me.Username };
    }

    [HttpPost("setup")]
    public async Task SetupAsync(BusinessBotSetupModel model)
    {
        await businessConfigurationService.SetupBusinessBotAsync(BusinessMember.BusinessId, model);
    }

    [HttpPost("start")]
    public async Task EnableBusinessBotAsync()
    {
        await businessConfigurationService.StartBusinessBotAsync(BusinessMember.BusinessId);
    }

    [HttpPost("stop")]
    public async Task DisableBusinessBotAsync()
    {
        await businessConfigurationService.StopBusinessBotAsync(BusinessMember.BusinessId);
    }

    [HttpPut("token")]
    public async Task UpdateTokenAsync(BusinessBotUpdateTokenModel model)
    {
        await businessConfigurationService.UpdateTokenAsync(BusinessMember.BusinessId, model.Token);
    }
}