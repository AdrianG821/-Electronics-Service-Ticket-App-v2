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
    /// Interaction logic for EditWindow.xaml
    /// </summary>
    public partial class EditWindow : Window
    {
        public Client Client { get; set; }
        public Device Device { get; set; }
        public ObservableCollection<Device_Type> Device_Type { get; set; }

        public int i;
        public EditWindow(int id, string x)
        {
            InitializeComponent();


            i = id;

            if (x == "C")
            {
                DeviceBrandTxtBlock.Visibility = Visibility.Collapsed;
                DeviceBrandTxtBox.Visibility = Visibility.Collapsed;
                DeviceTypeTxtBlock.Visibility = Visibility.Collapsed;
                DeviceTypeCheckBox.Visibility = Visibility.Collapsed;
                DeviceModelTxtBlock.Visibility = Visibility.Collapsed;
                DeviceModelTxtBox.Visibility = Visibility.Collapsed;
                DeviceReleaseYearTxtBlock.Visibility = Visibility.Collapsed;
                DeviceReleaseYearTxtBox.Visibility = Visibility.Collapsed;
                DeviceUpdateBtn.Visibility = Visibility.Collapsed;


                FetchClient(id);


            } else if(x== "D")
            {
                ClientNameTxtBlock.Visibility = Visibility.Collapsed;
                ClientNameTxtBox.Visibility = Visibility.Collapsed;
                ClientAddressTxtBlock.Visibility = Visibility.Collapsed;
                ClientAddressTxtBox.Visibility = Visibility.Collapsed;
                ClientPhoneTxtBlock.Visibility = Visibility.Collapsed;
                ClientPhoneTxtBox.Visibility = Visibility.Collapsed;
                ClientEmailTxtBlock.Visibility = Visibility.Collapsed;
                ClientEmailTxtBox.Visibility = Visibility.Collapsed;
                ClientActiveTxtBlock.Visibility = Visibility.Collapsed;
                ClientActiveCheckbox.Visibility = Visibility.Collapsed;
                ClientUpdateBtn.Visibility = Visibility.Collapsed;


                Device_Type = new ObservableCollection<Device_Type>();

                FetchDevice(id);
            }




            this.DataContext = this;
        }

        private void UpdateClientDetails(object sender,RoutedEventArgs e)
        {
            int clientId = i;
            string name = Client.ClientName;
            string address = Client.ClientAddress;
            string email = Client.ClientEmail;
            string phone_number = Client.ClientPhone;
            bool active = Client.ClientActive;


            if (clientId == 0)
            {
                return;
            }

            if (string.IsNullOrEmpty(name) || name.Length < 5)
            {
                MessageBox.Show("Please put a valid name");
                return;
            }

            if (string.IsNullOrEmpty(address) || address.Length < 5)
            {
                MessageBox.Show("Please put a valid address");
                return;
            }
            if (string.IsNullOrEmpty(phone_number) || phone_number.Length < 5)
            {
                MessageBox.Show("Please put a valid phone number");
                return;
            }


            try
            {
                using (var connection = Database.GetConnection())
                {
                    connection.Open();

                    string query = @"update clients set 
                                        name = @name,
                                        address = @address,
                                        phone_number = @phone,
                                        email = @email,
                                        active = @active
                                        where id = @clientId";
                    using (var command = new MySqlCommand(query, connection))
                    {
                        command.Parameters.AddWithValue("@clientId", clientId);
                        command.Parameters.AddWithValue("@name", name);
                        command.Parameters.AddWithValue("@address", address);
                        command.Parameters.AddWithValue("@phone", phone_number);
                        command.Parameters.AddWithValue("@email", email);
                        command.Parameters.AddWithValue("@active", active);


                        int rowsAffected = command.ExecuteNonQuery();

                        if(rowsAffected == 0)
                        {
                            MessageBox.Show("Client not updated!");
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }



        private void UpdateDeviceDetails(object sender, RoutedEventArgs e)
        {
            int deviceId = i;
            string brand = Device.DeviceBrand;
            int device_type_id = Device.DeviceTypeId;
            string model = Device.DeviceModel;
            string release = Device.DeviceRelease;


            if (deviceId == 0)
            {
                return;
            }

            if (string.IsNullOrEmpty(brand))
            {
                MessageBox.Show("Please put a valid brand");
                return;
            }

            if (device_type_id == 0 || device_type_id == null)
            {
                MessageBox.Show("Please select a valid device type");
                return;
            }

            if (string.IsNullOrEmpty(model) || model.Length < 5)
            {
                MessageBox.Show("Please put a valid model");
                return;
            }



            try
            {
                using (var connection = Database.GetConnection())
                {
                    connection.Open();

                    string query = @"update devices set 
                                        brand = @brand,
                                        device_type_id = @device_type_id,
                                        model = @model,
                                        release_year = @release
                                        where id = @deviceId";
                    using (var command = new MySqlCommand(query, connection))
                    {
                        command.Parameters.AddWithValue("@deviceId", deviceId);
                        command.Parameters.AddWithValue("@brand", brand);
                        command.Parameters.AddWithValue("@device_type_id", device_type_id);
                        command.Parameters.AddWithValue("@model", model);
                        command.Parameters.AddWithValue("@release", release);


                        int rowsAffected = command.ExecuteNonQuery();

                        if (rowsAffected == 0)
                        {
                            MessageBox.Show("Device not updated!");
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }


        private void FetchClient(int i)
        {
            int clientId = i;
            try
            {
                using(var connection = Database.GetConnection())
                {
                    connection.Open();

                    string query = "select id,name,address,phone_number, email,active from clients where id = @clientId";
                    using (var command = new MySqlCommand(query, connection))
                    {
                        command.Parameters.AddWithValue("@clientId", clientId);

                        using(var reader = command.ExecuteReader())
                        {
                            if(reader.Read())
                            {
                                Client = new Client
                                {
                                    ClientId = Convert.ToInt32(reader["id"]),
                                    ClientName = reader["name"].ToString(),
                                    ClientAddress = reader["address"].ToString(),
                                    ClientPhone = reader["phone_number"].ToString(),
                                    ClientEmail = reader["email"].ToString(),
                                    ClientActive = Convert.ToBoolean(reader["active"])
                                };
                            }
                        }
                    }
                }
            }catch(Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }



        private void FetchDevice(int i)
        {
            int deviceId = i;
            try
            {
                using (var connection = Database.GetConnection())
                {
                    connection.Open();

                    string query = @"select d.id as id,d.brand as brand, dt.name as device_type_name, d.device_type_id as device_type_id ,d.model as model, d.release_year as release_year 
		                                from devices d
                                        join device_type dt on dt.id = d.device_type_id
                                        where d.id = @id";
                    using (var command = new MySqlCommand(query, connection))
                    {
                        command.Parameters.AddWithValue("@id", deviceId);

                        using (var reader = command.ExecuteReader())
                        {
                            if (reader.Read())
                            {
                                Device = new Device
                                {
                                    DeviceId = Convert.ToInt32(reader["id"]),
                                    DeviceBrand = reader["brand"].ToString(),
                                    DeviceTypeName = reader["device_type_name"].ToString(),
                                    DeviceTypeId = Convert.ToInt32(reader["device_type_id"]),
                                    DeviceModel = reader["model"].ToString(),
                                    DeviceRelease = reader["release_year"].ToString()
                                };
                            }
                        }
                    }

                    string deviceTypeQuery = "select id, name from device_type";

                    using(var command2 = new MySqlCommand(deviceTypeQuery, connection))
                    {
                        using(var reader = command2.ExecuteReader())
                        {
                            while (reader.Read())
                            {
                                Device_Type.Add(new Device_Type
                                {
                                    DeviceTypeId = Convert.ToInt32(reader["id"]),
                                    DeviceTypeName = reader["name"].ToString(),
                                });
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }
    }


    public class Client
    {
        public int ClientId {  get; set; }
        public string ClientName { get; set; }
        public string ClientAddress { get; set; }
        public string ClientPhone {  get; set; }
        public string ClientEmail { get; set; }
        public bool ClientActive { get; set; }

    }


    public class Device
    {
        public int DeviceId { get; set; }
        public string DeviceBrand { get; set; }
        public string DeviceTypeName { get; set; }
        public int DeviceTypeId { get; set; }
        public string DeviceModel { get; set; }
        public string DeviceRelease { get; set; }

    }

    public class Device_Type
    {
        public int DeviceTypeId { get; set; }
        public string DeviceTypeName { get; set; }
    }
}
