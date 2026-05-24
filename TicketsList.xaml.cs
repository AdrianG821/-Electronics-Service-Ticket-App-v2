using MySqlConnector;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Data;
using System.Linq;
using System.Net.NetworkInformation;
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

namespace ServiceProject
{
    /// <summary>
    /// Interaction logic for TicketsList.xaml
    /// </summary>
    public partial class TicketsList : Page
    {
        public ObservableCollection<Ticket> Ticket { get; set; }
        public ObservableCollection<Priorities> PriorityList { get; set; }
        public ObservableCollection<Technicians> TechnicianList { get; set; }
        public ObservableCollection<Statuses> StatusList { get; set; }

        static bool technicianMouseEnter = false;
        bool statusMouseEnter = false;
        bool priorityMouseEnter = false;


        public TicketsList()
        {
            InitializeComponent();

            //if (!CheckToken())
            //    return;

            technicianMouseEnter = false;
            statusMouseEnter = false;
            priorityMouseEnter = false;

            Ticket = new ObservableCollection<Ticket>();

            PriorityList = new ObservableCollection<Priorities>();
            TechnicianList = new ObservableCollection<Technicians>();
            StatusList = new ObservableCollection<Statuses>();

            TechnicianList.Add(new Technicians
            {
                TechnicianId = 0,
                TechnicianName = "ALL TECHNICIANS"
            });
            ListTehnicianComboBox.SelectedIndex = 0;

            PriorityList.Add(new Priorities
            {
                PriorityId = 0,
                PriorityName = "ALL PRIORITIES"
            });
            ListPriorityComboBox.SelectedIndex = 0;

            StatusList.Add(new Statuses
            {
                StatusId = 0,
                StatusName = "ALL STATUSES"
            });
            ListStatusComboBox.SelectedIndex = 0;



            ListStartDatePicker.SelectedDate = DateTime.Now;
            ListEndDatePicker.SelectedDate = DateTime.Now;

            FetchTickets(0, DateTime.Now.ToString("yyyy-MM-dd"), DateTime.Now.AddDays(1).ToString("yyyy-MM-dd"),"0", "",0, 0);

            this.DataContext = this;
        }

        public void AddNewTicket(object sender, RoutedEventArgs e)
        {
            NavigationService.Navigate(new TicketsDetails(0));
        }

        public void SelectTicket(object sender, RoutedEventArgs e)
        {
            if (ListViewTicket.SelectedItem is Ticket selectedTicket)
            {
                int id = selectedTicket.TicketId;

                NavigationService.Navigate(new TicketsDetails(id));

            }
        }
        public void SearchTickets(object sender, RoutedEventArgs e)
        {

            //DateTime date = (DateTime)ListStartDatePicker.SelectedDate;
            //MessageBox.Show(date.ToString());

            int technicianId = Convert.ToInt32(ListTehnicianComboBox.SelectedValue);
            DateTime? startDate = ListStartDatePicker.SelectedDate;
            DateTime? endDate = ListEndDatePicker.SelectedDate;
            string ticketId = ListIdTxtBox.Text;
            string clientsPhone = ListPhoneNumberTxtBox.Text;
            int status = Convert.ToInt32(ListStatusComboBox.SelectedValue);
            int priority = Convert.ToInt32(ListPriorityComboBox.SelectedValue);

            if (startDate == null)
            {
                MessageBox.Show("No start date selected");
                return;
            }


            if (endDate == null)
            {
                MessageBox.Show("No end date selected");
                return;
            };

            string startDateS = startDate.Value.Date.ToString("yyyy-MM-dd");
            string endDateS = endDate.Value.Date.AddDays(1).ToString("yyyy-MM-dd");

            //MessageBox.Show("Start Date  " + startDate.Value.Date.ToString("yyyy-MM-dd"));
            //MessageBox.Show("EndDate " + startDate.Value.Date.ToString("yyyy-MM-dd"));

            //MessageBox.Show(clientsPhone);

            FetchTickets(technicianId, startDateS, endDateS, ticketId, clientsPhone, status, priority);
        }

        public bool CheckToken()
        {
            if (!SessionManager.SessionValid())
            {
                SessionManager.ClearSession();

                Application.Current.Dispatcher.BeginInvoke(new Action(() =>
                {
                    var mainWindow = Application.Current.MainWindow as MainWindow;
                    mainWindow?.MainFrame.Navigate(new LoginPage());
                }));

                return false;
            }

            return true;
        }

