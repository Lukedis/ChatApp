

namespace Chat_App
{
    /// <summary>
    /// 附件菜单的视图模型
    /// </summary>
    public class ChatAttachmentPopupMenuViewModel : BasePopupViewModel
    {
        public ChatAttachmentPopupMenuViewModel()
        {
            Content = new MenuViewModel
            {
                Items = new List<MenuItemViewModel>
                {
                    new MenuItemViewModel
                    {
                        Text = "Attached a file.",
                        Icon = IconType.Header,
                    },
                    new MenuItemViewModel
                    {
                        Text = "From Computer.",
                        Icon = IconType.File,
                    },
                    new MenuItemViewModel
                    {
                        Text = "From Pictures.",
                        Icon = IconType.Picture,
                    },
                }
            };
        }
    }
}
