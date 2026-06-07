using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace ThreeInRow_v3
{
    public partial class FormJoc : Form
    {

        private readonly Color CuloareRandulMeu = Color.LightBlue;
        private readonly Color CuloareRandulAdversar = Color.FromArgb(255, 120, 120);

        private System.Windows.Forms.Timer fadeTimer = new System.Windows.Forms.Timer();
        private Color culoareTinta;
        private int rStep, gStep, bStep;

        bool randulLuiX = true;


        private IComunicator _comunicator;
        private bool _esteServer = true;

        public FormJoc(IComunicator comunicator, bool esteServer)
        {
            InitializeComponent();
            this.Text = SetariJoc.NumeX + " vs " + SetariJoc.NumeO;
            this.BackColor = Color.LightBlue;

            fadeTimer.Interval = 10;
            fadeTimer.Tick += FadeTimer_Tick;


           this._comunicator = comunicator;
           this._esteServer = esteServer;


            ActualizeazaFundal();

            if (_comunicator != null)
            {
                _comunicator.MesajPrimit += PeMesajPrimit;

                string numeDeTrimis = _esteServer ? SetariJoc.NumeX : SetariJoc.NumeO;

                _comunicator.TrimiteMesaj("Nume: " + numeDeTrimis);

            }

            this.Text = SetariJoc.NumeX + " vs " + SetariJoc.NumeO;
        }
        private void PeMesajPrimit(string mesaj)
        {




            if (this.InvokeRequired)
            {


                this.Invoke(new Action(() => ProceseazaMutareAdversar(mesaj)));

                return;
            }


            if (mesaj.StartsWith("Nume:"))
            {
                string numePrimit = mesaj.Replace("Nume:", "");

                if (_esteServer)
                {

                    SetariJoc.NumeO = numePrimit;
                }
                else
                {

                    SetariJoc.NumeX = numePrimit;
                }


                this.Text = SetariJoc.NumeX + " vs " + SetariJoc.NumeO;
            }


            else if (mesaj == "cmd : reset")
            {

                ReseteazaJocul(false);

            }

            else
            {

                ProceseazaMutareAdversar(mesaj);
            }

        }
        private void ProceseazaMutareAdversar(string mesaj)
        {

            foreach (Control c in this.Controls)
            {
                if (c is Button btn)
                {

                    if (btn.Name.Equals(mesaj.Trim(), StringComparison.OrdinalIgnoreCase))
                    {
                        if (this.InvokeRequired)
                        {
                            this.Invoke(new Action(() => ExecutaLogicaMutare(btn)));
                        }
                        else
                        {
                            ExecutaLogicaMutare(btn);
                        }
                        return;
                    }
                }
            }
        }

        private void ButtonClick(object sender, EventArgs e)
        {
            Button btn = (Button)sender;




            if (_comunicator != null)
            {

                bool esteRandulMeu = (_esteServer && randulLuiX) || (!_esteServer && !randulLuiX);

                if (!esteRandulMeu) return;


                _comunicator.TrimiteMesaj(btn.Name);
            }

            if (string.IsNullOrWhiteSpace(btn.Text))
            {

                ExecutaLogicaMutare(btn);

            }
        }

        private void IncepeTranzitie(Color spreCuloare)
        {

            culoareTinta = spreCuloare;


            rStep = (culoareTinta.R - this.BackColor.R) / 10;
            gStep = (culoareTinta.G - this.BackColor.G) / 10;
            bStep = (culoareTinta.B - this.BackColor.B) / 10;

            fadeTimer.Start();

        }
        private void FadeTimer_Tick(object sender, EventArgs e)
        {

            int nouR = this.BackColor.R + rStep;
            int nouG = this.BackColor.G + gStep;
            int nouB = this.BackColor.B + bStep;



            if (Math.Abs(this.BackColor.R - culoareTinta.R) < 5)
            {

                this.BackColor = culoareTinta;
                fadeTimer.Stop();


            }

            else
            {
                nouR = Math.Max(0, Math.Min(255, nouR));
                nouG = Math.Max(0, Math.Min(255, nouG));
                nouB = Math.Max(0, Math.Min(255, nouB));


                this.BackColor = Color.FromArgb(nouR, nouG, nouB);

            }
        }
        private void ExecutaLogicaMutare(Button btn)
        {


            if (randulLuiX)
            {

                btn.Text = " X ";
                btn.ForeColor = Color.Black;
                


            }
            else 
            {

                btn.Text = " 0 ";
                btn.ForeColor = Color.Black;


            }

            randulLuiX = !randulLuiX;

            ActualizeazaFundal();

            VerificaCastigator();

        }

        private void VerificaCastigator()
        {

            if (// Orizontale
        VerificaLinie(btn1, btn2, btn3) ||
        VerificaLinie(btn4, btn5, btn6) ||
        VerificaLinie(btn7, btn8, btn9) ||

        // Verticale
        VerificaLinie(btn1, btn4, btn7) ||
        VerificaLinie(btn2, btn5, btn8) ||
        VerificaLinie(btn3, btn6, btn9) ||

        // Diagonale
        VerificaLinie(btn1, btn5, btn9) ||
        VerificaLinie(btn3, btn5, btn7))

            {

                string castigator = (!randulLuiX) ? SetariJoc.NumeX : SetariJoc.NumeO;

                DialogResult dr = MessageBox.Show($"Câștigător: {castigator}!\n Jucam din nou?", "Final Joc", MessageBoxButtons.YesNo);

                if (dr == DialogResult.Yes)
                {
                    ReseteazaJocul(true); 
                }
                else
                {
                    if (_comunicator != null) _comunicator.Opreste();
                    this.Close();
                }
            }


            else if (TablaEstePlina())
            {

                IncepeTranzitie(Color.LightGray);
                MessageBox.Show("Remiza");
                this.Close();

            }


        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {
          




        }

        private void FormJoc_Load(object sender, EventArgs e)
        {

        }

        private bool TablaEstePlina()
        {

            if (string.IsNullOrWhiteSpace(btn1.Text) || string.IsNullOrWhiteSpace(btn4.Text) ||
                string.IsNullOrWhiteSpace(btn7.Text) || string.IsNullOrWhiteSpace(btn2.Text) ||
                string.IsNullOrWhiteSpace(btn5.Text) || string.IsNullOrWhiteSpace(btn8.Text) ||
                string.IsNullOrWhiteSpace(btn3.Text) || string.IsNullOrWhiteSpace(btn6.Text) ||
                string.IsNullOrWhiteSpace(btn9.Text))
            {
                return false;
            }

            return true;
        }


        private bool VerificaLinie(Button b1, Button b2, Button b3)
        {

            return !string.IsNullOrWhiteSpace(b1.Text) && b1.Text == b2.Text && b2.Text == b3.Text;

        }


        private void ActualizeazaFundal()
        {

            Color culoareActiv = Color.LightBlue;
            Color culoareAsteptare = Color.FromArgb(255, 120, 120);


            bool esteRandulMeuLocal;

            if (_esteServer)
            {
                esteRandulMeuLocal = randulLuiX; 
            }
            else
            {
                esteRandulMeuLocal = !randulLuiX; 
            }

            
            if (esteRandulMeuLocal)
            {
                IncepeTranzitie(culoareActiv);
                this.Text = "Randul tau ";
            }
            else
            {
                IncepeTranzitie(culoareAsteptare);
                this.Text = "Randul adversarului";
            }


        }

        private void ReseteazaJocul(bool trimiteSiAdversarului)
        {
           
            randulLuiX = true;

          
            
            foreach (Control c in this.Controls)
            {
                if (c is Button btn && btn.Name.StartsWith("btn", StringComparison.OrdinalIgnoreCase))
                {
                    btn.Text = "";
                    btn.Enabled = true;
                    btn.BackColor = Color.Transparent; 
                }
            }

         
            ActualizeazaFundal();

          
            if (trimiteSiAdversarului && _comunicator != null)
            {
                _comunicator.TrimiteMesaj("cmd:reset");
            }

            MessageBox.Show("Jocul a fost resetat! Începe " + SetariJoc.NumeX);
        }


    }



}
