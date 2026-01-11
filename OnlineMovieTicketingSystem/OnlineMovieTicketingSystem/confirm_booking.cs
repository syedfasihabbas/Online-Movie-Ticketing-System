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
    public partial class confirm_booking : Form
    {
        string MovieTitle;
        public confirm_booking(string MovieTitle)
        {
            InitializeComponent();
            this.MovieTitle = MovieTitle;
        }
        public confirm_booking()
        {
            InitializeComponent();
          
        }

        private void label5_Click(object sender, EventArgs e)
        {

        }

        private void confirm_booking_Load(object sender, EventArgs e)
        {
            label8.Text = MovieTitle;
                
        }

        private void button1_Click(object sender, EventArgs e)
        {
            MessageBox.Show("Seat Booked");
            SMovies sMovies = new SMovies();
            sMovies.Show();
            this.Hide();
        }
    }
}
