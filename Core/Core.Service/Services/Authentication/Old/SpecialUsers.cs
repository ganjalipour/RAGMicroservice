//namespace VatanAI.Core.Service.Authentication;

///// <summary>  
///// Handling special users with predefined roles and settings.
///// This is temporary and will be deleted after all special users are assigned their roles.
///// </summary>
//public class SpecialUsers
//{
//    const string mehrdadEmail = "mehrta.cs@gmail.com";
//    const string mehdiEmail = "mehdi.byt@gmail.com";
//    const string nnEmail = "negarnavaei75@gmail.com";

//    public static void SetRoles(User user)
//    {
//        var userEmail = user.Email?.Trim().ToLower();

//        //switch (userEmail)
//        //{
//        //    case mehrdadEmail:
//        //    case mehdiEmail:
//        //        user.RoleCodes.Clear(); // Clear business owner role if exists
//        //        user.RoleCodes.Add(ApplicationRoles.SystemAdministrator.Code);
//        //        break;
//        //    case nnEmail:
//        //        user.RoleCodes.Add(ApplicationRoles.SystemReportViewer.Code);
//        //        //user.TelegramBotChatId = 672288746;
//        //        //user.TelegramUserName = "negneg_98";
//        //        break;
//        //}

//    }
//}