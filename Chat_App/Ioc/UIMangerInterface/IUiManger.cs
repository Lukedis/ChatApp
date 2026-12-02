

namespace Chat_App
{
    /// <summary>
    /// 用户界面的管理器
    /// </summary>
    public interface IUiManger
    {
        /// <summary>
        /// 显示一个消息
        /// </summary>
        /// <param name="viewModel"></param>
        /// <returns></returns>
        Task ShowMessage(MessageBoxDialogViewModel viewModel);
    }
}
