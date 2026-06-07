using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace ThreeInRow_v3
{
    public partial class FormOptiuni : Form
    {
        public FormOptiuni()
        {
            InitializeComponent();
        }

        private void FormOptiuni_Load(object sender, EventArgs e)
        {
            txtNumeX.Text = SetariJoc.NumeX;
            txtNume0.Text = SetariJoc.NumeO;


        }


        private void button2_Click(object sender, EventArgs e)
        {

           

        }

        private void btnSave_Click(object sender, EventArgs e)
        {


            SetariJoc.NumeX = txtNumeX.Text;
            SetariJoc.NumeO = txtNume0.Text;


            string date = $"{SetariJoc.NumeX};{SetariJoc.NumeO}";
            System.IO.File.WriteAllText("nume_jucatori.txt", date);

            MessageBox.Show("Setarile au fost efectuate");
            this.Close();

        }

        private void FormOptiuni_Load_1(object sender, EventArgs e)
        {

        }
    }
}
