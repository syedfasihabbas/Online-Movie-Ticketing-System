using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.Linq;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace OnlineMovieTicketingSystem
{
    public partial class SMovies : Form
    {
        public int MID;

        onlineMovieDataContext db;
        public SMovies()
        {
            InitializeComponent();
        }

        private void SMovies_Load(object sender, EventArgs e)
        {


        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            db = new onlineMovieDataContext();

            h_movy b_Movy = new h_movy();
            dataGridView1.DataSource = db.h_movies;
        }

        private void button2_Click(object sender, EventArgs e)
        {
            db = new onlineMovieDataContext();
            b_movy b_Movy2 = new b_movy();
            dataGridView1.DataSource = db.b_movies;
        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {


        }

        private void dataGridView1_CellContentDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            
          
            if (e.RowIndex >= 0)
            {
                // Get the mtitle from the selected row
                string selectedMovieTitle = dataGridView1.Rows[e.RowIndex].Cells["mtitle"].Value.ToString();

                // Open the Book_Tickets form and set the movie title
                Book_Tickets bookTicketsForm = new Book_Tickets(selectedMovieTitle);
                
                bookTicketsForm.Show();
            }
        }
    }
}