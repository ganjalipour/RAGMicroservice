namespace VatanAI.Integration.Bale.AdminBot.Common;

using Microsoft.AspNetCore.Mvc.Filters;
using VatanAI.Shared.Common.VatanAIApplication.Enums.Core;

[AutoRegister(Lifetime = ServiceLifetime.Singleton)]
public class AdminBotUserList
{
    public ICollection<AdminBotUser> All { get; set; }

    public AdminBotUserList()
    {
        All = new List<AdminBotUser>()
        {
            // مهرداد
            new()
            {
                MobileNumber = "989171789847",
                RoleCode = RoleCode.SystemAdministrator,
            },

            // ابی
            new()
            {
                MobileNumber = "989120722601",
                RoleCode = RoleCode.SystemAdministrator,
            },
        };

    }

    public AdminBotUser Find(string mobileNumber)
    {
        return All.SingleOrDefault(x => x.MobileNumber == mobileNumber);
    }
}

public class AdminBotUser
{
    public string MobileNumber { get; set; }
    public RoleCode RoleCode { get; set; }
}