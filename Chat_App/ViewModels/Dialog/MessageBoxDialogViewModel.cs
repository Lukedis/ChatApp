

namespace Chat_App
{
    /// <summary>
    /// 对话框的视图模型
    /// </summary>
    public class MessageBoxDialogViewModel : BaseDialogViewModel
    {
        /// <summary>
        /// 对话框的消息
        /// </summary>
        public string? Message { get; set;  }

        /// <summary>
        /// 确认按钮的文本
        /// </summary>
        public string? OkText { get; set; } = "Ok";
    }
}
