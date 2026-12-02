using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Pong1
{
    public partial class Form1 : Form
    {
        int reiniciar = 0;

        int formW;
        int formH;

        Jogo jogo;



        public Form1()
        {
            InitializeComponent();
            this.KeyPreview = true;
            this.KeyDown += Form1_KeyDown;
            this.KeyUp += Form1_KeyUp;

            this.FormClosing += Form1_FormClosing;

            formW = this.ClientSize.Width;
            formH = this.ClientSize.Height;
        }

        private void Form1_FormClosing(object sender, FormClosingEventArgs e)
        {
            jogo?.Parar();
        }

        private void btnIniciar_Click(object sender, EventArgs e)
        {
            if (btnIniciar.Text == "Iniciar" || reiniciar == 1)
            {
                reiniciar = 0;
                jogo = new Jogo(formW, formH, btnIniciar, btnPausar, btnReiniciar, labelVencedor);
                InicializarForms();

                jogo.Jogador1 = new Jogador(labelEsq, 1);
                jogo.Jogador2 = new Jogador(labelDir, 2);

                jogo.Bola = new Bola(pictureBola);
                jogo.RaqueteEsq = new Raquete(pictureRaqueteEsq, Keys.W, Keys.S);
                jogo.RaqueteDir = new Raquete(pictureRaqueteDir, Keys.Up, Keys.Down);
            }

            this.btnIniciar.Text = "Iniciar";
            labelVencedor.Text = "";

            this.btnIniciar.Enabled = false;
            this.btnPausar.Enabled = true;
            this.btnReiniciar.Enabled = true;

            jogo.Iniciar();
        }




        private void InicializarForms()
        {
            pictureBola.Location = new Point((formW - pictureBola.Width) / 2, pictureBola.Location.Y);
            pictureRaqueteEsq.Location = new Point(20, pictureRaqueteEsq.Location.Y);
            pictureRaqueteDir.Location = new Point(formW - 20 - pictureRaqueteDir.Width, pictureRaqueteDir.Location.Y);
            foreach (PictureBox objeto in new PictureBox[] { pictureBola, pictureRaqueteEsq, pictureRaqueteDir })
            {
                int centroY = (formH - objeto.Height) / 2;
                objeto.Location = new Point(objeto.Location.X, centroY);
            }

            int centroY2 = (formH - labelEsq.Height) / 2;
            labelEsq.Location = new Point(70, centroY2);
            labelDir.Location = new Point(formW - labelDir.Width - 70, centroY2);
            labelVencedor.Location = new Point(((formW - labelVencedor.Width) / 2) - 196, 50);
        }






        //

        private void Form1_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.W || e.KeyCode == Keys.S || e.KeyCode == Keys.Up || e.KeyCode == Keys.Down)
            {
                e.SuppressKeyPress = true;
                e.Handled = true;
            }

            lock (Jogo.LockTeclas)
            {
                if (!Jogo.TeclasPressionadas.Contains(e.KeyCode))
                {
                    Jogo.TeclasPressionadas.Add(e.KeyCode);
                }
            }
        }
        private void Form1_KeyUp(object sender, KeyEventArgs e)
        {
            lock (Jogo.LockTeclas)
            {
                Jogo.TeclasPressionadas.Remove(e.KeyCode);
            }
        }

        protected override bool ProcessCmdKey(ref Message msg, Keys keyData)
        {
            Keys tecla = keyData & Keys.KeyCode;
            if (tecla == Keys.Up || tecla == Keys.Down)
            {
                lock (Jogo.LockTeclas)
                {
                    if (!Jogo.TeclasPressionadas.Contains(tecla))
                        Jogo.TeclasPressionadas.Add(tecla);
                }
                return true;
            }
            return base.ProcessCmdKey(ref msg, keyData);
        }

        private void labelEsq_Click(object sender, EventArgs e)
        {

        }

        private void Form1_Load(object sender, EventArgs e)
        {
            InicializarForms();
            btnPausar.Enabled = false;
            btnReiniciar.Enabled = false;
            
        }

        private void btnPausar_Click(object sender, EventArgs e)
        {
            btnIniciar.Text = "Continuar";
            btnPausar.Enabled = false;
            btnIniciar.Enabled = true;
            jogo.Parar();
        }

        private void btnReiniciar_Click(object sender, EventArgs e)
        {
            reiniciar = 1;
            jogo.Parar();
            btnIniciar_Click(sender, e);
        }

        private void labelVencedor_Click(object sender, EventArgs e)
        {

        }

        private void Form1_Resize(object sender, EventArgs e)
        {
            formW = this.ClientSize.Width;
            formH = this.ClientSize.Height;

            if (jogo != null)
            {
                jogo.FormW = formW;
                jogo.FormH = formH;
            }
        }
    }
}
