

using System.Diagnostics;
using System.Globalization;

using System.Windows.Data;

namespace Chat_App
{
    /// <summary>
    /// 应用程序帮助类
    /// </summary>
    public static class ApplicationPageHelpers
    {
        public static BasePage ToBasePage(this ApplicationPage page, object ViewModel = null)
        {
            switch (page)
            {
                case ApplicationPage.Login:
                    return new LoginPage(ViewModel as LoginViewModel);

                case ApplicationPage.Chat:
                    return new ChatPage(ViewModel as ChatMessagelistViewModel);

                case ApplicationPage.Register:
                    return new RegisterPage(ViewModel as RegisterViewModel);

                default:
                    Debugger.Break();
                    return null;
            }
        }

        /// <summary>
        /// 转到应用程序页面
        /// </summary>
        /// <param name="page"></param>
        /// <returns></returns>
        public static ApplicationPage ToApplicationPage(this BasePage page)
        {
            if (page is ChatPage)
                return ApplicationPage.Chat;

            if (page is LoginPage)
                return ApplicationPage.Login;

            if (page is RegisterPage)
                return ApplicationPage.Register;

            return default(ApplicationPage);
        }
    }
}
