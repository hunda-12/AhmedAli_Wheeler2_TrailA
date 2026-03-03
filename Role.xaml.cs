using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace AhmedAli_Wheeler2_TrailA
{
    /// <summary>
    /// Interaction logic for Role.xaml
    /// </summary>
    public partial class Role : Page
    {
        public Role()
        {
            InitializeComponent();
        }

        private void TextBlock_MouseDown(object sender, MouseButtonEventArgs e)
        {

        }

        private void Button_Click(object sender, RoutedEventArgs e)
        {
            var x = NCRB.IsChecked;

            if (x==true) {
                NavigationService.Navigate(new SignUP());
            }
            else
            {
                NavigationService.Navigate(new Guset());

            }

        }

        public void TRY_MouseDown(object sender, RoutedEventArgs e)
        {
            NavigationService.Navigate(new Login());
        }


    }
    }
