using System;
using System.Windows.Forms;

namespace BicycleMushroomApp
{
    internal static class Program
    {
        [STAThread]
        static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);

            // Open Login first.
            string nextWindow = "Login";

            while (nextWindow != "")
            {
                Form currentForm;

                if (nextWindow == "Login")
                {
                    currentForm = new LoginForm();
                }
                else if (nextWindow == "Register")
                {
                    currentForm = new RegisterForm();
                }
                else if (nextWindow == "Options")
                {
                    currentForm = new OptionsForm();
                }
                else if (nextWindow == "Bicycle")
                {
                    currentForm = new BicycleForm();
                }
                else if (nextWindow == "Mushroom")
                {
                    currentForm = new MushroomForm();
                }
                else
                {
                    break;
                }

                using (currentForm)
                {
                    // Run this window until it closes.
                    Application.Run(currentForm);

                    // Determine which window should open next.
                    if (currentForm.Tag == null)
                    {
                        nextWindow = "";
                    }
                    else
                    {
                        nextWindow = currentForm.Tag.ToString();
                    }
                }
            }
        }
    }
}