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
using System.Windows.Shapes;

namespace ServiceProject
{
    /// <summary>
    /// Interaction logic for ClientsWindow.xaml
    /// </summary>
    public partial class ClientsWindow : Window
    {
        public ObservableCollection<Clients> Clients { get; set; }
        public SelectedClient SelectedClient { get; set; }
        public ClientsWindow()
        {
            InitializeComponent();

            Clients = new ObservableCollection<Clients>();

            FetchClients("x");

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

        private void SearchClient(object sender, RoutedEventArgs e)
        {
            string name = WindowClientNameSTxtBox.Text;
            string phone = WindowClientPhoneSTxtBox.Text;
            string email = WindowClientEmailSTxtBox.Text;

            string nameSearch = "x";
            string phoneSearch = "x";
            string emailSearch = "x";

            string whereClause = "x";
            
            if (phone != "" && phone != "Phone Number")
            {
                phoneSearch = "'" + "%" +phone+"%"+ "'" ;
                whereClause = "phone_number like " + phoneSearch;
            }
            if (email != "" && email != "Email")
            {
                emailSearch = "'" + "%" + email + "%" + "'";
                whereClause = phoneSearch != "x" ? whereClause += " and email like " + emailSearch : "email like " + emailSearch;

            }
            if (name != "" && name != "Name")
            {
                nameSearch = "'" + "%" + name + "%"+ "'" ;

                whereClause = phoneSearch != "x" || emailSearch != "x" ? whereClause += " and name like " + nameSearch : "name like "+nameSearch;

            }

            bool? isChecked = WindowAddClientCheckBox.IsChecked;

            if (isChecked == true)
            {
                MessageBox.Show("S-a bifat");
                AddClient();
                return;
            }


            FetchClients(whereClause);

        }


        public void SelectFunction(object sender, RoutedEventArgs e)
        {
            if(SelectClientsWindowList.SelectedItem is Clients item)
            {
                SelectedClient = new SelectedClient
                {
                    SelectedId = item.ClientsId,
                    SelectedName = item.ClientsName
                };

                DialogResult = true;
            }
        }

        private void AddClient()
        {
            bool? isChecked = WindowAddClientCheckBox.IsChecked;

            if (isChecked != true) return;

            string name = WindowClientNameSTxtBox.Text;
            string email = WindowClientEmailSTxtBox.Text;
            string phoneNumber = WindowClientPhoneSTxtBox.Text;
            string address = WindowClientAddressTxtBox.Text == "Address" ? "" : WindowClientAddressTxtBox.Text;

            if(string.IsNullOrEmpty(name) || name == "Name" || string.IsNullOrEmpty(email) || email == "Email" || string.IsNullOrEmpty(phoneNumber) || phoneNumber == "Phone Number")
            {
                MessageBox.Show("Please complete all the fields");
                return;
            }

            try
            {
                using (var connection = Database.GetConnection())
                {
                    connection.Open();

                    string insert = "insert into clients (name, address , phone_number, email) values (@name,@address,@phone,@email)";

                    using (var command = new MySqlCommand(insert, connection))
                    {
                        command.Parameters.AddWithValue("@name", name);
                        command.Parameters.AddWithValue("@email", email);
                        command.Parameters.AddWithValue ("@address", address);
                        command.Parameters.AddWithValue("@phone", phoneNumber);

                        int rowsAffected = command.ExecuteNonQuery();

                        if(rowsAffected == 0)
                        {
                            MessageBox.Show("Client not added!");
                        }

                        WindowAddClientCheckBox.IsChecked = false;
                        FetchClients("x");
                    }
                }

            }catch(Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void FetchClients(string x)
        {


            try
            {
                Clients.Clear();
                using(var connection = Database.GetConnection())
                {
                    connection.Open();

                    string query = @"select id, name, phone_number, email,address from clients where active = 1 ";

                    if(x != "x")
                    {
                        query += " and " + x;
                    }

                    using (var command = new MySqlCommand(query, connection))
                    {
                        using(var reader = command.ExecuteReader())
                        {
                            while (reader.Read())
                            {
                                Clients.Add(new Clients
                                {
                                    ClientsId = Convert.ToInt32(reader["id"]),
                                    ClientsName = reader["name"].ToString(),
                                    ClientsEmail = reader["email"].ToString(),
                                    ClientsPhone = reader["phone_number"].ToString(),
                                    ClientsAddress = reader["address"].ToString()
                                });
                            }

                        }

                    }
                }


            } catch(Exception er)
            {
                MessageBox.Show(er.Message);
            }
        }


    }


    public class Clients
    {
        public int ClientsId {  get; set; }
        public string ClientsName { get; set; }
        public string ClientsPhone{ get; set; }
        public string ClientsEmail { get; set; }
        public string ClientsAddress { get; set; }

    }

    public class SelectedClient
    {
        public int SelectedId { get; set; }
        public string SelectedName { get; set; }
    }
}
