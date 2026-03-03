using Microsoft.EntityFrameworkCore;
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
    /// Interaction logic for Login.xaml
    /// </summary>
    public partial class Login : Page
    {
        EcommerceDbContext db=new EcommerceDbContext();
        public Login()
        {
            InitializeComponent();
        }

        private void login_Click(object sender, RoutedEventArgs e)
        {
            var user=db.Users.FirstOrDefault(x=>x.Email==logemail.Text&&x.Password==logepass.Password) as User;
            if (user != null)
            {
                NavigationService.Navigate(new ProductList());
            }
            else
            {
                MessageBox.Show("Login Failed");
               
            }
        }

        private void Button_Click(object sender, RoutedEventArgs e)
        {
            NavigationService.Navigate(new Signup());
        }
    }
}
