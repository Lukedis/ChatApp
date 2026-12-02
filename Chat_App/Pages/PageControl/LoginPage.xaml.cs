

using System.Security;
using System.Windows.Controls;

namespace Chat_App
{
    /// <summary>
    /// LoginPage.xaml 的交互逻辑
    /// </summary>
    public partial class LoginPage : BasePage<LoginViewModel>, IHavePassword
    {
        public LoginPage()
        {
            InitializeComponent();
        }

        public LoginPage(LoginViewModel specificViewModel) : base(specificViewModel)
        {
            InitializeComponent();
        }

        /// <summary>
        /// 读取PassordBox中的SecurePassword属性
        /// </summary>
        public SecureString SecurePassword => PasswordText.SecurePassword;
    }
}
