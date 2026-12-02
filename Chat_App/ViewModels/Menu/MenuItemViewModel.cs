
namespace Chat_App
{
    /// <summary>
    /// 菜单项的试图模型
    /// </summary>
    public class MenuItemViewModel : BaseViewModel
    {
        /// <summary>
        /// 文本
        /// </summary>
        public string? Text { get; set; }

        /// <summary>
        /// 图标
        /// </summary>
        public IconType Icon { get; set; }

        /// <summary>
        /// 菜单项的类型
        /// </summary>
        public MenuItemType Type { get; set; }
    }
}
