using System;
using System.Windows.Forms;

namespace BicycleMushroomApp
{
    public partial class OptionsForm : Form
    {
        public OptionsForm()
        {
            InitializeComponent();

            // Connect the Bicycle Rental button.
            btnBicycle.Click -= btnBicycle_Click;
            btnBicycle.Click += btnBicycle_Click;

            // Connect the Mushroom button.
            btnMushroom.Click -= btnMushroom_Click;
            btnMushroom.Click += btnMushroom_Click;

            // Connect the Logout button.
            btnLogout.Click -= btnLogout_Click;
            btnLogout.Click += btnLogout_Click;
        }

        private void lblDescription_Click(object sender, EventArgs e)
        {
        }

        private void OptionsForm_Load(object sender, EventArgs e)
        {
        }

        private void btnBicycle_Click(object sender, EventArgs e)
        {
            // Close Options and open Bicycle Rental next.
            Tag = "Bicycle";
            Close();
        }

        private void btnMushroom_Click(object sender, EventArgs e)
        {
            // Close Options and open Mushroom next.
            Tag = "Mushroom";
            Close();
        }

        private void btnLogout_Click(object sender, EventArgs e)
        {
            // Close Options and return to Login.
            Tag = "Login";
            Close();
        }
    }
}