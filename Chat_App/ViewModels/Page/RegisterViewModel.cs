

using System.Windows;
using System.Windows.Input;

namespace Chat_App
{
    public class RegisterViewModel : BaseViewModel
    {
        #region Public Properties

        /// <summary>
        ///  邮箱
        /// </summary>
        public string? Email { get; set; }

        /// <summary>
        ///  标志，登录是否正在运行
        /// </summary>
        public bool RegisterIsRuning { get; set; }

        /// <summary>
        /// 正在登录时是否启用其他控件
        /// </summary>
        public bool IsEnabledConstrol { get; set; } = true;

        #endregion

        #region Commands

        /// <summary>
        ///  登录页面的命令
        /// </summary>
        public ICommand LoginPageCommand { set; get; }

        /// <summary>
        /// 注册命令
        /// </summary>
        public ICommand RegisterCommand { set; get; }

        #endregion

        #region Constructor

        public RegisterViewModel()
        {
            RegisterCommand = new RelayParameterizedCommand(async (parameter) => await RegisterAsync(parameter));
            LoginPageCommand = new RelayCommand(async () => await LoginPageAsync());
        }

        #endregion

        #region Command Methods

        /// <summary>
        /// 异步登录方法
        /// </summary>
        /// <param name="parameter">从Page的实例中传入的安全字符串</param>
        /// <returns></returns>       
        public async Task RegisterAsync(object parameter)
        {
            // 禁用控件
            IsEnabledConstrol = false;

            // 只有当LoginIsRuning = false，才执行后面的lamba表达式
            await RuncommandAsync(() => this.RegisterIsRuning, async () =>
            {
                
                // 模拟异步操作（例如服务器验证）
                await Task.Delay(3000);

                // 提示用户注册成功
                await ServiceProvider.UIManger.ShowMessage(new MessageBoxDialogViewModel
                {
                    Title = "Register",
                    Message = "Registration Successful",
                    OkText = "OK",
                });

                // 完成注册返回登录页面
                // 有bug按下Enter键应该触发去注册页面而不是chatpage
                ServiceProvider.GetService<ApplicationViewModel>().GoToPage(ApplicationPage.Login);
            });

            // 完成后启用控件
            IsEnabledConstrol = true;
        }

        /// <summary>
        /// 引导客户去登录页面
        /// </summary>
        /// <returns></returns>
        /// <exception cref="NotImplementedException"></exception>
        private async Task LoginPageAsync()
        {
            // TODO：去登录页面
            ServiceProvider.GetService<ApplicationViewModel>().GoToPage(ApplicationPage.Login);

            await Task.Delay(1);
        }

        #endregion
    }
}
