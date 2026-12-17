namespace VatanAI.Integration.Bale.Common.Service;

using VatanAI.Integration.Bale.Common.Entities;

[AutoRegister]
public class AdminBotChatService : BaleServiceBase<AdminBotChat>
{
    private readonly AdminBotChatCache cache;

    public AdminBotChatService(IServiceProvider serviceProvider, AdminBotChatCache cache) : base(serviceProvider)
    {
        this.cache = cache;
    }

    public async Task<IEnumerable<AdminBotChat>> GetAllChatsAsync()
    {
        if (!cache.UpdatedAt.HasValue)
        {
            cache.Entries = await DbContext.AdminBotChats.ToListAsync();
        }

        return cache.Entries;
    }

    public void AddAdminBotChatToCache(AdminBotChat adminBotChat)
    {
        cache.Entries.Add(adminBotChat);
    }
}

