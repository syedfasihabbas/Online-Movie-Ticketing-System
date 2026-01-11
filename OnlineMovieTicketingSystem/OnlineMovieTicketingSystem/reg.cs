using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Data;
using System.Data.SqlClient;

namespace OnlineMovieTicketingSystem
{
    public partial class reg : Form
    {
        onlineMovieDataContext db;
        public reg()
        {
            InitializeComponent();
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void label3_Click(object sender, EventArgs e)
        {

        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {

        }

        private void label2_Click(object sender, EventArgs e)
        {

        }

        private void textBox2_TextChanged(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
           db = new onlineMovieDataContext();
           Reg_db reg = new Reg_db();
            reg.full_name = fn.Text;
            reg.email = em.Text;
            reg.Create_password = Pass.Text;
            reg.gender=Gen.Text;
            db.Reg_dbs.InsertOnSubmit(reg);

            db.SubmitChanges();

            MessageBox.Show("Sucessfully register");

        }
    }
}
