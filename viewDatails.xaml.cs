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
    /// Interaction logic for viewDatails.xaml
    /// </summary>
    public partial class viewDatails : Page
    {
        EcommerceDbContext db = new EcommerceDbContext();
        public static int Id { get; set; }
        public viewDatails()
        {
            InitializeComponent();
        }
        public viewDatails(int id)
        {
            InitializeComponent();
            loaddata();
            Id= id;
            
        }

        private void loaddata()
        {
            var prod = db.Products.FirstOrDefault(p => p.Id == Id);
            PN.Text = prod.Name;
            P.Text = prod.Description;

        }

        private void Button_Click_1(object sender, RoutedEventArgs e)
        {
            
        }

        private void Button_Click_2(object sender, RoutedEventArgs e)
        {

        }
    }
}
