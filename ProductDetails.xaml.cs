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
    /// Interaction logic for ProductDetails.xaml
    /// </summary>
    public partial class ProductDetails : Page
    {
        EcommerceDbContext db = new EcommerceDbContext();
        public ProductDetails( int id)
        {

            InitializeComponent();
            dataveiw.ItemsSource= db.Products.Where(x => x.Id==id).ToList();

        }

        private void prolist_Click(object sender, RoutedEventArgs e)
        {
            NavigationService.Navigate(new ProductList());
        }

        private void dataveiw_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            var sel = dataveiw.SelectedItem as Product;
            if (sel != null)
            {
                
               prodname.Text = sel.Name ;
                proprice.Text= sel.Price.ToString();
                prodesc.Text= sel.Description;
                prodid.Text=sel.Id.ToString();
                prodquant.Text=sel.Quantity.ToString();
                prodcateg.Text = sel.Category;
            }


        }

        private void updateveiw_Click(object sender, RoutedEventArgs e)
        {

            int id=int.Parse(prodid.Text);
            decimal price=decimal.Parse(proprice.Text);
            int quanti=int.Parse(prodquant.Text);
            var p1 = db.Products.FirstOrDefault(x=> x.Id == id);
            if (p1 != null)
            {
               p1.Name = prodname.Text;
               p1.Price= price;
               p1.Description = prodesc.Text ;
               
               p1.Quantity=quanti;
               p1.Category = prodcateg.Text ;
                db.SaveChanges();
                dataveiw.ItemsSource = db.Products.Where(x => x.Id == id).ToList();

            }
            else
            {
                MessageBox.Show("Not Exsit");
            }
        }

        private void reloadveiw_Click(object sender, RoutedEventArgs e)
        {

        }
    }
}
