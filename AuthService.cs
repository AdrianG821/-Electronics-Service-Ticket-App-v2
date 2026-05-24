using MySqlConnector;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Navigation;

namespace ServiceProject
{
    internal class AuthService
    {


        public static bool LoginAuthService(string x, string y)
        {
            string username = x;
            string password = y;

            string storedPass = "x";
            int id = 0;
            string name = "x";

            try
            {
                using (var connection = Database.GetConnection())
                {
                    connection.Open();

                    string query = "select id,name,password from users where username = @username";


                    using (var command = new MySqlCommand(query, connection))
                    {
                        command.Parameters.AddWithValue("@username", username);

                        using (var reader = command.ExecuteReader())
                        {
                            while (reader.Read())
                            {
                                storedPass = reader["password"].ToString();
                                id = Convert.ToInt32(reader["id"]);
                                name = reader["name"].ToString();
                            }
                        }
                    }

                    if (id == 0)
                    {
                        MessageBox.Show("Username or Password wrong!");
                        return false;
                    }

                    bool valid = BCrypt.Net.BCrypt.Verify(password, storedPass);

                    if (valid)
                    {
                        Guid token = Guid.NewGuid();
                        DateTime startDate = DateTime.UtcNow;
                        DateTime endDate = DateTime.UtcNow.AddHours(2);


                        string insertToken = "insert into tokens (session_token,user_id,start_date ,end_date ) values (@token,@id,@start,@end)";

                        using (var commandToken = new MySqlCommand(insertToken, connection))
                        {
                            commandToken.Parameters.AddWithValue("@token", token);
                            commandToken.Parameters.AddWithValue("@id", id);
                            commandToken.Parameters.AddWithValue("@start", startDate);
                            commandToken.Parameters.AddWithValue("@end", endDate);

                            int rowsAffected = commandToken.ExecuteNonQuery();

                            if (rowsAffected == 0)
                            {
                                MessageBox.Show("Error inserting the token");
                                return false;
                            }
                            else
                            {
                                SessionManager.SetSession(token.ToString(), endDate, name, id);
                            }
                        }

                    }
                    else
                    {
                        return false;
                    }

                }
                return true;

            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
                return false;
            }
        }
    }
}
