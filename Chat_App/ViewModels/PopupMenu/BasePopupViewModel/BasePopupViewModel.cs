using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;

namespace Chat_App
{
    /// <summary>
    /// 所以弹出菜单的试图模型
    /// </summary>
    public class BasePopupViewModel : BaseViewModel
    {
        #region Public Properties

        /// <summary>
        /// 附件菜单的背景颜色
        /// </summary>
        public string BubbleBackground { get; set; }

        /// <summary>
        /// 附件菜单的水平对齐方向
        /// </summary>
        public HorizontalAlignment ArrowAlignment { get; set; }

        /// <summary>
        /// 菜单的内容
        /// </summary>
        public BaseViewModel Content { get; set; }

        /// <summary>
        /// 打开消息
        /// </summary>
        public ICommand OpenMessage { get; set; }

        #endregion

        #region Constoructor

        public BasePopupViewModel()
        {
            BubbleBackground = "FFFFFF";
            ArrowAlignment = HorizontalAlignment.Left;

            OpenMessage = new RelayCommand(() =>
            {
                MessageBox.Show("hello word");
            });
        }

        #endregion
    }
}
