using System;
using System.Collections.Generic;

using System.Windows;
using System.Windows.Controls;

namespace Chat_App
{
    /// <summary>
    /// 获取焦点
    /// </summary>
    public class SettingControlGetFocusProperty : BaseAttachedProperty<SettingControlGetFocusProperty, bool>
    {
        public override void OnValueChanged(DependencyObject sender, DependencyPropertyChangedEventArgs e)
        {
            if (!(sender is Control control)) 
                return;

            if ((bool)e.NewValue)
                control.Focus();
        }
    }
}
