using Microsoft.IdentityModel.Tokens;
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
    /// Interaction logic for Signup.xaml
    /// </summary>
    public partial class Signup : Page
    {
        EcommerceDbContext db =new EcommerceDbContext();
        User user=new User();
        public Signup()
        {
            InitializeComponent();
        }

        private void signup_Click(object sender, RoutedEventArgs e)
        {
            if (sinconf.Password != sinpass.Password)
            {
                MessageBox.Show("Not match");
                return;
            }
          user.FullName=sinnam.Text;
            user.Email=sinemail.Text;
            user.Password=sinpass.Password;
            user.Role = "Customer";
        db.Users.Add(user);
            db.SaveChanges();
            NavigationService.Navigate(new Login());

        }

        private void account_Click(object sender, RoutedEventArgs e)
        {
            NavigationService.Navigate(new Login());
        }
    }
}
