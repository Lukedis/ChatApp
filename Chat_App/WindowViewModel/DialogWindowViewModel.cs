
using System.Windows;
using System.Windows.Controls;

namespace Chat_App
{
    /// <summary>
    ///  对话框视图模型，继承主窗口
    /// </summary>
    public class DialogWindowViewModel : WindowViewModel
    {
        #region Public Properties

        /// <summary>
        /// 对话框标题
        /// </summary>
        public string Title { get; set; }

        /// <summary>
        /// 对话框的内容
        /// </summary>
        public Control Content { get; set; }

        #endregion

        #region Constructor

        public DialogWindowViewModel(Window window) : base(window) 
        {
            // 设置窗体的属性
            WindowMinimuHeight = 100;
            WindowMinimuWidth = 250;
            TitleHeight = 30;
        } 

        #endregion
    }
}
