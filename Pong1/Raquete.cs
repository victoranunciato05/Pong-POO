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
    internal class Raquete : ElementoJogo
    {

        private Keys _teclaCima;
        public Keys TeclaCima
        {
            get { return _teclaCima; }
        }




        private Keys _teclaBaixo;
        public Keys TeclaBaixo
        {
            get { return _teclaBaixo; }
        }
        

        // construtor
        public Raquete(PictureBox pictureElemento, Keys teclaCima, Keys teclaBaixo) : base(pictureElemento)
        {
            this._teclaCima = teclaCima;
            this._teclaBaixo = teclaBaixo;
        }
    }
}
