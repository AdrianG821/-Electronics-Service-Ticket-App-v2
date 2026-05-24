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

namespace ServiceProject
{
    /// <summary>
    /// Interaction logic for TicketsDetails.xaml
    /// </summary>
    public partial class TicketsDetails : Page
    {
        public ObservableCollection<Payment> Payment { get; set; }
        public ObservableCollection<Priority> Priority { get; set; }
        public ObservableCollection<Pickup> Pickup { get; set; }
        public ObservableCollection<Status> Status { get; set; }
        public ObservableCollection<Comments> Comments { get; set; }
        public ObservableCollection<CostsList> Costs { get; set; }
        public TicketDb Ticket { get; set; }

        bool loaded = false;

        int technicianId = 0;
        string technicianName = "x";

        int deviceId = 0;
        string deviceName = "x";

        int clientId = 0;
        string clientName = "x";

        decimal totalCost = 0;
        

        public TicketsDetails(int x)
        {
            InitializeComponent();


            if (!CheckToken())
                return;

            Payment = new ObservableCollection<Payment>();
            Priority = new ObservableCollection<Priority>();
            Pickup = new ObservableCollection<Pickup>();
            Status = new ObservableCollection<Status>();
            Comments = new ObservableCollection<Comments>();
            Costs = new ObservableCollection<CostsList>();

            FetchStatuses();
            FetchPriorities();
            FetchPickup();
            FetchPayments();


            //Comments.Add(new Comments
            //{
            //    CommentsName = "ADRIAN BELEAUA",
            //    CommentsCreation = DateTime.Now,
            //    CommentsDescription = "Difuzorul nu este spart, este sparta carcasa difuzorului"
            //});

            DetailsTotalCostTxtBlock.Text = totalCost.ToString();

            if (x != 0)
            {
                FetchTicket(x);
                loaded = true;
                DetailsAddTicketBtn.Visibility = Visibility.Collapsed;
                FetchCosts();
                FetchComments();
            }
            else
            {
                DetailsUpdateTicketBtn.Visibility = Visibility.Collapsed;
            }


            if (!loaded)
            {
                DetailsCostsListBox.Visibility = Visibility.Collapsed;
                DetailsAddCostBtn.Visibility = Visibility.Collapsed;
                DetailsCommentTxtBox.Visibility = Visibility.Collapsed;
                DetailsAddCommentBtn.Visibility = Visibility.Collapsed;
                DetailsCommentsListBox.Visibility = Visibility.Collapsed;

                DetailsStatusComboBox.Visibility = Visibility.Hidden;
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

        private void BackToListFunction(object sender,RoutedEventArgs e)
        {
            NavigationService.Navigate(new TicketsList());
        }


        private void SelectDevice(object sender, RoutedEventArgs e)
        {
            SelectWindow window = new SelectWindow("D");
            bool? temp = window.ShowDialog();


            if(temp != true || window.Selected == null)
            {
                MessageBox.Show("No device selected!");
                return;
            }

            deviceId = window.Selected.SelectedId;
            deviceName = window.Selected.SelectedName;

            DetailsDeviceSelectedTxtBlock.Text = deviceName;
            DetailsDeviceBtn.Visibility = Visibility.Collapsed;

            //MessageBox.Show(deviceName);

        }

        private void SelectTechnician(object sender, RoutedEventArgs e)
        {
            SelectWindow window = new SelectWindow("T");
            bool? temp = window.ShowDialog();


            if (temp != true || window.Selected == null)
            {
                MessageBox.Show("No technician selected!");
                return;
            }

            technicianId = window.Selected.SelectedId;
            technicianName = window.Selected.SelectedName;

            DetailsTechnicianSelectedTxtBlock.Text = technicianName;
            DetailsTehnicianBtn.Visibility = Visibility.Collapsed;

            //MessageBox.Show(technicianName);
        }

        private void SelectClient(object sender, RoutedEventArgs e)
        {
            ClientsWindow window = new ClientsWindow();
            bool? temp = window.ShowDialog();

            if(temp != true || window.Clients == null)
            {
                MessageBox.Show("Client not selected");
                return;
            }
            clientId = window.SelectedClient.SelectedId;
            clientName = window.SelectedClient.SelectedName;

            DetailsClientSelectedTxtBlock.Text = window.SelectedClient.SelectedName;
            DetailsClientBtn.Visibility = Visibility.Collapsed;


        }



        private void AddComment(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrEmpty(Ticket.TicketId.ToString()))
            {
                MessageBox.Show("The ticket doesnt have an id");
                return;
            }

            if (string.IsNullOrEmpty(SessionManager.CurrentSession.id.ToString()))
            {
                MessageBox.Show("You are not logged in");
                NavigationService.Navigate(new LoginPage());
                return;
            }
            if(string.IsNullOrEmpty(DetailsCommentTxtBox.Text) || DetailsCommentTxtBox.Text == "Comments")
            {
                return;
            }
            int userId = SessionManager.CurrentSession.id;
            int ticketId = Ticket.TicketId;
            string description = DetailsCommentTxtBox.Text;

            try
            {
                using(var connection = Database.GetConnection())
                {
                    connection.Open();

                    string insert = "insert into comments (ticket_id, user_id, description) values (@ticketId, @userId, @desc)";

                    using (var command = new MySqlCommand(insert,connection))
                    {
                        command.Parameters.AddWithValue("@ticketId", ticketId);
                        command.Parameters.AddWithValue("@userId", userId);
                        command.Parameters.AddWithValue("@desc", description);

                        int rowsAffected = command.ExecuteNonQuery();

                        if(rowsAffected == 0)
                        {
                            MessageBox.Show("Adding the comment failed!");
                            return;
                        }
                        DetailsCommentTxtBox.Text = "";
                        FetchComments();
                    }
                }

            } catch(Exception er)
            {

            }
        }
        private void CalculateTotal()
        {
            totalCost = 0;
            foreach (var c in Costs)
            {
                totalCost += c.CostAmount;
            }
        }

        private void FetchComments()
        {
            try
            {
                Comments.Clear();
                using(var connection = Database.GetConnection())
                {
                    connection.Open();

                    string query = @"select u.name as name, c.description as description, c.created_at as created from comments c
                                            join users u on u.id = c.user_id
                                            where ticket_id = @ticketId";
                    using(var command =  new MySqlCommand(query,connection))
                    {
                        command.Parameters.AddWithValue("@ticketId", Ticket.TicketId);

                        using(var reader = command.ExecuteReader())
                        {
                            while (reader.Read())
                            {
                                Comments.Add(new Comments
                                {
                                    CommentsName = reader["name"].ToString(),
                                    CommentsDescription = reader["description"].ToString(),
                                    CommentsCreation = (DateTime)reader["created"]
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

        private void FetchCosts()
        {
            int ticketId = Ticket.TicketId;
            if(ticketId == 0)
            {
                MessageBox.Show("Ticket not loaded");
                return;
            }
            try
            {
                Costs.Clear();
                using (var connection = Database.GetConnection())
                {
                    connection.Open();

                    string query = @"select tc.id as id, cc.name as name, tc.applied_cost as cost from ticket_costs tc
	                                    join costs_catalog cc on cc.id = tc.cost_id where 
                                        tc.ticket_id = @ticketId";

                    using(var command = new MySqlCommand(query, connection))
                    {
                        command.Parameters.AddWithValue("@ticketId", ticketId);

                        using (var reader = command.ExecuteReader())
                        {
                            while (reader.Read())
                            {
                                Costs.Add(new CostsList
                                {
                                    CostId = Convert.ToInt32(reader["id"]),
                                    CostsName = reader["name"].ToString(),
                                    CostAmount = Convert.ToDecimal(reader["cost"])
                                });
                            }
                        }
                    }
                }
                CalculateTotal();
                DetailsTotalCostTxtBlock.Text = totalCost.ToString();

            }
            catch (Exception er)
            {
                MessageBox.Show(er.Message);
            }
        }

        private void DeleteCost(object sender, RoutedEventArgs e)
        {
            MessageBoxResult result = MessageBox.Show("Are you sure you want to delete this cost?", "Confirmation",MessageBoxButton.YesNo, MessageBoxImage.Question);

            int deletedId ;

            if (DetailsCostsListBox.SelectedItem is CostsList selectedCost)
            {
                deletedId = selectedCost.CostId;


            }
            else
            {
                return;
            }

            if (result == MessageBoxResult.No)
            {
                return;
            }

            try
            {
                using(var connection =Database.GetConnection())
                {
                    connection.Open();

                    string delete = "delete from ticket_costs where id = @id";

                    using(var command =  new MySqlCommand(delete, connection))
                    {
                        command.Parameters.AddWithValue("@id", deletedId);

                        int rowsAffected = command.ExecuteNonQuery();

                        if(rowsAffected == 0)
                        {
                            MessageBox.Show("Failed to delete the cost");
                        }

                    }
                }

                FetchCosts();
            }
            catch(Exception er)
            {
                MessageBox.Show(er.Message);
            }
        }

        private void AddCost(object sender, RoutedEventArgs e)
        {
            CostWindow costWindow = new CostWindow();
            bool? temp = costWindow.ShowDialog();


            if (temp != true || costWindow.SelectedCost == null)
            {
                MessageBox.Show("No cost selected!");
                return;
            }
            int costId = costWindow.SelectedCost.SelectedId;
            int ticketId = Ticket.TicketId;
            int userId = SessionManager.CurrentSession.id;


            try
            {
                using( var connection =Database.GetConnection())
                {
                    connection.Open();

                    string insert = "insert into ticket_costs (ticket_id, cost_id, user_id, applied_cost) values (@ticketId,@costId,@userId,(select cost from costs_catalog where id = @costId))";

                    using(var command = new MySqlCommand(insert, connection))
                    {
                        command.Parameters.AddWithValue("@ticketId", ticketId);
                        command.Parameters.AddWithValue("@costId", costId);
                        command.Parameters.AddWithValue("@userId", userId);

                        int rowsAffected = command.ExecuteNonQuery();

                        if( rowsAffected == 0)
                        {
                            MessageBox.Show("The cost has not been added");
                        }
                    }

                    FetchCosts();
                }

            }catch(Exception err)
            {
                MessageBox.Show(err.Message);
            }
        }

        private void FetchStatuses()
        {
            try
            {
                using (var connection = Database.GetConnection())
                {
                    connection.Open();

                    string query = "select id, name from statuses where active = 1";

                    using(var command = new MySqlCommand(query, connection))
                    {
                        using(var reader = command.ExecuteReader())
                        {
                            while (reader.Read())
                            {
                                Status.Add(new Status
                                {
                                    StatusId = Convert.ToInt32(reader["id"]),
                                    StatusName = reader["name"].ToString()
                                });
                            }
                        }
                    }
                }

            } catch(Exception e)
            {
                MessageBox.Show(e.Message);
            }
        }

        private void FetchPriorities()
        {
            try
            {
                using (var connection = Database.GetConnection())
                {
                    connection.Open();

                    string query = "select id, name from priorities where active = 1";

                    using (var command = new MySqlCommand(query, connection))
                    {
                        using (var reader = command.ExecuteReader())
                        {
                            while (reader.Read())
                            {
                                Priority.Add(new Priority
                                {
                                    PriorityId = Convert.ToInt32(reader["id"]),
                                    PriorityName = reader["name"].ToString()
                                });
                            }
                        }
                    }
                }

            }
            catch (Exception e)
            {
                MessageBox.Show(e.Message);
            }
        }


        private void FetchPickup()
        {
            try
            {
                using (var connection = Database.GetConnection())
                {
                    connection.Open();

                    string query = "select id, name from pickup_methods where active = 1";

                    using (var command = new MySqlCommand(query, connection))
                    {
                        using (var reader = command.ExecuteReader())
                        {
                            while (reader.Read())
                            {
                                Pickup.Add(new Pickup
                                {
                                    PickupId = Convert.ToInt32(reader["id"]),
                                    PickupName = reader["name"].ToString()
                                });
                            }
                        }
                    }
                }

            }
            catch (Exception e)
            {
                MessageBox.Show(e.Message);
            }
        }


        private void FetchPayments()
        {
            try
            {
                using (var connection = Database.GetConnection())
                {
                    connection.Open();

                    string query = "select id, name from payments_methods where active = 1";

                    using (var command = new MySqlCommand(query, connection))
                    {
                        using (var reader = command.ExecuteReader())
                        {
                            while (reader.Read())
                            {
                                Payment.Add(new Payment
                                {
                                    PaymentId = Convert.ToInt32(reader["id"]),
                                    PaymentName = reader["name"].ToString()
                                });
                            }
                        }
                    }
                }

            }
            catch (Exception e)
            {
                MessageBox.Show(e.Message);
            }
        }

        private void FetchTicket(int i)
        {
            try
            {
                using(var  connection = Database.GetConnection())
                {
                    connection.Open();

                    string query = @"select id, internal_code, device_id, serial_number,problem_description, 
                                            technician_id, client_id, priority_id , status_id, payment_method_id, 
                                            form_of_pickup_id from tickets where id = @id";

                    using (var command = new MySqlCommand(query, connection))
                    {
                        command.Parameters.AddWithValue("@id", i);

                        using(var reader = command.ExecuteReader())
                        {
                            if (reader.Read())
                            {
                                Ticket = new TicketDb
                                {
                                    TicketId = Convert.ToInt32(reader["id"]),
                                    TicketInternalCode = reader["internal_code"].ToString(),
                                    TicketSerialNumber = reader["serial_number"].ToString(),
                                    TicketProblemDesc = reader["problem_description"].ToString(),
                                    TicketStatus = Convert.ToInt32(reader["status_id"]),
                                    TicketPriority = Convert.ToInt32(reader["priority_id"]),
                                    TicketDevice = Convert.ToInt32(reader["device_id"]),
                                    TicketClient = Convert.ToInt32(reader["client_id"]),
                                    TicketPayment = Convert.ToInt32(reader["payment_method_id"]),
                                    TicketPickup = Convert.ToInt32(reader["form_of_pickup_id"]),
                                    TicketTechnician = Convert.ToInt32(reader["technician_id"]),
                                };
                            }
                        }

                    }

                    clientId = Ticket.TicketClient;
                    technicianId = Ticket.TicketTechnician;
                    deviceId = Ticket.TicketDevice;


                    string queryClient = "select name from clients where id = @id";
                    using (var command2 = new MySqlCommand(queryClient, connection))
                    {
                        command2.Parameters.AddWithValue("@id", clientId);

                        using (var reader2 = command2.ExecuteReader())
                        {
                            if (reader2.Read())
                            {
                                clientName = reader2["name"].ToString();

                                DetailsClientSelectedTxtBlock.Text = clientName;
                                DetailsClientBtn.Visibility = Visibility.Collapsed;
                            }
                        }
                    }

                    string queryTechnician = "select name from users where id = @id";
                    using (var command3 = new MySqlCommand(queryTechnician, connection))
                    {
                        command3.Parameters.AddWithValue("@id", technicianId);

                        using (var reader3 = command3.ExecuteReader())
                        {
                            if (reader3.Read())
                            {
                                technicianName = reader3["name"].ToString();

                                DetailsTechnicianSelectedTxtBlock.Text = technicianName;
                                DetailsTehnicianBtn.Visibility = Visibility.Collapsed;
                            }
                        }
                    }

                    string queryDevice = "select model from devices where id = @id";
                    using (var command4 = new MySqlCommand(queryDevice, connection))
                    {
                        command4.Parameters.AddWithValue("@id", deviceId);

                        using (var reader4 = command4.ExecuteReader())
                        {
                            if (reader4.Read())
                            {
                                deviceName = reader4["model"].ToString();
                                DetailsDeviceSelectedTxtBlock.Text = deviceName;
                                DetailsDeviceBtn.Visibility = Visibility.Collapsed;
                            }
                        }
                    }

                }

            } catch (Exception e)
            {
                MessageBox.Show(e.Message);
            }
        }


        private void AddTicket(object sender, RoutedEventArgs e)
        {
            if (DetailsPaymentComboBox.SelectedValue == null)
            {
                MessageBox.Show("Please select a payment type");
                return;
            }
            var payment = DetailsPaymentComboBox.SelectedItem as Payment;
            int payment_id = Convert.ToInt32(payment.PaymentId);


            if (DetailsPickupComboBox.SelectedValue == null)
            {
                MessageBox.Show("Please select a pickup method");
                return;
            }
            var pickup = DetailsPickupComboBox.SelectedItem as Pickup;
            int pickup_id = Convert.ToInt32(pickup.PickupId);


            if (DetailsPriorityComboBox.SelectedValue == null)
            {
                MessageBox.Show("Please select a priority");
                return;
            }
            var priority = DetailsPriorityComboBox.SelectedItem as Priority;
            int priority_id = priority.PriorityId;


            string serial = DetailsSerialCodeTxtBox.Text ?? null;
            string internalCode = DetailsInternalCodeTxtBox.Text ?? null;
            string problem = DetailsProblemTxtBox.Text;

            if (string.IsNullOrEmpty(problem))
            {
                MessageBox.Show("Please give some details about the ticket");
                return;
            }

            if (deviceId == 0)
            {
                MessageBox.Show("No device selected");
                return;
            }else if (technicianId == 0)
            {
                MessageBox.Show("No technician selected");
                return;

            } else if(clientId == 0)
            {
                MessageBox.Show("No client selected");
                return;
            }
              
            try
            {
                using (var connection = Database.GetConnection())
                {
                    connection.Open();

                    string insert = @"insert into tickets 
                                    (internal_code, device_id, serial_number,problem_description, technician_id, client_id, priority_id , status_id, payment_method_id, form_of_pickup_id)
	                                values (@internalCode, @deviceId, @serial, @problem, @technicianId, @clientId, @priorityId, 1, @paymentId, @pickup_id);";

                    using (var command = new MySqlCommand(insert, connection))
                    {
                        command.Parameters.AddWithValue("@internalCode", internalCode);
                        command.Parameters.AddWithValue("@deviceId", deviceId);
                        command.Parameters.AddWithValue("@serial", serial);
                        command.Parameters.AddWithValue("@problem", problem);
                        command.Parameters.AddWithValue("@technicianId", technicianId);
                        command.Parameters.AddWithValue("@clientId", clientId);
                        command.Parameters.AddWithValue("@priorityId", priority_id);
                        command.Parameters.AddWithValue("@paymentId", payment_id);
                        command.Parameters.AddWithValue("@pickup_id", pickup_id);

                        int rowsAffected = command.ExecuteNonQuery();

                        if (rowsAffected == 0)
                        {
                            MessageBox.Show("Ticket not created!");
                            return;
                        }
                        else
                        {
                            NavigationService.Navigate(new TicketsList());
                        }
                    }
                }

            } catch (Exception er)
            {
                MessageBox.Show(er.Message);
            }
        }

        private void UpdateTicket(object sender,RoutedEventArgs e)
        {
            if (DetailsPaymentComboBox.SelectedValue == null)
            {
                MessageBox.Show("Please select a payment type");
                return;
            }
            var payment = DetailsPaymentComboBox.SelectedItem as Payment;
            int payment_id = Convert.ToInt32(payment.PaymentId);


            if (DetailsPickupComboBox.SelectedValue == null)
            {
                MessageBox.Show("Please select a pickup method");
                return;
            }
            var pickup = DetailsPickupComboBox.SelectedItem as Pickup;
            int pickup_id = Convert.ToInt32(pickup.PickupId);


            if (DetailsPriorityComboBox.SelectedValue == null)
            {
                MessageBox.Show("Please select a priority");
                return;
            }
            var priority = DetailsPriorityComboBox.SelectedItem as Priority;
            int priority_id = priority.PriorityId;


            string serial = DetailsSerialCodeTxtBox.Text ?? null;
            string internalCode = DetailsInternalCodeTxtBox.Text ?? null;
            string problem = DetailsProblemTxtBox.Text;

            if (string.IsNullOrEmpty(problem))
            {
                MessageBox.Show("Please give some details about the ticket");
                return;
            }

            if (deviceId == 0)
            {
                MessageBox.Show("No device selected");
                return;
            }
            else if (technicianId == 0)
            {
                MessageBox.Show("No technician selected");
                return;

            }
            else if (clientId == 0)
            {
                MessageBox.Show("No client selected");
                return;
            }

            int ticketId = Convert.ToInt32(Ticket.TicketId);

            try
            {
                using(var connection = Database.GetConnection())
                {
                    connection.Open();

                    string update = @"update tickets set  
                                        internal_code = @internalCode,
                                        device_id = @deviceId,
                                        serial_number = @serial,
                                        problem_description = @problem,
                                        technician_id = @technicianId,
                                        client_id = @clientId,
                                        priority_id = @priorityId,
                                        status_id = 1,
                                        payment_method_id = @paymentId,
                                        form_of_pickup_id = @pickup_id
                                        
                                        where id = @ticketId";

                    using (var command = new MySqlCommand(update, connection))
                    {
                        command.Parameters.AddWithValue("@internalCode", internalCode);
                        command.Parameters.AddWithValue("@deviceId", deviceId);
                        command.Parameters.AddWithValue("@serial", serial);
                        command.Parameters.AddWithValue("@problem", problem);
                        command.Parameters.AddWithValue("@technicianId", technicianId);
                        command.Parameters.AddWithValue("@clientId", clientId);
                        command.Parameters.AddWithValue("@priorityId", priority_id);
                        command.Parameters.AddWithValue("@paymentId", payment_id);
                        command.Parameters.AddWithValue("@pickup_id", pickup_id);

                        command.Parameters.AddWithValue("@ticketId", ticketId);


                        int rowsAffected = command.ExecuteNonQuery();

                        if (rowsAffected == 0)
                        {
                            MessageBox.Show("Ticket was not updated!");
                            return;
                        }
                        else
                        {
                            //NavigationService.Navigate(new TicketsList());
                        }
                    }
                }

            } catch(Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void OpenClientPopUp(object sender, RoutedEventArgs e)
        {
            int clientId = Convert.ToInt32(Ticket.TicketClient);

            EditWindow window = new EditWindow(clientId, "C");
            bool? temp = window.ShowDialog();


        }

        private void OpenDevicePopUp(object sender, RoutedEventArgs e)
        {
            int deviceId = Convert.ToInt32(Ticket.TicketDevice);

            EditWindow window = new EditWindow(deviceId, "D");
            bool? temp = window.ShowDialog();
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

    }

    public class Payment
    {
        public int PaymentId { get; set; }
        public string PaymentName { get; set; }
    }
    public class Priority
    {
        public int PriorityId { get; set; }
        public string PriorityName { get; set; }
    }
    public class Pickup
    {
        public int PickupId { get; set; }
        public string PickupName { get; set; }
    }
    public class Status
    {
        public int StatusId { get; set; }
        public string StatusName { get; set; }
    }

    public class Comments
    {
        public string CommentsName {  get; set; }
        public string CommentsDescription { get; set; }
        public DateTime CommentsCreation {  get; set; }
    }

    public class CostsList
    {
        public int CostId { get; set; }
        public string CostsName { get; set; }
        public decimal CostAmount { get; set; }
    }



    public class TicketDb
    {
        public int TicketId { get; set; }
        public string TicketInternalCode { get; set; }
        public string TicketSerialNumber { get; set; }
        public string TicketProblemDesc { get; set; }
        public int TicketStatus { get; set; }
        public int TicketPriority { get; set; }
        public int TicketDevice {  get; set; }
        public int TicketClient { get; set; }
        public int TicketPayment { get; set; }
        public int TicketPickup { get; set; }
        public int TicketTechnician { get; set; }

    }

}
