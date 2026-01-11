using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace OnlineMovieTicketingSystem
{
    public partial class Form1 : Form
    {
        onlineMovieDataContext db;
        public Form1()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            db = new onlineMovieDataContext();
            string username =un.Text;
            string password = lgpass.Text;

            if (string.IsNullOrWhiteSpace(username) || string.IsNullOrWhiteSpace(password))
            {
                MessageBox.Show("Please enter both username and password.");
                return;
            }

            try
            {
                // Check if the username and password match any record in the database
                var user = db.Reg_dbs
                              .Where(u => u.full_name == username && u.Create_password == password)
                              .FirstOrDefault();

                if (user != null)
                {
                    MessageBox.Show("Login successful!");
                    // Proceed to the next form
                    // For example:
                    Dashboard dashboard = new Dashboard();
                    dashboard.Show();
                    // this.Hide();
                }
                else
                {
                    MessageBox.Show("Username or password is incorrect.");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("An error occurred: " + ex.Message);
            }
        }
        private void button2_Click(object sender, EventArgs e)
        {
            reg reg = new reg();    
            reg.Show();
           
        }
    }
}
