using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;

namespace Chat_App;

/// <summary>
///  基础对话框用户控件
/// </summary>
public class BaseDialogUserControl : UserControl
{
    #region Private Members
    
    /// <summary>
    /// 注入一个对话框窗体元素
    /// </summary>
    private DialogWindow _dialogWindow;
    
    #endregion

    #region Public Properties

    /// <summary>
    /// 对话框的最小宽度
    /// </summary>
    public int WindowMinmumWidth { get; set; } = 250;

    /// <summary>
    ///  对话框的最小高度
    /// </summary>
    public int WindowMinmumHeight { get; set; } = 120;

    /// <summary>
    /// 对话框标题栏高度
    /// </summary>
    public int WindowTitleHeight { get; set; } = 30;

    /// <summary>
    /// 对话框的标题
    /// </summary>
    public string Title { get; set; }

    #endregion

    #region Public Commands

    /// <summary>
    /// 关闭对话框
    /// </summary>
    public ICommand CloseCommand { get; private set; }

    #endregion

    #region Constructor

    public BaseDialogUserControl()
    {
        // 创建对话框窗体
        _dialogWindow = new DialogWindow();

        // 设置对话框的视图模型并设置DataContent
        _dialogWindow.ViewModel = new DialogWindowViewModel(_dialogWindow);

        // 创建命令
        CloseCommand = new RelayCommand(() => _dialogWindow.Close());
    }

    #endregion

    #region Public Dialog Show Method

    /// <summary>
    /// 显示对话框
    /// </summary>
    /// <param name="viewModel"></param>
    /// <returns></returns>
    public Task ShowDialog<T>(T viewModel)
        where T : BaseDialogViewModel
    {
        // 创建一个任务
        var tac = new TaskCompletionSource<bool>();

        // 在UI线程中执行
        Application.Current.Dispatcher.Invoke(() =>
        {
            try
            {
                // 设置对话框的相关属性
                _dialogWindow.ViewModel.WindowMinimuWidth = WindowMinmumWidth;
                _dialogWindow.ViewModel.WindowMinimuHeight = WindowMinmumHeight;
                _dialogWindow.ViewModel.TitleHeight = WindowTitleHeight;
                _dialogWindow.ViewModel.Title = viewModel.Title ?? Title;
                _dialogWindow.ViewModel.Content = this;

                // 设置数据上下文
                DataContext = viewModel;

                // 设置对话框的位置
                _dialogWindow.Owner = Application.Current.MainWindow;
                _dialogWindow.WindowStartupLocation = WindowStartupLocation.CenterOwner;


                // 显示一个窗体
                _dialogWindow.ShowDialog();
            }

            finally
            {
                // 设置任务的结果
                tac.TrySetResult(true);
            }
        });
        
        // 返回任务
        return tac.Task;
    }

    #endregion
}