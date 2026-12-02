using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;

namespace Chat_App
{
    /// <summary>
    /// 
    /// </summary>
    public class TextEntryWidthMatcherProperty : BaseAttachedProperty<TextEntryWidthMatcherProperty, bool>
    {
        public override void OnValueChanged(DependencyObject sender, DependencyPropertyChangedEventArgs e)
        {
            var panel = (sender as Panel);
            if (panel == null)
            {
                Debug.WriteLine("Panel 为 null");
                return;
            }

            SetWidth(panel);
           
            RoutedEventHandler onLoaded = null;
            onLoaded = (s, ee) =>
            {
                // Unhook
                panel.Loaded -= onLoaded;

                // Set widths
                SetWidth(panel);

                // Loop each child
                foreach (var child in panel.Children)
                {
                    // Ignore any non-text entry controls
                    if (!(child is SettingTextEnTryControl control))
                        continue;

                    // Set it's margin to the given value
                    control.Label.SizeChanged += (ss, eee) =>
                    {
                        // Update widths
                        SetWidth(panel);
                    };
                }
            };
        }

        private void SetWidth(Panel panel)
        {
            var maxSize = 0d;
            var Childrens = panel.Children;

            foreach (var child in Childrens)
            {
                if (child is SettingTextEnTryControl control)
                     maxSize = Math.Max(maxSize, control.Label.RenderSize.Width + control.Label.Margin.Left + control.Label.Margin.Right);
            }

            var gridLength = (GridLength)new GridLengthConverter().ConvertFromString(maxSize.ToString());

            foreach (var child in panel.Children)
            {
                if (child is SettingTextEnTryControl control) { }
                    //control.LableWidth = gridLength;
            }
        }
    }
}
