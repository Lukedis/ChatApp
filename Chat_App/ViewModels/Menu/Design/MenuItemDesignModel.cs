

namespace Chat_App
{
    /// <summary>
    /// 设计时菜单项的数据
    /// </summary>
    public class MenuItemDesignModel : MenuItemViewModel
    {
        public static MenuItemDesignModel Instance => new MenuItemDesignModel();

        public MenuItemDesignModel()
        {
            Text = "HEELO WORD";
            Icon = IconType.Picture;
        }
    }
}
