

using System.Windows.Input;

namespace Chat_App
{
    /// <summary>
    ///  chat设计页面视图模型
    /// </summary>
    public class ChatSettingViewModel : BaseViewModel
    {
        #region Public Properties

        /// <summary>
        ///  打开chat设计页面
        /// </summary>
        public ICommand OpenCommand { get; set; }


        /// <summary>
        /// 关闭chat设计页面
        /// </summary>
        public ICommand CloseCommand { get; set; }

        #endregion

        #region Constructor
        public ChatSettingViewModel()
        {
            OpenCommand = new RelayCommand(Open);

            CloseCommand = new RelayCommand(Close);
        }

        #endregion

        #region Command Methods
        private void Open()
        {
            ServiceProvider.Application.ChatSettingMenuVisible = true;
        }

        private void Close()
        {
            ServiceProvider.Application.ChatSettingMenuVisible = false;
        }


        #endregion
    }
}
