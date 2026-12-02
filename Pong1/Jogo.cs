using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Pong1
{
    internal class Jogo
    {
        private volatile int jogoRodando;
        private Bola _bola;
        public Bola Bola {
            get { return _bola; } 
            set { _bola = value; }
        }
        private Jogador _jogador1;
        public Jogador Jogador1
        {
            get { return _jogador1; }
            set { _jogador1 = value;}
        }
        private Jogador _jogador2;
        public Jogador Jogador2
        {
            get { return _jogador2; }
            set { _jogador2 = value; }
        }

        private Raquete _raqueteEsq;
        public Raquete RaqueteEsq 
        { 
            get { return _raqueteEsq; }
            set { _raqueteEsq = value; }
        }
        private Raquete _raqueteDir;
        public Raquete RaqueteDir
        {
            get { return _raqueteDir; }
            set { _raqueteDir = value; }
        }

        //
        private volatile int _formW;
        public int FormW
        {
            get { return _formW; }
            set { if (value > 0) _formW = value; }
        }

        private volatile int _formH;
        public int FormH
        {
            get { return _formH; }
            set { if (value > 0) _formH = value; }
        }
        //


        private Thread _threadRaqueteEsq;
        private Thread _threadRaqueteDir;
        private Thread _threadBola;

        private Button _btnIniciar;
        public Button BtnIniciar { get { return _btnIniciar; } }
        private Button _btnPausar;
        public Button BtnPausar { get { return _btnPausar; } }
        private Button _btnReiniciar;
        public Button BtnReiniciar { get { return _btnReiniciar; } }

        private System.Windows.Forms.Label _labelVencedor;
        public System.Windows.Forms.Label LabelVencedor { get { return _labelVencedor; } }


        internal static readonly object LockTeclas = new object();
        internal static readonly List<Keys> TeclasPressionadas = new List<Keys>();



        // construtor
        public Jogo(int formW, int formH, Button btnIniciar, Button btnPausar, Button btnReiniciar, System.Windows.Forms.Label labelVencedor)
        {
            this._formW = formW;
            this._formH = formH;

            this._btnIniciar = btnIniciar;
            this._btnPausar = btnPausar;
            this._btnReiniciar = btnReiniciar;

            this._labelVencedor = labelVencedor;
        }


        // métodos
        public void Parar()
        {
            this.jogoRodando = 0;

            if (_threadRaqueteEsq != null && _threadRaqueteEsq.IsAlive)
                _threadRaqueteEsq.Join(200);

            if (_threadRaqueteDir != null && _threadRaqueteDir.IsAlive)
                _threadRaqueteDir.Join(200);

            if (_threadBola != null && _threadBola.IsAlive)
                _threadBola.Join(200);
        }
        public void Iniciar()
        {
            this._labelVencedor.Text = "";

            this.jogoRodando = 1;
            InicializarThreads();
            _threadRaqueteEsq.Start();
            _threadRaqueteDir.Start();
            _threadBola.Start();
        }

        private void InicializarThreads()
        {
            this._threadRaqueteEsq = ThreadRaquete(this.RaqueteEsq);
            this._threadRaqueteDir = ThreadRaquete(this.RaqueteDir);
            this._threadBola = ThreadBola(this.Bola);
        }

        private Thread ThreadRaquete(Raquete raquete)
        {
            Thread thread = new Thread(() =>
            {
                while (jogoRodando == 1)
                {
                    int dy = 0;

                    bool subir = Pressionando(raquete.TeclaCima);
                    bool descer = Pressionando(raquete.TeclaBaixo);

                    if (subir && (raquete.Y > 0))
                    {
                        dy -= 10;
                    }

                    if (descer && (raquete.Y + raquete.H < (FormH)))
                    {
                        dy += 10;
                    }


                    raquete.AtualizarPosicao(raquete.X, raquete.Y + dy);
                    Thread.Sleep(17);
                }
            });

            thread.IsBackground = true; // o runtime do .NET entende que essa thread é auxiliar e encerra ela automaticamente assim que a thread principal da interface (Form1) termina.
            return thread;
        }

        private Thread ThreadBola(Bola bola)
        {
            Thread thread = new Thread(() =>
            {
                while (jogoRodando == 1)
                {

                    // verificar se bateu numa raquete
                    bool bateuDir =
                        bola.X + bola.W >= RaqueteDir.X &&
                        bola.X <= RaqueteDir.X + RaqueteDir.W &&
                        bola.Y + bola.H >= RaqueteDir.Y &&
                        bola.Y <= RaqueteDir.Y + RaqueteDir.H;

                    bool bateuEsq =
                        bola.X <= RaqueteEsq.X + RaqueteEsq.W &&
                        bola.X + bola.W >= RaqueteEsq.X &&
                        bola.Y + bola.H >= RaqueteEsq.Y &&
                        bola.Y <= RaqueteEsq.Y + RaqueteEsq.H;

                    if (bateuDir)
                    {
                        bola.CalcularVelocidade(16, 20);
                        bola.VelocidadeX = -Math.Abs(bola.VelocidadeX);
                        bola.AtualizarPosicao(RaqueteDir.X - bola.W - 1, bola.Y);
                    }
                    else if (bateuEsq)
                    {
                        bola.CalcularVelocidade(16, 20);
                        bola.VelocidadeX = Math.Abs(bola.VelocidadeX);
                        bola.AtualizarPosicao(RaqueteEsq.X + RaqueteEsq.W + 1, bola.Y);
                    }


                    // verificar se bateu nas bordas
                    if (bola.X + bola.W >= (FormW))
                    {
                        bola.VelocidadeX = -bola.VelocidadeX;
                        this.GanhaPonto(Jogador1);
                        bola.AtualizarPosicao((FormW - bola.W) / 2, (FormH - bola.H) / 2);
                        bola.CalcularVelocidade(8, 10);
                        bola.VelocidadeX = Math.Abs(bola.VelocidadeX) * bola.LadoInicial;
                        bola.LadoInicial = -bola.LadoInicial;
                        
                        continue;
                    }
                    if (bola.X <= 0)
                    {
                        bola.VelocidadeX = -bola.VelocidadeX;
                        this.GanhaPonto(Jogador2);
                        bola.AtualizarPosicao((FormW - bola.W) / 2, (FormH - bola.H) / 2);
                        bola.CalcularVelocidade(8, 10);
                        bola.VelocidadeX = Math.Abs(bola.VelocidadeX) * bola.LadoInicial;
                        bola.LadoInicial = -bola.LadoInicial;
                       
                        continue;
                    }


                    if (bola.Y <= 0)
                    {
                        bola.VelocidadeY = Math.Abs(bola.VelocidadeY);
                        bola.AtualizarPosicao(bola.X, 0);
                    }
                    else if (bola.Y + bola.H >= FormH)
                    {
                        bola.VelocidadeY = -Math.Abs(bola.VelocidadeY);
                        bola.AtualizarPosicao(bola.X, FormH - bola.H);
                    }

                    bola.AtualizarPosicao(bola.X + bola.VelocidadeX, bola.Y + bola.VelocidadeY);
                    Thread.Sleep(17);
                }
            });

            thread.IsBackground = true; // o runtime do .NET entende que essa thread é auxiliar e encerra ela automaticamente assim que a thread principal da interface (Form1) termina.
            return thread;
        }

        private void GanhaPonto(Jogador jogador)
        {
            jogador.AtualizaPontos(jogador.Pontos + 1);
            if (jogador.Pontos == 5)
            {
                this.Parar();
                this.LabelVencedor.Invoke(new Action(() =>
                {
                    this.LabelVencedor.Text = "Vencedor: Jogador " + Convert.ToString(jogador.Id) + "!";
                }));
                this.BtnIniciar.Invoke(new Action(() =>
                {
                    this.BtnIniciar.Enabled = true;
                    this.BtnIniciar.Text = "Iniciar";
                }));
                this.BtnPausar.Invoke(new Action(() =>
                {
                    this.BtnPausar.Enabled = false;
                }));
                this.BtnReiniciar.Invoke(new Action(() =>
                {
                    this.BtnReiniciar.Enabled = false;
                }));
            }
        }

        private bool Pressionando(Keys tecla)
        {
            lock (LockTeclas)
            {
                return TeclasPressionadas.Contains(tecla);
            }
        }
    }
}
