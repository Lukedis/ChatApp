
using System.Windows;
using System.Windows.Controls;

namespace Chat_App
{
    public class GetFouce : BaseAttachedProperty<GetFouce, bool>
    {
        public override void OnValueChanged(DependencyObject sender, DependencyPropertyChangedEventArgs e)
        {
            if (sender is not Control textBox)
                return;

            if ((bool)e.NewValue)
            {
                textBox.Focus();
            }
        }
    }
}
