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
    /// Interaction logic for SignUP.xaml
    /// </summary>
    public partial class SignUP : Page
    {
        public SignUP()
        {
            InitializeComponent();
        }

        EcommerceDbContext db = new EcommerceDbContext();





        private void Button_Click(object sender, RoutedEventArgs e)
        {

            Models.User NUser = new Models.User();
            var Exist = db.Users.FirstOrDefault(e => e.Email == EM.Text);

            //if (Exist == null)
            //{


            NUser.FullName = FN.Text;
            NUser.Email = EM.Text;
            NUser.Password = PW.Password;
            NUser.Role = "Customer";

            if (PW.Password != CP.Password || PW.Password == "")
            {
                MessageBox.Show("Passwords Must Be Matched");
                PW.Password = "";
                CP.Password = "";
                return;
            }

        

        }


        //else
        //{
        //    //if (Exist.Email = EM.Text)
        //    //{
        //    MessageBox.Show("U are already Registerd");
        //    EM.Text = "";
        //    //}



        //}
    
            
        public void TRY_MouseDown(object sender, RoutedEventArgs e)
        {
            NavigationService.Navigate(new Login());
        }
    } }