

using System.Windows;
using System.Windows.Input;
using System.Xml.Linq;

namespace Chat_App
{
    public class LoginViewModel : BaseViewModel
    {
        #region Public Properties

        /// <summary>
        ///  邮箱
        /// </summary>
        public string? Email { get; set; }

        /// <summary>
        ///  标志位，登录是否正在运行
        /// </summary>
        public bool LoginIsRuning { get; set; }

        /// <summary>
        /// 正在登录时是否启用其他控件
        /// </summary>
        public bool IsEnabledConstrol { get; set; } = true;

        #endregion

        #region Commands

        /// <summary>
        ///  登录的命令
        /// </summary>
        public ICommand LoginCommand { set; get; }

        /// <summary>
        /// 注册命令
        /// </summary>
        public ICommand RegisterCommand { set; get; }

        #endregion

        #region Constructor

        // 默认构造函数
        public LoginViewModel()
        {
            LoginCommand = new RelayParameterizedCommand(async (parameter) => await LoginAsync(parameter));
            RegisterCommand = new RelayCommand(async () => await RegisterAsync());

            ServiceProvider.Setting.Name = new TextEntryViewModel { Label = "Name", OriginalText = $"Sova {DateTime.UtcNow}", };

            ServiceProvider.Setting.UserName = new TextEntryViewModel { Label = "UserName", OriginalText = "Sova lILI", };

            ServiceProvider.Setting.Email = new TextEntryViewModel { Label = "Email", OriginalText = "qeweq@qq.com", };

            ServiceProvider.Setting.PassWord = new PasswordEntryViewModel { Label = "Password", FackPassword = "********", };

        }

        #endregion

        #region Command Methods

        /// <summary>
        /// 异步登录方法
        /// </summary>
        /// <param name="parameter">从Page的实例中传入的安全字符串</param>
        /// <returns></returns>       
        public async Task LoginAsync(object parameter)
        {
            // 禁用控件
            IsEnabledConstrol = false;

            // 只有当LoginIsRuning = false，才执行后面的lamba表达式
            await RuncommandAsync(() => this.LoginIsRuning, async () =>
            {
                // 模拟异步操作（例如服务器验证）
                await Task.Delay(1000);

                // TODO:切换到聊天页面
                ServiceProvider.GetService<ApplicationViewModel>().GoToPage(ApplicationPage.Chat);

                // 获取邮箱和密码
                //var email = this.Email;
                //var password = (parameter as IHavePassword).SecurePassword.UnSercure();
                

            });

            // 完成后启用控件
            IsEnabledConstrol = true;
        }

        /// <summary>
        /// 引导客户去注册页面
        /// </summary>
        /// <returns></returns>
        /// <exception cref="NotImplementedException"></exception>
        private async Task RegisterAsync()
        {
            // TODO：去注册页面
            ServiceProvider.GetService<ApplicationViewModel>().GoToPage(ApplicationPage.Register);

            await Task.Delay(1);
        }

        #endregion
    }
}
