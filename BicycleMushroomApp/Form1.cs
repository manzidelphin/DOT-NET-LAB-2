using System;
using System.Data;
using System.Data.SqlClient;
using System.Security.Cryptography;
using System.Windows.Forms;

namespace BicycleMushroomApp
{
    public partial class RegisterForm : Form
    {
        public RegisterForm()
        {
            InitializeComponent();

            // Connect the Register button.
            btnRegister.Click -= btnRegister_Click;
            btnRegister.Click += btnRegister_Click;

            // Connect the Go to Login button.
            btnGoToLogin.Click -= btnGoToLogin_Click;
            btnGoToLogin.Click += btnGoToLogin_Click;
        }

        private void label2_Click(object sender, EventArgs e)
        {
        }

        private void Form1_Load(object sender, EventArgs e)
        {
        }

        private void btnRegister_Click(object sender, EventArgs e)
        {
            // Read the information entered in the textboxes.
            string fullName = txtFullName.Text.Trim();
            string username = txtUsername.Text.Trim();
            string password = txtPassword.Text;
            string confirmPassword = txtConfirmPassword.Text;

            // Check for empty fields.
            if (string.IsNullOrWhiteSpace(fullName) ||
                string.IsNullOrWhiteSpace(username) ||
                string.IsNullOrWhiteSpace(password) ||
                string.IsNullOrWhiteSpace(confirmPassword))
            {
                MessageBox.Show("Please fill in all fields.");
                return;
            }

            // Check the name and username lengths.
            if (fullName.Length > 100 || username.Length > 50)
            {
                MessageBox.Show(
                    "Full name must not exceed 100 characters. " +
                    "Username must not exceed 50 characters.");
                return;
            }

            // Check the password length.
            if (password.Length < 8 || password.Length > 128)
            {
                MessageBox.Show(
                    "Password must contain 8 to 128 characters.");
                return;
            }

            // Check that the passwords match.
            if (password != confirmPassword)
            {
                MessageBox.Show("Passwords do not match.");
                txtConfirmPassword.Clear();
                txtConfirmPassword.Focus();
                return;
            }

            string connectionString =
                @"Server=.\SQLEXPRESS;Database=BicycleMushroomDB;Integrated Security=True;Encrypt=True;TrustServerCertificate=True;";

            try
            {
                // Generate a random salt.
                byte[] salt = new byte[16];

                using (RandomNumberGenerator random =
                    RandomNumberGenerator.Create())
                {
                    random.GetBytes(salt);
                }

                // Generate the protected password value.
                int iterations = 600000;
                byte[] passwordHash;

                using (Rfc2898DeriveBytes hasher =
                    new Rfc2898DeriveBytes(
                        password,
                        salt,
                        iterations,
                        HashAlgorithmName.SHA256))
                {
                    passwordHash = hasher.GetBytes(32);
                }

                using (SqlConnection connection =
                    new SqlConnection(connectionString))
                {
                    connection.Open();

                    string sql =
                        "INSERT INTO dbo.Users " +
                        "(FullName, Username, PasswordHash, " +
                        "PasswordSalt, PasswordIterations) " +
                        "VALUES (@FullName, @Username, @PasswordHash, " +
                        "@PasswordSalt, @PasswordIterations)";

                    using (SqlCommand command =
                        new SqlCommand(sql, connection))
                    {
                        command.Parameters.Add(
                            "@FullName",
                            SqlDbType.NVarChar,
                            100).Value = fullName;

                        command.Parameters.Add(
                            "@Username",
                            SqlDbType.NVarChar,
                            50).Value = username;

                        command.Parameters.Add(
                            "@PasswordHash",
                            SqlDbType.VarBinary,
                            32).Value = passwordHash;

                        command.Parameters.Add(
                            "@PasswordSalt",
                            SqlDbType.VarBinary,
                            16).Value = salt;

                        command.Parameters.Add(
                            "@PasswordIterations",
                            SqlDbType.Int).Value = iterations;

                        command.ExecuteNonQuery();
                    }
                }

                MessageBox.Show("Account created successfully!");

                // Clear the fields after saving.
                txtFullName.Clear();
                txtUsername.Clear();
                txtPassword.Clear();
                txtConfirmPassword.Clear();
                txtFullName.Focus();
            }
            catch (SqlException ex)
            {
                if (ex.Number == 2601 || ex.Number == 2627)
                {
                    MessageBox.Show(
                        "This username is already taken. Choose another one.");
                }
                else
                {
                    MessageBox.Show("Database error: " + ex.Message);
                }
            }
        }

        private void btnGoToLogin_Click(object sender, EventArgs e)
        {
            // Program.cs reads this value and opens Login.
            Tag = "Login";

            // Close the Registration window.
            Close();
        }
    }
}