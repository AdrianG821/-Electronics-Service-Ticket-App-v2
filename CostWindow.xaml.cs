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
using System.Xml.Linq;

namespace ServiceProject
{
    /// <summary>
    /// Interaction logic for CostWindow.xaml
    /// </summary>
    public partial class CostWindow : Window
    {
        public ObservableCollection<CostsListDb> CostsDb { get; set; }
        public SelectedCost SelectedCost { get; set; }


        public CostWindow()
        {
            InitializeComponent();

            CostsDb = new ObservableCollection<CostsListDb>();

            FetchCosts("x");

            this.DataContext = this;
        }

        public void FetchCosts(string x)
        {
            string clause = x;
            string limitClause = "limit @limit";
            int limit = 50;
            try
            {
                CostsDb.Clear();
                using (var connection = Database.GetConnection())
                {
                    connection.Open();

                    string query = "select id, name, cost from costs_catalog  ";

                    if(x != "x")
                    {
                        query += clause;
                    }

                    query += limitClause;


                    using (var command = new MySqlCommand(query, connection))
                    {
                        command.Parameters.AddWithValue("@limit", limit);


                        using (var reader = command.ExecuteReader())
                        {
                            while (reader.Read())
                            {
                                CostsDb.Add(new CostsListDb
                                {
                                    CostId = Convert.ToInt32(reader["id"]),
                                    CostName = reader["name"].ToString(),
                                    CostCost = Convert.ToDecimal(reader["cost"])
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

        private void SearchCost(object sender, RoutedEventArgs e)
        {
            bool? isChecked = AddCostsCheckBox.IsChecked;

            if(isChecked == true)
            {
                AddService();
            }
            string costName = CostWServiceNameTxtBox.Text;
            bool costNameTyped = false;
            string costText = CostWPriceAmountTxtBox.Text;
            bool costAmountTyped = false;
            decimal cost;

            if (!string.IsNullOrEmpty(costName))
            {
                costNameTyped = true;
            }

            if (decimal.TryParse(costText, out cost))
            {
                costAmountTyped = true;
            }

            if (costNameTyped && costAmountTyped)
            {
                FetchCosts($"where name like '%{costName}%' and cost = {cost} ");
                return;
            } else if (costNameTyped)
            {
                FetchCosts($"where name like '%{costName}%' ");
                return;

            } else if(costAmountTyped)
            {
                FetchCosts($"where cost = {cost} ");
                return;
            }

            FetchCosts("x");

        }


        public void AddService()
        {
            string service = CostWServiceNameTxtBox.Text;
            string costText = CostWPriceAmountTxtBox.Text;
            double cost;

            if (!double.TryParse(costText, out cost))
            {
                MessageBox.Show("Please put a valid price on the cost");
                return;
            }

            try
            {
                using(var connection = Database.GetConnection())
                {
                    connection.Open();

                    string insert = "insert into costs_catalog(name,cost) values (@name, @cost)";

                    using(var command  = new MySqlCommand(insert, connection))
                    {
                        command.Parameters.AddWithValue("@name", service);
                        command.Parameters.AddWithValue("@cost", cost);


                        int rowsAffected = command.ExecuteNonQuery();

                        if(rowsAffected == 0)
                        {
                            MessageBox.Show("Insert failed");
                        }
                    }

                    CostWServiceNameTxtBox.Clear();
                    CostWPriceAmountTxtBox.Clear();

                    FetchCosts("x");
                }

            }catch(Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }


        public void SelectFunction(object sender, RoutedEventArgs e)
        {
            if (SelectCostsListView.SelectedItem is CostsListDb item)
            {
                SelectedCost = new SelectedCost
                {
                    SelectedId = item.CostId,
                };

                DialogResult = true;
            }
        }
    }


    public class CostsListDb
    {
        public int CostId { get; set; }
        public string CostName { get; set; }
        public decimal CostCost { get; set; }
    }

    public class SelectedCost
    {
        public int SelectedId { get; set; }

    }


}
