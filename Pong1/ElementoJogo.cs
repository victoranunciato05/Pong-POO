using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Threading;

namespace Pong1
{
    internal class ElementoJogo
    {
        private int _x;
        public int X
        {
            get { return _x; }
            set { _x = value; }
        }

        private int _y;
        public int Y
        {
            get { return _y; }
            set { _y = value; }
        }

        private int _w;
        public int W
        {
            get { return _w; }
            set { _w = value; }
        }

        private int _h;
        public int H
        {
            get { return _h; }
            set { _h = value; }
        }

        protected PictureBox pictureElemento;
        public PictureBox PictureElemento { get { return pictureElemento; } }



        // construtor
        public ElementoJogo (PictureBox pictureElemento)
        {
            this.pictureElemento = pictureElemento;
            this.W = pictureElemento.Width;
            this.H = pictureElemento.Height;
            this.X = pictureElemento.Location.X;
            this.Y = pictureElemento.Location.Y;
        }


        // métodos
        public void AtualizarPosicao(int x, int y)
        {
            this.X = x;
            this.Y = y;


            if (pictureElemento.InvokeRequired)
            {
                this.pictureElemento.Invoke(new Action(() =>
                {
                    this.pictureElemento.Location = new System.Drawing.Point(x, y);
                }));
            }
            else
            {
                pictureElemento.Location = new System.Drawing.Point(x, y);
            }
        }
    }
}
