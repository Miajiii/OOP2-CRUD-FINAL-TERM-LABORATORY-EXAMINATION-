using System;
using System.Windows.Forms;

namespace InventoryManagement
{
    static class Program
    {
        [STAThread]
        static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);

            while (true)
            {
                User authenticatedUser = null;
                using (LoginForm loginForm = new LoginForm())
                {
                    if (loginForm.ShowDialog() != DialogResult.OK)
                    {
                        break;
                    }
                    authenticatedUser = loginForm.AuthenticatedUser;
                }

                using (Form1 mainForm = new Form1(authenticatedUser))
                {
                    Application.Run(mainForm);
                    if (!mainForm.IsLogout)
                    {
                        break;
                    }
                }
            }
        }
    }
}
