
namespace Chat_App
{
    /// <summary>
    /// ui管理器
    /// </summary>
    public class UIManger : IUiManger
    {
        /// <summary>
        /// 显示消息内容
        /// </summary>
        /// <param name="viewModel"></param>
        /// <returns></returns>
        public Task ShowMessage(MessageBoxDialogViewModel viewModel)
        {
            // 返回一个对话框
            return new DialogMessageBox().ShowDialog(viewModel);
        }
    }
}

