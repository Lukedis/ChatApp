

namespace Chat_App
{
    /// <summary>
    /// bars的弹出附件菜单
    /// </summary>
    public class ChatAttachmentPopupBarsViewModel : BasePopupViewModel
    {
        public ChatAttachmentPopupBarsViewModel()
        {
            Content = new BarViewModel
            {
                Items = new List<BarItemViewModel>
                {
                    new BarItemViewModel
                    {
                        Text = "Delete Page.",
                        Icon = IconBarsType.Delete,
                    },
                    new BarItemViewModel
                    {
                        Text = "Help Page.",
                        Icon = IconBarsType.Help,
                    },
                    new BarItemViewModel
                    {
                        Text = "Exit Login",
                        Icon = IconBarsType.Exit,
                    },
                }
            };
        }
    }
}
