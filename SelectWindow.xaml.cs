using MySqlConnector;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Shapes;
using System.Xml.Linq;

namespace ServiceProject
{
    /// <summary>
    /// Interaction logic for SelectWindow.xaml
    /// </summary>
    public partial class SelectWindow : Window
    {
        public ObservableCollection<SelectData> Data { get; set; }
        public ObservableCollection<DeviceTypes> Types { get; set; }
        public SelectedData Selected { get; set; }


        public SelectWindow(string x)
        {
            InitializeComponent();

            Data = new ObservableCollection<SelectData>();
            Types = new ObservableCollection<DeviceTypes>();




            if (x == "D")
            {
                FetchDevices("x");
                FetchDeviceTypes();
            } else if (x == "T")
            {
                FetchTechnician();
                SelectWindowDeviceModelSearch.Visibility = Visibility.Collapsed;
                SelectWindowDeviceTypeSearch.Visibility = Visibility.Collapsed;
                SelectWindowDeviceYearSearch.Visibility = Visibility.Collapsed;
                SelectWindowDeviceBtn.Visibility = Visibility.Collapsed;
                SelectWindowDeviceYearSearchCheckBox.Visibility = Visibility.Collapsed;
            }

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

        public void SelectFunction(object sender, MouseButtonEventArgs e)
        {
            if (SelectWindowList.SelectedItem is SelectData s)
            {
                Selected = new SelectedData
                {
                    SelectedId = s.SelectId,
                    SelectedName = s.SelectName
                };
                DialogResult = true;
            }

        }

        public void FetchDevices(string x)
        {
            try
            {
                Data.Clear();
                using (var connection = Database.GetConnection())
                {
                    connection.Open();

                    string query = "select id, model from devices ";
                    if(x != "x" && x != "")
                    {
                        query += x;
                    }

                    using (var command = new MySqlCommand(query, connection))
                    {

                        using (var reader = command.ExecuteReader())
                        {
                            while (reader.Read())
                            {

                                Data.Add(new SelectData
                                {
                                    SelectId = Convert.ToInt32(reader["id"]),
                                    SelectName = reader["model"].ToString()
                                });


                            }
                        }
                    }
                }

            }
            catch (Exception er)
            {
                MessageBox.Show(er.Message);
            }
        }
        
        private void FetchDeviceTypes()
        {
            try
            {
                using (var connection = Database.GetConnection())
                {
                    connection.Open();

                    string query = "select id,name from device_type";

                    using(var command = new MySqlCommand(query, connection))
                    {
                        using(var reader = command.ExecuteReader())
                        {
                            while (reader.Read())
                            {
                                Types.Add(new DeviceTypes
                                {
                                    DeviceTypedId = Convert.ToInt32(reader["id"]),
                                    DeviceTypeName = reader["name"].ToString()
                                });
                            }
                        }
                    }
                }


            }catch (Exception er)
            {
                MessageBox.Show(er.Message);
            }
        }

        public void FetchTechnician()
        {
            try
            {
                Data.Clear();
                using (var connection = Database.GetConnection())
                {
                    connection.Open();

                    string query = "select id, name from users where role_id = 1 ";

                    using (var command = new MySqlCommand(query, connection))
                    {

                        using (var reader = command.ExecuteReader())
                        {
                            while (reader.Read())
                            {

                                Data.Add(new SelectData
                                {
                                    SelectId = Convert.ToInt32(reader["id"]),
                                    SelectName = reader["name"].ToString(),
                                });


                            }
                        }
                    }
                }

            }
            catch (Exception er)
            {
                MessageBox.Show(er.Message);
            }
        }


        private void SearchForDevices(object sender, RoutedEventArgs e)
        {
            var type = SelectWindowDeviceTypeSearch.SelectedItem as DeviceTypes;
            int typeId = 0;
            string model = SelectWindowDeviceModelSearch.Text;
            string year = SelectWindowDeviceYearSearch.Text;

            bool? isChecked = SelectWindowDeviceYearSearchCheckBox.IsChecked;

            string whereClause = "";

            if(isChecked == true )
            {
                AddNewDevice();
                return;
            }
            if (type != null)
            {
                typeId = type.DeviceTypedId;

                whereClause += " where device_type_id = " + typeId;
            }
            if(!string.IsNullOrEmpty(model) && model != "Search for model")
            {
                whereClause += typeId == 0 ? "where model like '%" + model + "%'" : " and model like '%" + model + "%'";
            }

            if(!string.IsNullOrEmpty(year) && year != "Search for the year")
            {
                if(typeId == 0 || string.IsNullOrEmpty(model) || model == "Search for model")
                {
                    whereClause += "where release_year =" + year;

                }
                else
                {
                    whereClause += " and release_year = " + year; ;

                }

            }


            FetchDevices(whereClause);

        }

        private void AddNewDevice()
        {
            var type = SelectWindowDeviceTypeSearch.SelectedItem as DeviceTypes;
            int typeId = 0;
            string model = SelectWindowDeviceModelSearch.Text;
            string brand = SelectWindowDeviceBrandSearch.Text;
            string yearT = SelectWindowDeviceYearSearch.Text;
            int year = 0;

            if (SelectWindowDeviceYearSearchCheckBox.IsChecked != true)
            {
                return;
            }
            if (type == null)
            {
                MessageBox.Show("Please select a type");
                return;
            }
            if (string.IsNullOrEmpty(model) || model == "Search for model")
            {
                MessageBox.Show("Please type a model");
                return;
            }
            if (string.IsNullOrEmpty(brand) || brand == "Search for model")
            {
                MessageBox.Show("Please type a brand");
                return;
            }
            typeId = type.DeviceTypedId;

            int.TryParse(yearT, out year);


            try
            {
                using(var connection = Database.GetConnection())
                {
                    connection.Open();

                    var insert = "insert into devices (brand, device_type_id, model, release_year) values (@brand,@deviceTypeId,@model,@year)";

                    using(var command = new MySqlCommand(insert, connection))
                    {
                        command.Parameters.AddWithValue("@brand", brand);
                        command.Parameters.AddWithValue("@deviceTypeId", typeId);
                        command.Parameters.AddWithValue("@model", model);
                        command.Parameters.AddWithValue("@year", year);

                        int rowsAffected = command.ExecuteNonQuery();

                        if(rowsAffected == 0)
                        {
                            MessageBox.Show("The save has not been succesful");
                        }
                    }
                }

                FetchDevices("x");

                SelectWindowDeviceTypeSearch.SelectedItem = "";
                SelectWindowDeviceModelSearch.Text = "";
                SelectWindowDeviceBrandSearch.Text = "";
                SelectWindowDeviceYearSearch.Text = "";
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

    }


    public class SelectData
    {
        public int SelectId { get; set; }
        public string SelectName { get; set; }

    }

    public class SelectedData 
    {
        public int SelectedId { get; set; }
        public string SelectedName { get; set; }
    }

    public class DeviceTypes
    {
        public int DeviceTypedId { get; set; }
        public string DeviceTypeName { get; set; }
    }
}
