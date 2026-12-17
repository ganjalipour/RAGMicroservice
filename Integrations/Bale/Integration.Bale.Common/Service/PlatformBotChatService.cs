namespace VatanAI.Integration.Bale.Common.Service;

using VatanAI.Integration.Bale.Common.Entities;

[AutoRegister]
public class PlatformBotChatService : BaleServiceBase<PlatformBotChat>
{
    public PlatformBotChatService(IServiceProvider serviceProvider) : base(serviceProvider)
    {
    }
}

