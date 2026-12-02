
using System.Windows.Input;

namespace Chat_App
{
    public class SettingViewModel : BaseViewModel
    {
        #region Public Properties

        public TextEntryViewModel Name { get; set; }

        public TextEntryViewModel UserName { get; set; }

        public TextEntryViewModel Email { get; set; }

        public PasswordEntryViewModel PassWord { get; set; }

        public string LogOutText { get; set; } = "LogOut";

        #endregion

        #region Public Command
        public ICommand CloseCommand { get; set; }

        public ICommand OpenCommand { get; set; }

        public ICommand LogOut { get; set; }

        #endregion

        #region Constructor
        public SettingViewModel()
        {
            CloseCommand = new RelayCommand(Close);

            OpenCommand = new RelayCommand(Open);

            LogOut = new RelayCommand(Logout);
        }

        #endregion

        #region Command Methods
        private void Close()
        {
            ServiceProvider.Application.SettingsMenuVisible = false;
        }

        private void Open()
        {
            ServiceProvider.Application.SettingsMenuVisible = true;
        }

        private void Logout()
        {
            Task.Run(() =>
            {
                Name = null;
                UserName = null;
                PassWord = null;
                Email = null;
            });

            ServiceProvider.Application.SettingsMenuVisible = false;

            ServiceProvider.Application.GoToPage(ApplicationPage.Login);
        }

        #endregion
    }
}
