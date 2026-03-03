using RetagEbrahem_wheeler2_A.Models;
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

namespace RetagEbrahem_wheeler2_A
{
    /// <summary>
    /// Interaction logic for ProductList.xaml
    /// </summary>
    public partial class ProductList : Page
    {
        EcommerceDbContext db=new EcommerceDbContext();
        public ProductList()
        {
            InitializeComponent();
            dataprod.ItemsSource = db.Products.ToList();

        }

        private void remove_Click(object sender, RoutedEventArgs e)
        {
        int id=int.Parse(prodid.Text);
            var product1 = db.Products.FirstOrDefault(x=>x.Id==id) as Product ;
            if (product1 != null)
            {
                db.Products.Remove(product1);
                db.SaveChanges();
                dataprod.ItemsSource = db.Products.ToList();
            }
            else
            {
                MessageBox.Show("Not Exsit");
            }
        }

        private void reload_Click(object sender, RoutedEventArgs e)
        {
            dataprod.ItemsSource = db.Products.ToList();
        }

        private void searsh_Click(object sender, RoutedEventArgs e)
        {
            int id = int.Parse(prodid.Text);
            var product1 = db.Products.FirstOrDefault(x => x.Id == id) as Product;
            if (product1 != null)
            {
                dataprod.ItemsSource = db.Products.Where(x=>x.Id== id).ToList();
            }
            else
            {
                MessageBox.Show("Not Exsit");
            }
        }

        private void veiw_Click(object sender, RoutedEventArgs e)
        {
            int id= int.Parse(prodid.Text);
            NavigationService.Navigate(new ProductDetails(id));
        }
    }
}