        public void FetchTickets(int technicianId, string startDate, string endDate, string ticketIdS, string phone, int statusId, int priorityId)
        {
            int ticketId;

            if(int.TryParse(ticketIdS, out ticketId))
            {

            } else
            {
                ticketId = 0;
            }


            try
            {
                Ticket.Clear();
                using(var connection = Database.GetConnection())
                {
                    connection.Open();

                    //string query = @"select t.id as id, d.model as model, u.name as name, s.name as status,  t.created_at as created, c.phone_number as phone from tickets t
	                   //                     join devices d on d.id = t.device_id
                    //                        join users u on u.id = t.technician_id
	                   //                     join statuses s on s.id = t.status_id
                    //                        join clients c on c.id = t.client_id ";

                    

                    using (var command = new MySqlCommand("fetch_Tickets", connection))
                    {
                        command.CommandType = CommandType.StoredProcedure;

                        command.Parameters.AddWithValue("@tehnicianId", technicianId);
                        command.Parameters.AddWithValue("@startDate", startDate);
                        command.Parameters.AddWithValue("@endDate", endDate);
                        command.Parameters.AddWithValue("@ticketId", ticketId); 
                        command.Parameters.AddWithValue("@clientPhone", phone);
                        command.Parameters.AddWithValue("@status", statusId);
                        command.Parameters.AddWithValue("@priority", priorityId);


                        using (var reader = command.ExecuteReader()) 
                        {
                            while (reader.Read()) 
                            {
                                Ticket.Add(new Ticket
                                {
                                    TicketId = Convert.ToInt32(reader["id"]),
                                    TicketModel = reader["model"].ToString(),
                                    TicketTehnician = reader["name"].ToString(),
                                    TicketStatus = reader["status"].ToString(),
                                    TicketDateOfArrival = reader["created"].ToString(),
                                    TicketPhoneNumber = reader["phone"].ToString()
                                }); 
                            }
                        }

                    }
                }

            } catch (Exception er)
            {

            }
        }

        public void FetchTechnicians(object sender, MouseEventArgs e)
        {
            if(technicianMouseEnter == true)
            {
                return;
            }
            try
            {
                TechnicianList.Clear();

                TechnicianList.Add(new Technicians
                {
                    TechnicianId = 0,
                    TechnicianName = "ALL TECHNICIANS"
                });

                ListTehnicianComboBox.SelectedIndex = 0;


                using (var connection = Database.GetConnection())
                {
                    connection.Open();

                    string query = "select id,name from users where role_id = 1";

                    using(var command = new MySqlCommand(query, connection))
                    {
                        using(var  reader = command.ExecuteReader())
                        {
                            while (reader.Read())
                            {
                                TechnicianList.Add(new Technicians
                                {
                                    TechnicianId = Convert.ToInt32(reader["id"]),
                                    TechnicianName = reader["name"].ToString(),
                                });
                            }
                        }
                    }
                }
            } catch(Exception er)
            {
                MessageBox.Show(er.Message);
            }

            technicianMouseEnter = true;
        }

        public void FetchStatuses(object sender, MouseEventArgs e)
        {
            if (statusMouseEnter == true)
            {
                return;
            }
            try
            {
                StatusList.Clear();

                StatusList.Add(new Statuses
                {
                    StatusId = 0,
                    StatusName = "ALL STATUSES"
                });
                ListStatusComboBox.SelectedIndex = 0;

                using (var connection = Database.GetConnection())
                {
                    connection.Open();

                    string query = "select id,name from statuses";

                    using (var command = new MySqlCommand(query, connection))
                    {
                        using (var reader = command.ExecuteReader())
                        {
                            while (reader.Read())
                            {
                                StatusList.Add(new Statuses
                                {
                                    StatusId = Convert.ToInt32(reader["id"]),
                                    StatusName = reader["name"].ToString()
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

            statusMouseEnter = true;
        }

        public void FetchPriorities(object sender, MouseEventArgs e)
        {
            if (priorityMouseEnter == true)
            {
                return;
            }
            try
            {
                PriorityList.Clear();


                PriorityList.Add(new Priorities
                {
                    PriorityId = 0,
                    PriorityName = "ALL PRIORITIES"
                });
                ListPriorityComboBox.SelectedIndex = 0;

                using (var connection = Database.GetConnection())
                {
                    connection.Open();

                    string query = "select id,name from priorities where active= 1";

                    using (var command = new MySqlCommand(query, connection))
                    {
                        using (var reader = command.ExecuteReader())
                        {
                            while (reader.Read())
                            {
                                PriorityList.Add(new Priorities
                                {
                                    PriorityId = Convert.ToInt32(reader["id"]),
                                    PriorityName = reader["name"].ToString()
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

            priorityMouseEnter = true;
        }
    }

    public class Ticket
    {
        public int TicketId { get; set; }
        public string TicketModel { get; set; }
        public string TicketTehnician { get; set; }
        public string TicketStatus { get; set; }
        public string TicketDateOfArrival { get; set; }
        public string TicketPhoneNumber { get; set; }

    }

    public class Statuses
    {
        public int StatusId { get; set; }
        public string StatusName { get; set; }

    }

    public class Priorities
    {
        public int PriorityId { get; set; }
        public string PriorityName { get; set; }

    }

    public class Technicians
    {
        public int TechnicianId { get; set; }
        public string TechnicianName { get; set; }

    }
}
