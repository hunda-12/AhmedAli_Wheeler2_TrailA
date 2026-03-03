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
    /// Interaction logic for productList.xaml
    /// </summary>
    public partial class productList : Page
    {

        EcommerceDbContext db = new EcommerceDbContext();
        public productList()
        {
            InitializeComponent();
            loaddata();

        }

        private void loaddata()
        {
            DGP.ItemsSource = db.Products.ToList();

        }

        private void Button_Click(object sender, RoutedEventArgs e)
        {

            var prod = db.Products.Where(p => p.Id == int.Parse(SearchBox.Text));
            DGP.ItemsSource = prod.ToList();

        }

        private void Button_Click_1(object sender, RoutedEventArgs e)
        {
                        loaddata();
//var x = DGP.SelectedValue;

          var prod = db.Products.FirstOrDefault(p => p.Id == int.Parse(SearchBox.Text));

            NavigationService.Navigate(new viewDatails(prod.Id));

        }

        private void Button_Click_2(object sender, RoutedEventArgs e)
        {
            var prod = db.Products.FirstOrDefault(p => p.Id == int.Parse(SearchBox.Text));
            db.Remove(prod);
            db.SaveChanges();
            loaddata();

        }
    }
}
