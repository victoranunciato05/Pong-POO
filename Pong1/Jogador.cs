using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection.Emit;
using System.Text;
using System.Threading.Tasks;

namespace Pong1
{
    internal class Jogador
    {
        private int _id;
        public int Id 
        { 
            get { return _id; }
        }
        private int _pontos;
        public int Pontos
        {
            get { return _pontos; }
            set { _pontos = value; }
        }
        
        private System.Windows.Forms.Label labelPlacar;

       


        // construtor
        public Jogador(System.Windows.Forms.Label labelPlacar, int id)
        {
            this.Pontos = 0;
            this.labelPlacar = labelPlacar;
            this.AtualizaPontos(this.Pontos);
            this._id = id;
        }


        // métodos
        public void AtualizaPontos(int pontos)
        {
            this.Pontos = pontos;
            if (this.labelPlacar.InvokeRequired)
            {
                this.labelPlacar.Invoke(new Action(() =>
                {
                    this.labelPlacar.Text = Convert.ToString(this.Pontos);
                }));
            }
            else
            {
                this.labelPlacar.Text = Convert.ToString(this.Pontos);
            }
        }
    }
}
