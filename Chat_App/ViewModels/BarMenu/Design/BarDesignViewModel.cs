

using System.Windows;
using System.Windows.Input;

namespace Chat_App
{
    /// <summary>
    /// 设计时的数据
    /// </summary>
    public class BarDesignViewModel : BarViewModel
    {
        #region Public Properties

        public static BarDesignViewModel Instance => new BarDesignViewModel(); 


        #endregion

        #region Constructor

        public BarDesignViewModel()
        {
            Items = new List<BarItemViewModel>
            {
                new BarItemViewModel
                {
                    Text = "Design time Header...",
                    Icon = IconBarsType.Help,
                },
                new BarItemViewModel
                {
                    Text = "Menu Item1..",
                    Icon = IconBarsType.Help,
                },
                new BarItemViewModel
                {
                    Text = "Menu Item2..",
                    Icon = IconBarsType.Help,
                },
            };
        } 

        #endregion
    }
}
