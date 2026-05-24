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
using MySqlConnector;
using BCrypt.Net;

namespace ServiceProject
{
    /// <summary>
    /// Interaction logic for LoginPage.xaml
    /// </summary>
    public partial class LoginPage : Page
    {
        public LoginPage()
        {
            InitializeComponent();

            //ConnectionTest();

            LoginUsernameTxtBox.Focus();

            this.DataContext = this;
        }


        public void LoginFunction(object sender, RoutedEventArgs e)
        {
            bool returned = AuthService.LoginAuthService(LoginUsernameTxtBox.Text, LoginPasswordBox.Password);

            if( returned )
            {
                //NavigationService.Navigate();
                NavigationService.Navigate(new TicketsList());

            }

        }


        public void RedirectFunction(object sender, RoutedEventArgs e)
        {
            NavigationService.Navigate(new RegisterPage());
        }

        public void ConnectionTest()
        {
            try
            {
                using (var connection = Database.GetConnection())
                {
                    connection.Open();

                    MessageBox.Show("Connectat");
                }


            }
            catch (Exception er)
            {
                MessageBox.Show(er.Message);
            }
        }
    }


}
