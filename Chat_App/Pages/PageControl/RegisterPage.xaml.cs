

using System.Security;
using System.Windows.Controls;

namespace Chat_App
{
    /// <summary>
    /// LoginPage.xaml 的交互逻辑
    /// </summary>
    public partial class RegisterPage : BasePage<RegisterViewModel>, IHavePassword
    {
        public RegisterPage()
        {
            InitializeComponent();
        }

        public RegisterPage(RegisterViewModel specificViewModel) : base(specificViewModel)
        {
            InitializeComponent();
        }

        /// <summary>
        /// 读取PassordBox中的SecurePassword属性
        /// </summary>
        public SecureString SecurePassword => PasswordText.SecurePassword;
    }
}
