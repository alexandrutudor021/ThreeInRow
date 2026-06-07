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
    public partial class Form1 : Form
    {
        private Joc jocCurent;
        private System.Windows.Forms.Button[,] butoaneTabla;
        private const int DimensiuneTabla = 3;


        private void ButtonTabla_Click(object sender, EventArgs e)
        {

            if (jocCurent == null) return;

            Button btn = (Button)sender;


            if (btn.Tag == null) return;

            Point coord = (Point)btn.Tag;
            int r = coord.X;
            int c = coord.Y;


            Simbol rezultat = jocCurent.IncearcaMutare(r, c);



            Simbol simbolVizibil = jocCurent.Tabla.ObtineSimbol(r, c);

            btn.Text = simbolVizibil.ToString();
            btn.Enabled = false;

            if (rezultat != Simbol.Niciunul)
            {

                MessageBox.Show($"{rezultat} este foarte bun la joc");



            }


            else if (jocCurent.Tabla.EsteRemiza())
            {

                MessageBox.Show("Este remiza");


            }

        }



        public Form1()
        {
            InitializeComponent();
        }

        private void PornesteJocNou()
        {

            FormJoc tabla = new FormJoc(null, true);

            this.Hide();

            tabla.ShowDialog();

            this.Show();

        }

        private void Start_Click(object sender, EventArgs e)
        {

            PornesteJocNou();
        }

        private void option_btn_Click(object sender, EventArgs e)
        {
            FormOptiuni frm = new FormOptiuni();
            frm.ShowDialog();


        }


        private void btnMultiplayer_Click(object sender, EventArgs e)
        {
            FormMultiplayer fm = new FormMultiplayer();
            fm.ShowDialog();
        }
            
        private void btnStop_Click(object sender, EventArgs e)
        {

            Application.Exit();

        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }
    }
    }
