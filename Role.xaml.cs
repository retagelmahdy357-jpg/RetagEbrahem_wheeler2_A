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
    /// Interaction logic for Role.xaml
    /// </summary>
    public partial class Role : Page
    {
        EcommerceDbContext db=new EcommerceDbContext();
        User user = new User();
        public Role()
        {
            InitializeComponent();
            
            
        }

        private void next_Click(object sender, RoutedEventArgs e)
        {
            string selec = "";

            if (radgues.IsChecked == true)
            {
                selec = "Guest";
            }
            else
            {
                selec = "Customer";
            }
            user.Role = selec;
            if (user.Role == "Guest")
            {
                NavigationService.Navigate(new Guest());
            }
            else
            {
                NavigationService.Navigate(new Signup());
            }
        }

        private void account_Click(object sender, RoutedEventArgs e)
        {
           NavigationService.Navigate(new Login()); 
        }
    }
}
