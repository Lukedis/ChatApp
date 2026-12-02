

using static System.Net.Mime.MediaTypeNames;

namespace Chat_App
{
    public class MenuDesignModel : MenuViewModel
    {

        // 菜单设计时的静态实例
        public static MenuDesignModel Instance => new MenuDesignModel();

        public MenuDesignModel()
        {
            Items = new List<MenuItemViewModel>
            {
                new MenuItemViewModel
                {
                    Text = "Design time Header...",
                    Type = MenuItemType.Header,
                },
                new MenuItemViewModel
                {
                    Text = "Menu Item1..",
                    Icon = IconType.File,
                },
                new MenuItemViewModel
                {
                    Text = "Menu Item2",
                    Icon = IconType.Picture,
                }
            };
        }
    }
}
