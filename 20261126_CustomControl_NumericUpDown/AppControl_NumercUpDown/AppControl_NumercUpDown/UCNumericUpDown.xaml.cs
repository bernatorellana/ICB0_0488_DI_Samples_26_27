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
    /// Lógica de interacción para UCNumericUpDown.xaml
    /// </summary>
    public partial class UCNumericUpDown : UserControl
    {
        public UCNumericUpDown()
        {
            InitializeComponent();
        }

        public int Value
        {
            get { return (int)GetValue(ValueProperty); }
            set { SetValue(ValueProperty, value); }
        }

        // Using a DependencyProperty as the backing store for Value.  This enables animation, styling, binding, etc...
        public static readonly DependencyProperty ValueProperty =
            DependencyProperty.Register(nameof(Value), typeof(int), typeof(UCNumericUpDown), new PropertyMetadata(0, onValueChangedStatic));

        private static void onValueChangedStatic(DependencyObject d, DependencyPropertyChangedEventArgs e)
        {
            UCNumericUpDown joMateix = (UCNumericUpDown) d;
            joMateix.onValueChanged(d, e);
        }

        private void onValueChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
        {
            // Codi que s'executa quan canvia el valor de "Value"
            if ((int)e.NewValue > MaxValue) Value = MaxValue;
            else if ((int)e.NewValue < MinValue) Value = MinValue;

            txtNumber.Text = Value + "";
        }

        public int MaxValue
        {
            get { return (int)GetValue(MaxValueProperty); }
            set { SetValue(MaxValueProperty, value); }
        }

        // Using a DependencyProperty as the backing store for MaxValue.  This enables animation, styling, binding, etc...
        public static readonly DependencyProperty MaxValueProperty =
            DependencyProperty.Register(nameof(MaxValue), typeof(int), typeof(UCNumericUpDown), new PropertyMetadata(100));




        public int MinValue
        {
            get { return (int)GetValue(MinValueProperty); }
            set { SetValue(MinValueProperty, value); }
        }

        // Using a DependencyProperty as the backing store for MinValue.  This enables animation, styling, binding, etc...
        public static readonly DependencyProperty MinValueProperty =
            DependencyProperty.Register(nameof(MinValue), typeof(int), typeof(UCNumericUpDown), new PropertyMetadata(0));

        private void btnMenys_Click(object sender, RoutedEventArgs e)
        {
                   Value--;
        }

        private void btnMes_Click(object sender, RoutedEventArgs e)
        {      
                Value++;
        }

        private void txtNumber_TextChanged(object sender, TextChangedEventArgs e)
        {
            if(Int32.TryParse(txtNumber.Text, out int resultat))
            {
                Value = resultat;
            } else
            {
                Value = MaxValue;
                Value = MinValue;
            }
        }


        private void txtNumber_PreviewKeyDown(object sender, KeyEventArgs e)
        {
            if (!(
             (e.Key >= Key.D0 && e.Key <= Key.D9) ||
             (e.Key >= Key.NumPad0 && e.Key <= Key.NumPad9) ||
             e.Key == Key.Left || e.Key == Key.Right || e.Key == Key.Back || e.Key == Key.Delete
             )
          )
            {
                e.Handled = true;
            }
        }
    }
}
