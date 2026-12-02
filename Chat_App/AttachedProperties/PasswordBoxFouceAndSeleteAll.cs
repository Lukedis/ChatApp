using System;
using System.Collections.Generic;
using System.Linq;

using System.Windows;
using System.Windows.Controls;

namespace Chat_App
{
    public class PasswordBoxFouceAndSeleteAll : BaseAttachedProperty<PasswordBoxFouceAndSeleteAll, bool>
    {
        public override void OnValueChanged(DependencyObject sender, DependencyPropertyChangedEventArgs e)
        {
            if (sender is PasswordBox passwordBox)
            {
                passwordBox.Focus();
                passwordBox.SelectAll();
            }
        }
    }
}
