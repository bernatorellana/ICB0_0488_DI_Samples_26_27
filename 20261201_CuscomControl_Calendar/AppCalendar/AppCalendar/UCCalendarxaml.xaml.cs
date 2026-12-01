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
using DependencyPropertyGenerator;

namespace AppCalendar
{
    /// <summary>
    /// Lógica de interacción para UCCalendarxaml.xaml
    /// </summary>
    /// 

    [DependencyProperty<DateTime>("Date")]
    public partial class UCCalendarxaml : UserControl
    {
        public UCCalendarxaml()
        {
            InitializeComponent();
        }

        private void UserControl_Loaded(object sender, RoutedEventArgs e)
        {
            List<String> mesos = new List<String>();
            DateTime d = new DateTime(2000, 1, 1);
            for(int i = 0; i < 12; i++)
            {
                mesos.Add(d.ToString("MMM"));
                d = d.AddMonths(1);
            }
            cboMonth.ItemsSource = mesos;
            List<Int32> anys = new List<Int32>();
            for(Int32 i = 2000; i < 3000; i++)
            {
                anys.Add(i);
            }
            cboYear.ItemsSource = anys;

        }


        // Optional
        partial void OnDateChanged(DateTime oldValue, DateTime newValue)
        {
            cboMonth.SelectedIndex = newValue.Month - 1;
            cboYear.SelectedItem = newValue.Year;
        }

        private void btnAddMonth_Click(object sender, RoutedEventArgs e)
        {
            Date = Date.AddMonths(1);
        }

        private void btnSubtractMonth_Click(object sender, RoutedEventArgs e)
        {
            Date = Date.AddMonths(-1);
        }
    }
}
