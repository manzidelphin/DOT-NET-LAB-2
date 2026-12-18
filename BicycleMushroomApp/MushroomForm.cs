using System;
using System.Windows.Forms;

namespace BicycleMushroomApp
{
    public partial class MushroomForm : Form
    {
        public MushroomForm()
        {
            InitializeComponent();

            // Set the dropdown choices.
            SetupAnswers(cmbGills);
            SetupAnswers(cmbForest);
            SetupAnswers(cmbRing);
            SetupAnswers(cmbConvex);

            // Connect the buttons.
            btnIdentify.Click -= btnIdentify_Click;
            btnIdentify.Click += btnIdentify_Click;

            btnClear.Click -= btnClear_Click;
            btnClear.Click += btnClear_Click;

            btnBack.Click -= btnBack_Click;
            btnBack.Click += btnBack_Click;

            btnLogout.Click -= btnLogout_Click;
            btnLogout.Click += btnLogout_Click;

            AcceptButton = btnIdentify;
        }

        private void MushroomForm_Load(object sender, EventArgs e)
        {
        }

        private void SetupAnswers(ComboBox box)
        {
            // Clear existing items to prevent duplicate choices.
            box.Items.Clear();

            box.Items.Add("Yes");
            box.Items.Add("No");

            box.DropDownStyle = ComboBoxStyle.DropDownList;
            box.SelectedIndex = -1;
        }

        private void btnIdentify_Click(object sender, EventArgs e)
        {
            string gills = cmbGills.Text;
            string forest = cmbForest.Text;
            string ring = cmbRing.Text;
            string convex = cmbConvex.Text;
            string mushroom;

            // Gills must always be answered.
            if (gills == "")
            {
                MessageBox.Show(
                    "Please answer whether the mushroom has gills.");

                cmbGills.Focus();
                return;
            }

            if (gills == "No")
            {
                mushroom = "Cepe de Bordeaux";
            }
            else
            {
                // Forest is needed only when the mushroom has gills.
                if (forest == "")
                {
                    MessageBox.Show(
                        "Please answer whether the mushroom grows in a forest.");

                    cmbForest.Focus();
                    return;
                }

                // Ring is needed for both forest branches.
                if (ring == "")
                {
                    MessageBox.Show(
                        "Please answer whether the mushroom has a ring.");

                    cmbRing.Focus();
                    return;
                }

                if (forest == "No")
                {
                    if (ring == "Yes")
                    {
                        mushroom = "Coprin Chevelu";
                    }
                    else
                    {
                        mushroom = "Agaric Jaunissant";
                    }
                }
                else
                {
                    if (ring == "Yes")
                    {
                        mushroom = "Amanite Tue-Mouche";
                    }
                    else
                    {
                        // Convex is needed only for this branch.
                        if (convex == "")
                        {
                            MessageBox.Show(
                                "Please answer whether the mushroom has a convex cup.");

                            cmbConvex.Focus();
                            return;
                        }

                        if (convex == "Yes")
                        {
                            mushroom = "Pied Bleu";
                        }
                        else
                        {
                            mushroom = "Girolle";
                        }
                    }
                }
            }

            // Display the result in a MessageBox.
            MessageBox.Show(
                "Your mushroom is " + mushroom + ".",
                "Mushroom Result",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information);
        }

        private void btnClear_Click(object sender, EventArgs e)
        {
            cmbGills.SelectedIndex = -1;
            cmbForest.SelectedIndex = -1;
            cmbRing.SelectedIndex = -1;
            cmbConvex.SelectedIndex = -1;

            cmbGills.Focus();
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