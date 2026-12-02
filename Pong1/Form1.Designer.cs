namespace Pong1
{
    partial class Form1
    {
        /// <summary>
        /// Variável de designer necessária.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Limpar os recursos que estão sendo usados.
        /// </summary>
        /// <param name="disposing">true se for necessário descartar os recursos gerenciados; caso contrário, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Código gerado pelo Windows Form Designer

        /// <summary>
        /// Método necessário para suporte ao Designer - não modifique 
        /// o conteúdo deste método com o editor de código.
        /// </summary>
        private void InitializeComponent()
        {
            this.btnPausar = new System.Windows.Forms.Button();
            this.labelEsq = new System.Windows.Forms.Label();
            this.labelDir = new System.Windows.Forms.Label();
            this.btnIniciar = new System.Windows.Forms.Button();
            this.pictureRaqueteDir = new System.Windows.Forms.PictureBox();
            this.pictureRaqueteEsq = new System.Windows.Forms.PictureBox();
            this.pictureBola = new System.Windows.Forms.PictureBox();
            this.btnReiniciar = new System.Windows.Forms.Button();
            this.labelVencedor = new System.Windows.Forms.Label();
            ((System.ComponentModel.ISupportInitialize)(this.pictureRaqueteDir)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureRaqueteEsq)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBola)).BeginInit();
            this.SuspendLayout();
            // 
            // btnPausar
            // 
            this.btnPausar.Font = new System.Drawing.Font("Microsoft Sans Serif", 15F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnPausar.Location = new System.Drawing.Point(349, 12);
            this.btnPausar.Name = "btnPausar";
            this.btnPausar.Size = new System.Drawing.Size(106, 38);
            this.btnPausar.TabIndex = 14;
            this.btnPausar.Text = "Pausar";
            this.btnPausar.UseVisualStyleBackColor = true;
            this.btnPausar.Click += new System.EventHandler(this.btnPausar_Click);
            // 
            // labelEsq
            // 
            this.labelEsq.AutoSize = true;
            this.labelEsq.Font = new System.Drawing.Font("Microsoft Sans Serif", 175F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.labelEsq.ForeColor = System.Drawing.SystemColors.ActiveCaption;
            this.labelEsq.Location = new System.Drawing.Point(70, 53);
            this.labelEsq.Name = "labelEsq";
            this.labelEsq.Size = new System.Drawing.Size(242, 265);
            this.labelEsq.TabIndex = 12;
            this.labelEsq.Text = "0";
            this.labelEsq.Click += new System.EventHandler(this.labelEsq_Click);
            // 
            // labelDir
            // 
            this.labelDir.AutoSize = true;
            this.labelDir.Font = new System.Drawing.Font("Microsoft Sans Serif", 175F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.labelDir.ForeColor = System.Drawing.SystemColors.ActiveCaption;
            this.labelDir.Location = new System.Drawing.Point(470, 53);
            this.labelDir.Name = "labelDir";
            this.labelDir.Size = new System.Drawing.Size(242, 265);
            this.labelDir.TabIndex = 11;
            this.labelDir.Text = "0";
            // 
            // btnIniciar
            // 
            this.btnIniciar.Font = new System.Drawing.Font("Microsoft Sans Serif", 15F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnIniciar.Location = new System.Drawing.Point(237, 12);
            this.btnIniciar.Name = "btnIniciar";
            this.btnIniciar.Size = new System.Drawing.Size(106, 38);
            this.btnIniciar.TabIndex = 9;
            this.btnIniciar.Text = "Iniciar";
            this.btnIniciar.UseVisualStyleBackColor = true;
            this.btnIniciar.Click += new System.EventHandler(this.btnIniciar_Click);
            // 
            // pictureRaqueteDir
            // 
            this.pictureRaqueteDir.BackgroundImage = global::Pong1.Properties.Resources.raquete;
            this.pictureRaqueteDir.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Zoom;
            this.pictureRaqueteDir.Location = new System.Drawing.Point(735, 144);
            this.pictureRaqueteDir.Name = "pictureRaqueteDir";
            this.pictureRaqueteDir.Size = new System.Drawing.Size(53, 99);
            this.pictureRaqueteDir.TabIndex = 17;
            this.pictureRaqueteDir.TabStop = false;
            // 
            // pictureRaqueteEsq
            // 
            this.pictureRaqueteEsq.BackgroundImage = global::Pong1.Properties.Resources.raquete;
            this.pictureRaqueteEsq.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Zoom;
            this.pictureRaqueteEsq.Location = new System.Drawing.Point(28, 144);
            this.pictureRaqueteEsq.Name = "pictureRaqueteEsq";
            this.pictureRaqueteEsq.Size = new System.Drawing.Size(53, 99);
            this.pictureRaqueteEsq.TabIndex = 16;
            this.pictureRaqueteEsq.TabStop = false;
            // 
            // pictureBola
            // 
            this.pictureBola.BackgroundImage = global::Pong1.Properties.Resources.bola;
            this.pictureBola.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Zoom;
            this.pictureBola.Location = new System.Drawing.Point(364, 173);
            this.pictureBola.Name = "pictureBola";
            this.pictureBola.Size = new System.Drawing.Size(52, 50);
            this.pictureBola.TabIndex = 15;
            this.pictureBola.TabStop = false;
            // 
            // btnReiniciar
            // 
            this.btnReiniciar.Font = new System.Drawing.Font("Microsoft Sans Serif", 15F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnReiniciar.Location = new System.Drawing.Point(461, 12);
            this.btnReiniciar.Name = "btnReiniciar";
            this.btnReiniciar.Size = new System.Drawing.Size(106, 38);
            this.btnReiniciar.TabIndex = 18;
            this.btnReiniciar.Text = "Reiniciar";
            this.btnReiniciar.UseVisualStyleBackColor = true;
            this.btnReiniciar.Click += new System.EventHandler(this.btnReiniciar_Click);
            // 
            // labelVencedor
            // 
            this.labelVencedor.AutoSize = true;
            this.labelVencedor.Font = new System.Drawing.Font("Microsoft Sans Serif", 30F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.labelVencedor.ForeColor = System.Drawing.SystemColors.ActiveCaption;
            this.labelVencedor.Location = new System.Drawing.Point(353, 56);
            this.labelVencedor.Name = "labelVencedor";
            this.labelVencedor.Size = new System.Drawing.Size(0, 46);
            this.labelVencedor.TabIndex = 19;
            this.labelVencedor.Click += new System.EventHandler(this.labelVencedor_Click);
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.labelVencedor);
            this.Controls.Add(this.btnReiniciar);
            this.Controls.Add(this.pictureRaqueteDir);
            this.Controls.Add(this.pictureRaqueteEsq);
            this.Controls.Add(this.pictureBola);
            this.Controls.Add(this.btnPausar);
            this.Controls.Add(this.labelEsq);
            this.Controls.Add(this.labelDir);
            this.Controls.Add(this.btnIniciar);
            this.Name = "Form1";
            this.Text = "Form1";
            this.Load += new System.EventHandler(this.Form1_Load);
            this.Resize += new System.EventHandler(this.Form1_Resize);
            ((System.ComponentModel.ISupportInitialize)(this.pictureRaqueteDir)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureRaqueteEsq)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBola)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion
        private System.Windows.Forms.Button btnPausar;
        private System.Windows.Forms.Label labelEsq;
        private System.Windows.Forms.Label labelDir;
        private System.Windows.Forms.Button btnIniciar;
        private System.Windows.Forms.PictureBox pictureBola;
        private System.Windows.Forms.PictureBox pictureRaqueteEsq;
        private System.Windows.Forms.PictureBox pictureRaqueteDir;
        private System.Windows.Forms.Button btnReiniciar;
        private System.Windows.Forms.Label labelVencedor;
    }
}

