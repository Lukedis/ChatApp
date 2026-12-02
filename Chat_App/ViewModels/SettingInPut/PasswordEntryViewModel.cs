
using System.Security;
using System.Windows.Input;

namespace Chat_App
{
    /// <summary>
    /// 设置页面的视图模型
    /// </summary>
    public class PasswordEntryViewModel : BaseViewModel
    {
        #region Public Properties

        /// <summary>
        /// 标签
        /// </summary>
        public string? Label { get; set; }

        /// <summary>
        /// 虚拟密码
        /// </summary>
        public string? FackPassword { get; set; }

        /// <summary>
        /// 原始密码
        /// </summary>
        public SecureString? CurrentPassword { get; set; }

        /// <summary>
        /// 编辑的密码
        /// </summary>
        public SecureString? NewPassword { get; set; }

        /// <summary>
        /// 确认密码
        /// </summary>
        public SecureString? ConfirmPassword { get; set; }

        /// <summary>
        /// 当前的模式
        /// True:编辑模式
        /// False:不是编辑模式
        /// </summary>
        public bool Editing { get; set; }

        /// <summary>
        /// 当前密码的提示文本
        /// </summary>
        public string CurrentPasswordHidenText { get; set; }

        /// <summary>
        /// 新密码的提示文本
        /// </summary>
        public string NewPasswordHidenText { get; set; }

        /// <summary>
        /// 确认密码的提示文本
        /// </summary>
        public string ConfirmPasswordHidenText { get; set; }

        #endregion

        #region Public Command

        /// <summary>
        /// 编辑命令
        /// </summary>
        public ICommand EditCommand { get; set; }

        /// <summary>
        /// 取消命令
        /// </summary>
        public ICommand CancelCommand { get; set; }

        /// <summary>
        /// 保存命令
        /// </summary>
        public ICommand SaveCommand { get; set; }

        #endregion

        #region Constructor

        public PasswordEntryViewModel()
        {
            EditCommand = new RelayCommand(Edit);
            CancelCommand = new RelayCommand(Cancel);
            SaveCommand = new RelayCommand(Save);

            CurrentPasswordHidenText = "Current Password";
            NewPasswordHidenText = "New Password";
            ConfirmPasswordHidenText = "Confrim Password";
        }

        #endregion

        #region Command Methods

        /// <summary>
        /// 编辑
        /// </summary>
        public void Edit()
        {
            // 清理密码
            NewPassword = new SecureString();
            ConfirmPassword = new SecureString();

            Editing = true;
        }

        /// <summary>
        /// 取消
        /// </summary>
        public void Cancel()
        {
            // 编辑的文本等于原始的文本
            //EditedPassword = OriginalPassword;

            Editing = false;
        }
        /// <summary>
        /// 保存
        /// </summary>
        public void Save()
        {

            // 检查密码是否为空
            if (CurrentPassword == null || CurrentPassword.Length == 0)
            {
                ServiceProvider.UIManger.ShowMessage(new MessageBoxDialogViewModel
                {
                    Title = "Empty Password",
                    Message = "Please enter your current password."
                });
                return;
            }

            // 保存的密码,测试
            // 一般从服务器获取
            var storedPassword = "password";

            // 服务器保存的密码与原始密码不一致
            if (storedPassword != CurrentPassword?.SercureStringConverterToString())
            {
                ServiceProvider.UIManger.ShowMessage(new MessageBoxDialogViewModel
                {
                    Title = "Wrong Password",
                    Message = "The Current Password is invalid"
                });

                return;
            }

            // 用户输入的密码与确认的密码
            if (NewPassword?.SercureStringConverterToString() != ConfirmPassword?.SercureStringConverterToString())
            {
                ServiceProvider.UIManger.ShowMessage(new MessageBoxDialogViewModel
                {
                    Title = "Password Inconsistent",
                    Message = "The current password does not match the confirmed password.",
                });

                return;
            }

            // 设置当前的密码
            CurrentPassword = new SecureString();
            foreach (var password in NewPassword.SercureStringConverterToString().ToCharArray())
            {
                CurrentPassword.AppendChar(password);
            }

            // 测试获得密码
            //var testCurrentPassword = CurrentPassword.UnSercure();
            //var testNewPassword = NewPassword.UnSercure();
            //var testConfirmPassword = ConfirmPassword.UnSercure();

            Editing = false;
        }

        #endregion
    }
}
