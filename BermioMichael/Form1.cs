using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace BermioMichael
{
    public partial class LOLOMO : Form
    {
        public LOLOMO()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void MAMAMO_Click(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            string f_Name = FirstName.Text;
            string l_Name = LastName.Text;

            TOL.Text = f_Name;
            TOLL.Text = l_Name;

            Form2 kasunod = new Form2();
            this.Hide();
            kasunod.ShowDialog();
            MessageBox.Show(f_Name+l_Name);

           
           

        }


        }
    }

