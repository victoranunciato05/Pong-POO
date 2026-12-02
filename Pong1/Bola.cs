using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Pong1
{
    internal class Bola : ElementoJogo
    {
        private int _velocidadeX = 10;
        public int VelocidadeX
        {
            get { return _velocidadeX; }
            set { _velocidadeX = value;}
        }
        private int _velocidadeY;
        public int VelocidadeY
        {
            get { return _velocidadeY; }
            set { _velocidadeY = value; }
        }

        private int _ladoInicial = -1;
        public int LadoInicial
        {
            get { return _ladoInicial; }
            set { _ladoInicial = value; }
        }

        private Random _rnd = new Random();

        // construtor
        public Bola(PictureBox pictureElemento) : base(pictureElemento)
        {
            CalcularVelocidade(8, 10);
        }

        // métodos
        public void CalcularVelocidade(int min, int max)
        {
            int v = max; // velocidade na hipotenusa
            int tmpX = 1;
            int tmpY = 1;
            if (this.VelocidadeX < 0) tmpX = -1; // para manter direção e sentido atual
            if (this.VelocidadeY < 0) tmpY = -1; // para manter direção e sentido atual
            this.VelocidadeX = _rnd.Next(min, max + 1);
            this.VelocidadeY = Convert.ToInt32(Math.Sqrt((v * v) - (VelocidadeX * VelocidadeX)));

            if (_rnd.Next(1, 5 + 1) == 1) tmpY = -tmpY;


            this.VelocidadeX = this.VelocidadeX * tmpX;
            this.VelocidadeY = this.VelocidadeY * tmpY;
        }
    }
}
