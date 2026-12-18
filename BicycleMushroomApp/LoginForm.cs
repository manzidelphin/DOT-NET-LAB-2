using System;
using System.Data;
using System.Data.SqlClient;
using System.Security.Cryptography;
using System.Windows.Forms;

namespace BicycleMushroomApp
{
    public partial class LoginForm : Form
    {
        public LoginForm()
        {
            InitializeComponent();

            // Connect the buttons to their methods.
            btnLogin.Click -= btnLogin_Click;
            btnLogin.Click += btnLogin_Click;

            btnCreateAccount.Click -= btnCreateAccount_Click;
            btnCreateAccount.Click += btnCreateAccount_Click;

            // Press Enter to log in.
            AcceptButton = btnLogin;
        }

        private void label1_Click(object sender, EventArgs e)
        {
        }

        private void LoginForm_Load(object sender, EventArgs e)
        {
        }

        private void btnCreateAccount_Click(object sender, EventArgs e)
        {
            // Close Login and open Registration next.
            Tag = "Register";
            Close();
        }

        private void btnLogin_Click(object sender, EventArgs e)
        {
            string username = txtUsername.Text.Trim();
            string password = txtPassword.Text;

            // Check for empty fields.
            if (string.IsNullOrWhiteSpace(username) ||
                string.IsNullOrWhiteSpace(password))
            {
                MessageBox.Show(
                    "Please enter your username and password.");
                return;
            }

            // Check input lengths.
            if (username.Length > 50 || password.Length > 128)
            {
                MessageBox.Show("Incorrect username or password.");
                return;
            }

            string connectionString =
                @"Server=.\SQLEXPRESS;Database=BicycleMushroomDB;Integrated Security=True;Encrypt=True;TrustServerCertificate=True;";

            try
            {
                byte[] savedHash;
                byte[] savedSalt;
                int iterations;

                // Find the account in the database.
                using (SqlConnection connection =
                    new SqlConnection(connectionString))
                {
                    connection.Open();

                    string sql =
                        "SELECT PasswordHash, PasswordSalt, " +
                        "PasswordIterations FROM dbo.Users " +
                        "WHERE Username = @Username";

                    using (SqlCommand command =
                        new SqlCommand(sql, connection))
                    {
                        command.Parameters.Add(
                            "@Username",
                            SqlDbType.NVarChar,
                            50).Value = username;

                        using (SqlDataReader reader =
                            command.ExecuteReader())
                        {
                            if (!reader.Read())
                            {
                                MessageBox.Show(
                                    "Incorrect username or password.");

                                txtPassword.Clear();
                                txtPassword.Focus();
                                return;
                            }

                            savedHash = (byte[])reader["PasswordHash"];
                            savedSalt = (byte[])reader["PasswordSalt"];

                            iterations = Convert.ToInt32(
                                reader["PasswordIterations"]);
                        }
                    }
                }

                // Hash the entered password using the saved settings.
                byte[] enteredHash;

                using (Rfc2898DeriveBytes hasher =
                    new Rfc2898DeriveBytes(
                        password,
                        savedSalt,
                        iterations,
                        HashAlgorithmName.SHA256))
                {
                    enteredHash = hasher.GetBytes(32);
                }

                // Compare the entered hash with the saved hash.
                int difference = savedHash.Length ^ enteredHash.Length;

                for (int i = 0;
                    i < savedHash.Length && i < enteredHash.Length;
                    i++)
                {
                    difference =
                        difference | (savedHash[i] ^ enteredHash[i]);
                }

                if (difference != 0)
                {
                    MessageBox.Show(
                        "Incorrect username or password.");

                    txtPassword.Clear();
                    txtPassword.Focus();
                    return;
                }

                // Login succeeded. Close Login and open Options next.
                txtPassword.Clear();
                Tag = "Options";
                Close();
            }
            catch (SqlException ex)
            {
                MessageBox.Show("Database error: " + ex.Message);
            }
        }
    }
}