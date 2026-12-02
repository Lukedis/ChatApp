

namespace Chat_App
{
    public class BarItemDesignViewModel : BarItemViewModel
    {
        public static BarItemDesignViewModel Instance => new BarItemDesignViewModel();
        
        public BarItemDesignViewModel()
        {
            Text = "Hello Word";
            Icon = IconBarsType.Help;
        }
        
    }
}
