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
    public partial class FormMultiplayer : Form
    {
        public FormMultiplayer()
        {
            InitializeComponent();
        }

        private void btnHost_Click(object sender, EventArgs e)
        {

            SetariJoc.Port = 8080;

            IComunicator comunicator = new ServerJoc();
            comunicator.Porneste();

            FormJoc tablaJoc = new FormJoc(comunicator, true);

            this.Hide();
            tablaJoc.ShowDialog();
            this.Close();
        }


        private void btnJoin_Click(object sender, EventArgs e)
        {

            if (!string.IsNullOrEmpty(txtIP.Text))
            {

                SetariJoc.IP = txtIP.Text;

            }
            else
            {

                MessageBox.Show("Te rog introdu IP-ul serverului (ex:127.0.0.1)");
                return;

            }

            SetariJoc.Port = 8080;

            IComunicator comunicator = new ClientJoc();

            comunicator.Porneste();




            FormJoc tablaJoc = new FormJoc(comunicator, false);
            this.Hide();
            tablaJoc.ShowDialog();
            this.Close();

        }



        private void txtIP_TextChanged(object sender, EventArgs e)
        {
            SetariJoc.IP = txtIP.Text;
        }

        private void txtIP_TextChanged_1(object sender, EventArgs e)
        {

        }

        private void FormMultiplayer_Load(object sender, EventArgs e)
        {

        }
    }
    }
