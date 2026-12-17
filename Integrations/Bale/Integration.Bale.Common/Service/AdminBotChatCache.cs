namespace VatanAI.Integration.Bale.Common.Service;

using VatanAI.Integration.Bale.Common.Entities;

[AutoRegister(Lifetime = ServiceLifetime.Singleton)]
public class AdminBotChatCache
{
    public DateTime? UpdatedAt { get; set; }
    public List<AdminBotChat> Entries { get; set; } = new();
}

