
using System.Windows.Input;

namespace Chat_App
{
    public class UserSettingViewModel
    {
        #region Public Properties

        /// <summary>
        /// 搜索文本框
        /// </summary>
        public SerchTexyBoxViewModel serchTexyBox {  get; set; }

        /// <summary>
        /// 手机模型
        /// </summary>
        public CardViewModel cardViewModel { get; set; }

        #endregion


        #region Public Commands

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
        
        public UserSettingViewModel()
        {
            OpenCommand = new RelayCommand(Open);

            CloseCommand = new RelayCommand(Close);

            serchTexyBox = new SerchTexyBoxViewModel { CurrentDefaultTextt = "SerchUser", SerchButtonContent = "Serch", SerchInPutText = "" };
            cardViewModel = new CardViewModel { PhoneIcon = "🐱", PhoneBrand = "MiMi" };
        }

        #endregion

        #region Command Methods
        private void Open()
        {
            ServiceProvider.Application.UserSettingMenuVisible = true;
        }

        private void Close()
        {
            ServiceProvider.Application.UserSettingMenuVisible = false;
        }


        #endregion
    }
}
