
using System.Windows;


namespace Chat_App
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class DialogWindow : Window
    {
        #region Private Members

        /// <summary>
        ///  对话框视图模型
        /// </summary>
        private DialogWindowViewModel _viewModel;

        #endregion

        #region Public Properties

        /// <summary>
        ///  对话框视图模型属性
        /// </summary>
        public DialogWindowViewModel ViewModel
        {
            get => _viewModel;
            set
            {
                // 设置值
                _viewModel = value;

                // 设置数据上下文
                DataContext = _viewModel;
            }
        }

        #endregion

        #region Contructor

        public DialogWindow()
        {
            InitializeComponent();
        }

        #endregion
    }
}