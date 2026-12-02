

namespace Chat_App
{
    /// <summary>
    /// bars菜单
    /// </summary>
    public class BarItemViewModel : BaseViewModel
    {
        /// <summary>
        /// bar菜单的icon
        /// </summary>
        public IconBarsType Icon { get; set; }

        /// <summary>
        /// 文本
        /// </summary>
        public string? Text { get; set; }
    }
}
