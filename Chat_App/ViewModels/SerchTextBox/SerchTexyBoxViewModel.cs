
using System.Windows.Input;

namespace Chat_App
{
    /// <summary>
    ///  搜索框的视图模型
    /// </summary>
    public class SerchTexyBoxViewModel : BaseViewModel
    {
        #region Public Properties

        /// <summary>
        /// 当前默认的文本
        /// </summary>
        public string? CurrentDefaultTextt { get; set; }

        /// <summary>
        /// 输入的搜索文本
        /// </summary>
        public string? SerchInPutText { get; set; }

        /// <summary>
        /// 搜索按钮的文本
        /// </summary>
        public string SerchButtonContent { get; set; }

        #endregion

        #region Public Commands

        /// <summary>
        /// 搜索命令
        /// </summary>
        public ICommand SerchCommand { get; set; }

        #endregion

        #region Constructor

        public SerchTexyBoxViewModel()
        {
            SerchCommand = new RelayCommand(Serch);
        }
        
        #endregion

        private void Serch()
        {
            if (string.IsNullOrEmpty(SerchInPutText))
                return;

            CurrentDefaultTextt = SerchInPutText;
        }
    }
}
