namespace ProjetoMoeda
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
            this.components = new System.ComponentModel.Container();
            this.button1 = new System.Windows.Forms.Button();
            this.timer1 = new System.Windows.Forms.Timer(this.components);
            this.pctbox = new System.Windows.Forms.PictureBox();
            this.groupBox1 = new System.Windows.Forms.GroupBox();
            this.radioTail = new System.Windows.Forms.RadioButton();
            this.radioHead = new System.Windows.Forms.RadioButton();
            ((System.ComponentModel.ISupportInitialize)(this.pctbox)).BeginInit();
            this.groupBox1.SuspendLayout();
            this.SuspendLayout();
            // 
            // button1
            // 
            this.button1.Font = new System.Drawing.Font("Microsoft Sans Serif", 16F);
            this.button1.Location = new System.Drawing.Point(12, 12);
            this.button1.Name = "button1";
            this.button1.Size = new System.Drawing.Size(251, 83);
            this.button1.TabIndex = 0;
            this.button1.Text = "Spin";
            this.button1.UseVisualStyleBackColor = true;
            this.button1.Click += new System.EventHandler(this.button1_Click);
            // 
            // timer1
            // 
            this.timer1.Tick += new System.EventHandler(this.timer1_Tick);
            // 
            // pctbox
            // 
            this.pctbox.Location = new System.Drawing.Point(280, 148);
            this.pctbox.Name = "pctbox";
            this.pctbox.Size = new System.Drawing.Size(160, 160);
            this.pctbox.SizeMode = System.Windows.Forms.PictureBoxSizeMode.AutoSize;
            this.pctbox.TabIndex = 1;
            this.pctbox.TabStop = false;
            // 
            // groupBox1
            // 
            this.groupBox1.Controls.Add(this.radioTail);
            this.groupBox1.Controls.Add(this.radioHead);
            this.groupBox1.Location = new System.Drawing.Point(269, 12);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Size = new System.Drawing.Size(497, 71);
            this.groupBox1.TabIndex = 2;
            this.groupBox1.TabStop = false;
            this.groupBox1.Text = "Escolha Cara ou Coroa:";
            // 
            // radioTail
            // 
            this.radioTail.AutoSize = true;
            this.radioTail.Location = new System.Drawing.Point(242, 20);
            this.radioTail.Name = "radioTail";
            this.radioTail.Size = new System.Drawing.Size(65, 20);
            this.radioTail.TabIndex = 1;
            this.radioTail.TabStop = true;
            this.radioTail.Text = "Coroa";
            this.radioTail.UseVisualStyleBackColor = true;
            // 
            // radioHead
            // 
            this.radioHead.AutoSize = true;
            this.radioHead.Location = new System.Drawing.Point(21, 21);
            this.radioHead.Name = "radioHead";
            this.radioHead.Size = new System.Drawing.Size(57, 20);
            this.radioHead.TabIndex = 0;
            this.radioHead.TabStop = true;
            this.radioHead.Text = "Cara";
            this.radioHead.UseVisualStyleBackColor = true;
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.groupBox1);
            this.Controls.Add(this.pctbox);
            this.Controls.Add(this.button1);
            this.Name = "Form1";
            this.Text = "Form1";
            ((System.ComponentModel.ISupportInitialize)(this.pctbox)).EndInit();
            this.groupBox1.ResumeLayout(false);
            this.groupBox1.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Button button1;
        private System.Windows.Forms.Timer timer1;
        private System.Windows.Forms.PictureBox pctbox;
        private System.Windows.Forms.GroupBox groupBox1;
        private System.Windows.Forms.RadioButton radioTail;
        private System.Windows.Forms.RadioButton radioHead;
    }
}

