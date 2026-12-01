using System;
using System.Collections.Generic;
using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace AppControl_NumercUpDown
{
    /// <summary>
    /// Lógica de interacción para UCSwitch.xaml
    /// </summary>
    /// 

    public class SwitchActiveEventArgs : EventArgs
    {
        public SwitchActiveEventArgs(bool active)
        {
            Active = active;
        }
        public bool Active { get; set; }
    }

    public partial class UCSwitch : UserControl
    {
        public event EventHandler<SwitchActiveEventArgs> OnActiveChanged;
        public UCSwitch()
        {
            InitializeComponent();
        }

        //=====================================================


        public bool Active
        {
            get { return (bool)GetValue(ActiveProperty); }
            set { SetValue(ActiveProperty, value); }
        }

        // Using a DependencyProperty as the backing store for Active.  This enables animation, styling, binding, etc...
        public static readonly DependencyProperty ActiveProperty =
            DependencyProperty.Register(nameof(Active), typeof(bool), typeof(UCSwitch), new PropertyMetadata(false, onActiveChangedStatic));

        private static void onActiveChangedStatic(DependencyObject d, DependencyPropertyChangedEventArgs e)
        {
            UCSwitch uc = (UCSwitch)d;
            uc.onActiveChanged(d, e);
        }

        private void onActiveChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
        {

            Style s;
            Color colorContorn, colorFons;
            if ((bool)e.NewValue)
            {
                ellipse.HorizontalAlignment = HorizontalAlignment.Right;
                s = this.Resources["SwitchOn"] as Style;
            }
            else { 
                ellipse.HorizontalAlignment = HorizontalAlignment.Left;

                s = this.Resources["SwitchOff"] as Style;
            }

            border.Style = s;

            OnActiveChanged?.Invoke(this, new SwitchActiveEventArgs(this.Active));
        }

        private void border_MouseLeftButtonDown(object sender, MouseButtonEventArgs e)
        {
            Active = !Active;
        }
    }
}
