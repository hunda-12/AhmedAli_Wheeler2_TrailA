using AhmedAli_Wheeler2_TrailA.Models;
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
    /// Interaction logic for Login.xaml
    /// </summary>
    public partial class Login : Page
    {
        public Login()
        {
            InitializeComponent();
        }

        private void Button_Click(object sender, RoutedEventArgs e)
        {
            EcommerceDbContext db = new EcommerceDbContext();

            var Exist = db.Users.FirstOrDefault(e => e.Email == EM.Text && e.Password == PW.Password);

            if (Exist != null)
            {
                NavigationService.Navigate(new productList ());
            }

            else
            {
                MessageBox.Show("incorrect username or password");
            }




        }
        public void TRY_MouseDown(object sender, RoutedEventArgs e)
        {
            NavigationService.Navigate(new SignUP());
        }
    }
}
