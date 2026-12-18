using System;
using System.Windows.Forms;

namespace BicycleMushroomApp
{
    public partial class BicycleForm : Form
    {
        public BicycleForm()
        {
            InitializeComponent();

            // Connect the buttons.
            btnCalculate.Click -= btnCalculate_Click;
            btnCalculate.Click += btnCalculate_Click;

            btnClear.Click -= btnClear_Click;
            btnClear.Click += btnClear_Click;

            btnBack.Click -= btnBack_Click;
            btnBack.Click += btnBack_Click;

            btnLogout.Click -= btnLogout_Click;
            btnLogout.Click += btnLogout_Click;

            // Clear an old result when either hour changes.
            txtStartHour.TextChanged += Hour_TextChanged;
            txtEndHour.TextChanged += Hour_TextChanged;

            txtTotal.ReadOnly = true;
            AcceptButton = btnCalculate;
        }

        private void BicycleForm_Load(object sender, EventArgs e)
        {
        }

        private void Hour_TextChanged(object sender, EventArgs e)
        {
            txtTotal.Clear();
        }

        private void btnCalculate_Click(object sender, EventArgs e)
        {
            int start;
            int end;
            int total;
            int hour;

            txtTotal.Clear();

            // Check that the starting hour is a whole number.
            if (!int.TryParse(txtStartHour.Text, out start))
            {
                MessageBox.Show("Enter a whole number for starting hour.");
                txtStartHour.Focus();
                return;
            }

            if (start < 0 || start > 23)
            {
                MessageBox.Show("Starting hour must be from 0 to 23.");
                txtStartHour.Focus();
                return;
            }

            // Check that the ending hour is a whole number.
            if (!int.TryParse(txtEndHour.Text, out end))
            {
                MessageBox.Show("Enter a whole number for ending hour.");
                txtEndHour.Focus();
                return;
            }

            if (end < 1 || end > 24)
            {
                MessageBox.Show("Ending hour must be from 1 to 24.");
                txtEndHour.Focus();
                return;
            }

            if (end <= start)
            {
                MessageBox.Show(
                    "Ending hour must be greater than starting hour.");
                txtEndHour.Focus();
                return;
            }

            // Use your original hourly rental calculation.
            total = 0;

            for (hour = start; hour < end; hour++)
            {
                if (hour < 7 || hour >= 21)
                {
                    total = total + 500;
                }
                else if (hour < 14 || hour >= 19)
                {
                    total = total + 1000;
                }
                else
                {
                    total = total + 1500;
                }
            }

            // Display the amount in the TextBox.
            txtTotal.Text = total.ToString();
        }

        private void btnClear_Click(object sender, EventArgs e)
        {
            txtStartHour.Clear();
            txtEndHour.Clear();
            txtTotal.Clear();

            txtStartHour.Focus();
        }

        private void btnBack_Click(object sender, EventArgs e)
        {
            Tag = "Options";
            Close();
        }

        private void btnLogout_Click(object sender, EventArgs e)
        {
            Tag = "Login";
            Close();
        }
    }
}