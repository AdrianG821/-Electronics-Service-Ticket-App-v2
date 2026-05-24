using MySqlConnector;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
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
using static ServiceProject.RegisterPage;

namespace ServiceProject
{
    /// <summary>
    /// Interaction logic for RegisterPage.xaml
    /// </summary>
    public partial class RegisterPage : Page
    {
        public ObservableCollection<Roles> RolesList { get; set; }

        public RegisterPage()
        {
            InitializeComponent();


            RolesList = new ObservableCollection<Roles>();
            //RolesList.Add(new Roles { RoleName="Choose a role" });
            
            FetchRoles();
            

            this.DataContext = this;
        }


        private void RemovePlaceholder(object sender, RoutedEventArgs e)
        {
            TextBox tb = sender as TextBox;

            if (tb.Text == tb.Tag.ToString())
            {
                tb.Text = "";
            }
        }

        private void AddPlaceholder(object sender, RoutedEventArgs e)
        {
            TextBox tb = sender as TextBox;

            if (string.IsNullOrWhiteSpace(tb.Text))
            {
                tb.Text = tb.Tag.ToString();
            }
        }



        public void RegisterFunction(object sender, RoutedEventArgs e)
        {
            RegisterAccountBtn.IsEnabled = false;
            string userName = RegisterUsernameTxtBox.Text;

            if(userName == "" || userName == "Username" || userName.Length < 5)
            {
                MessageBox.Show("Please choose a username!");
                RegisterAccountBtn.IsEnabled = true;
                return;
            }

            string name = RegisterNameTxtBox.Text;

            if (name == "" || name == "Name" || name.Length < 5)
            {
                MessageBox.Show("Please choose a name!");
                RegisterAccountBtn.IsEnabled = true;
                return;
            }

            string password = RegisterPasswordTxtBox.Password;
            string hash = BCrypt.Net.BCrypt.HashPassword(password);

            if (password == "" || password.Length < 5)
            {
                MessageBox.Show("Please choose a password!");
                RegisterAccountBtn.IsEnabled = true;
                return;
            }


            var selectedRole = RegisterRoleComBox.SelectedItem as Roles;

            if (selectedRole == null)
            {
                MessageBox.Show("Please choose a role");
                RegisterAccountBtn.IsEnabled = true;
                return;
            }
            int role_id = Convert.ToInt32(selectedRole.RoleId);


            string email = RegisterEmailTxtBox.Text;

            if (email == "" || email.Length < 7 )
            {
                MessageBox.Show("Please choose a email!");
                RegisterAccountBtn.IsEnabled = true;
                return;
            }

            try
            {

                using (var connection = Database.GetConnection())
                {
                    connection.Open();

                    string query = "select username from users where username = @user";

                    using(var command = new MySqlCommand(query, connection))
                    {
                        command.Parameters.AddWithValue("@user", userName);

                        using (var reader = command.ExecuteReader())
                        {
                            if (reader.Read())
                            {
                                MessageBox.Show("Account already exists!");
                                return;
                            }
                        }
                    }

                    string insert = "insert into users (username,password,name,role_id,email) values (@user,@pass,@name,@role_id,@email)";

                    using (var command = new MySqlCommand(insert,connection))
                    {
                        command.Parameters.AddWithValue("@user", userName);
                        command.Parameters.AddWithValue("@pass", hash);
                        command.Parameters.AddWithValue("@name", name);
                        command.Parameters.AddWithValue("@role_id", role_id);
                        command.Parameters.AddWithValue("@email", email);

                        int rowsAffected = command.ExecuteNonQuery();

                        if (rowsAffected == 0) 
                        {
                            MessageBox.Show("Account not created!");
                            return;
                        }
                        else
                        {
                            NavigationService.Navigate(new LoginPage());
                        }


                    }
                }

            }
            catch (Exception er) 
            {
                MessageBox.Show(er.Message);
            }
            finally
            {
                RegisterAccountBtn.IsEnabled = true;
            }


        }

        public void RedirectToLogin(object sender, RoutedEventArgs e)
        {
            NavigationService.Navigate(new LoginPage());
        }

        public void FetchRoles()
        {
            try
            {
                using (var connection = Database.GetConnection())
                {
                    connection.Open();

                    string query = "select id, role from roles where active = 1";

                    using (var command = new MySqlCommand(query, connection))
                    {
                        using (var reader = command.ExecuteReader())
                        {
                            while (reader.Read())
                            {
                                RolesList.Add(new Roles
                                {
                                    RoleId = Convert.ToInt32(reader["id"]),
                                    RoleName = reader["role"].ToString()
                                }
                                );
                            }

                        }
                    }
                }


            }
            catch (Exception er) { MessageBox.Show(er.Message); }

        }

    }

    public class Roles
    {
        public int RoleId { get; set; }
        public string RoleName { get; set; }
    }

}
    