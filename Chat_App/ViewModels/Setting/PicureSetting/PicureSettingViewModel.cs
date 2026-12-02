
using System.Windows.Input;

namespace Chat_App
{
    public class PicureSettingViewModel : BaseViewModel
    {
        #region Public Properties
        public ICommand CloseCommand { get; set; }

        public ICommand OpenCommand { get; set; }

        #endregion

        #region Constructor
        public PicureSettingViewModel()
        {
            CloseCommand = new RelayCommand(Close);

            OpenCommand = new RelayCommand(Open);
        }

        #endregion

        #region Command Methods
        private void Close()
        {
            ServiceProvider.Application.PicureSettingMenuVisible = false;
        }

        private void Open()
        {
            ServiceProvider.Application.PicureSettingMenuVisible = true;
        }

        #endregion
    }
}
