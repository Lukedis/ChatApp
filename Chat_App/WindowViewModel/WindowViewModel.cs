


using System.Windows;
using System.Windows.Input;

namespace Chat_App
{
    /// <summary>
    /// MainWindow视图模型
    /// </summary>
    public class WindowViewModel : BaseViewModel
    {
        #region Private Members

        private Window _Window;
        private int _OutMarginSize = 10;
        private int _WindowRadius = 10;


        #endregion

        #region Public Properties

        /// <summary>
        /// 边框的调整大小,就是窗口可以拖动的范围
        /// </summary>
        public int ResizeBorder { get; set; } = 6;

        /// <summary>
        /// 外边距的大小
        /// </summary>
        public int OutMarginSize
        {
            get
            {
                return _Window.WindowState == WindowState.Maximized ? 0 : _OutMarginSize;
            }
            set
            {
                _OutMarginSize = value;
            }
        }

        /// <summary>
        /// 窗口的半径
        /// </summary>
        public int WindowRadius
        {
            get
            {
                return _Window.WindowState == WindowState.Maximized ? 0 : _WindowRadius;
            }
            set
            {
                _WindowRadius = value;
            }
        }

        /// <summary>
        /// 边框的厚度
        /// </summary>
        public Thickness ResizeBorderThickness { get { return new Thickness(ResizeBorder + OutMarginSize); } }
        /// <summary>
        /// 外边距厚度
        /// </summary>
        public Thickness OutMarginSizeThickness { get { return new Thickness(OutMarginSize); } }

        /// <summary>
        /// 窗口的圆角半径
        /// </summary>
        public CornerRadius WindowCornerRadius { get { return new CornerRadius(WindowRadius); } }
        /// <summary>
        /// 标题栏的高度
        /// </summary>
        public int TitleHeight { get; set; } = 42;
        /// <summary>
        /// 网格类型标题栏高度
        /// </summary>
        public GridLength TitleHeightGridLength { get { return new GridLength(TitleHeight + ResizeBorder); } }

        /// <summary>
        /// 窗口的最小宽度
        /// </summary>
        public double WindowMinimuWidth { get; set; } = 400;

        /// <summary>
        /// 窗口的最小高度
        /// </summary>
        public double WindowMinimuHeight { get; set; } = 400;

        /// <summary>
        /// 内层内容填充
        /// </summary>
        public Thickness InnerContnetPadding { get; set; } = new Thickness(0);

        /// <summary>
        /// 是否显示遮盖层
        /// </summary>
        public bool DimmableOverlayVisible { get; set; }

        

        #endregion

        #region Commands
        public ICommand MaximizeCommand {  get; set; }
        public ICommand MinimizeCommand { get; set; }
        public ICommand CloseCommand { get; set; }
        public ICommand MenuCommand { get; set; }     

        #endregion

        #region Constructor
        public WindowViewModel(Window window)
        {
            _Window = window;
            // 当窗口状态发生变化时
            _Window.StateChanged += (sender, e) =>
            {
                OnPropertyChanged(nameof(ResizeBorderThickness));
                OnPropertyChanged(nameof(OutMarginSize));
                OnPropertyChanged(nameof(OutMarginSizeThickness));
                OnPropertyChanged(nameof(WindowRadius));
                OnPropertyChanged(nameof(WindowCornerRadius));
            };
            // 创建命令
            MinimizeCommand = new RelayCommand(() => _Window.WindowState = WindowState.Minimized);
            MaximizeCommand = new RelayCommand(() =>
            {
                if (_Window.WindowState == WindowState.Maximized)
                    _Window.WindowState = WindowState.Normal;
                else
                    _Window.WindowState = WindowState.Maximized;
            });
            CloseCommand = new RelayCommand(() =>
            {
                _Window.Close();
            });
            MenuCommand = new RelayCommand(() => SystemCommands.ShowSystemMenu(_Window, GetMousePosition()));
           
        }

        #endregion

        #region Private Helpers Methods

        /// <summary>
        /// 获取鼠标的位置
        /// </summary>
        /// <returns></returns>
        private Point GetMousePosition()
        {
            // 如果窗口最大化，手动返回屏幕左上角位置（略微偏移，避免菜单贴边）
            if (_Window.WindowState == WindowState.Maximized)
            {
                // 屏幕左上角 + 10像素偏移
                return new Point(SystemParameters.WorkArea.Left + 10,
                                 SystemParameters.WorkArea.Top + 10);
            }
            // 获取鼠标的位置
            var position = Mouse.GetPosition(_Window);        
            
            return new Point(position.X + _Window.Left, 
                             position.Y + _Window.Top);
        }

        #endregion

    }
}
