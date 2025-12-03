namespace TPAvetor
{
    partial class frmex2
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.resultado = new System.Windows.Forms.TextBox();
            this.txtA = new System.Windows.Forms.TextBox();
            this.btnadd = new System.Windows.Forms.Button();
            this.btncalc = new System.Windows.Forms.Button();
            this.btnlimp = new System.Windows.Forms.Button();
            this.btnvolt = new System.Windows.Forms.Button();
            this.btnconverter = new System.Windows.Forms.Button();
            this.label1 = new System.Windows.Forms.Label();
            this.SuspendLayout();
            // 
            // resultado
            // 
            this.resultado.Enabled = false;
            this.resultado.Font = new System.Drawing.Font("Arial", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.resultado.Location = new System.Drawing.Point(423, 135);
            this.resultado.Multiline = true;
            this.resultado.Name = "resultado";
            this.resultado.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
            this.resultado.Size = new System.Drawing.Size(142, 117);
            this.resultado.TabIndex = 10;
            this.resultado.TextChanged += new System.EventHandler(this.resultado_TextChanged);
            // 
            // txtA
            // 
            this.txtA.Font = new System.Drawing.Font("Arial", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtA.Location = new System.Drawing.Point(172, 135);
            this.txtA.Name = "txtA";
            this.txtA.Size = new System.Drawing.Size(111, 26);
            this.txtA.TabIndex = 11;
            // 
            // btnadd
            // 
            this.btnadd.Font = new System.Drawing.Font("Arial", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnadd.Location = new System.Drawing.Point(172, 189);
            this.btnadd.Name = "btnadd";
            this.btnadd.Size = new System.Drawing.Size(111, 28);
            this.btnadd.TabIndex = 12;
            this.btnadd.Text = "adicionar";
            this.btnadd.UseVisualStyleBackColor = true;
            this.btnadd.Click += new System.EventHandler(this.btnadd_Click);
            // 
            // btncalc
            // 
            this.btncalc.Font = new System.Drawing.Font("Arial", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btncalc.Location = new System.Drawing.Point(172, 332);
            this.btncalc.Name = "btncalc";
            this.btncalc.Size = new System.Drawing.Size(82, 28);
            this.btncalc.TabIndex = 13;
            this.btncalc.Text = "calcular";
            this.btncalc.UseVisualStyleBackColor = true;
            this.btncalc.Click += new System.EventHandler(this.btncalc_Click);
            // 
            // btnlimp
            // 
            this.btnlimp.Font = new System.Drawing.Font("Arial", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnlimp.Location = new System.Drawing.Point(318, 332);
            this.btnlimp.Name = "btnlimp";
            this.btnlimp.Size = new System.Drawing.Size(81, 28);
            this.btnlimp.TabIndex = 14;
            this.btnlimp.Text = "limpar";
            this.btnlimp.UseVisualStyleBackColor = true;
            this.btnlimp.Click += new System.EventHandler(this.btnlimp_Click);
            // 
            // btnvolt
            // 
            this.btnvolt.Font = new System.Drawing.Font("Arial", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnvolt.Location = new System.Drawing.Point(450, 332);
            this.btnvolt.Name = "btnvolt";
            this.btnvolt.Size = new System.Drawing.Size(75, 28);
            this.btnvolt.TabIndex = 15;
            this.btnvolt.Text = "voltar";
            this.btnvolt.UseVisualStyleBackColor = true;
            this.btnvolt.Click += new System.EventHandler(this.btnvolt_Click);
            // 
            // btnconverter
            // 
            this.btnconverter.BackColor = System.Drawing.Color.Teal;
            this.btnconverter.BackgroundImageLayout = System.Windows.Forms.ImageLayout.None;
            this.btnconverter.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnconverter.Font = new System.Drawing.Font("Arial", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnconverter.ForeColor = System.Drawing.SystemColors.ControlLightLight;
            this.btnconverter.Location = new System.Drawing.Point(172, 237);
            this.btnconverter.Name = "btnconverter";
            this.btnconverter.Size = new System.Drawing.Size(111, 28);
            this.btnconverter.TabIndex = 16;
            this.btnconverter.Text = "converter";
            this.btnconverter.UseVisualStyleBackColor = false;
            this.btnconverter.Click += new System.EventHandler(this.btnconverter_Click);
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Arial", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.Location = new System.Drawing.Point(447, 115);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(78, 17);
            this.label1.TabIndex = 17;
            this.label1.Text = "Resultado:";
            // 
            // frmex2
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.btnconverter);
            this.Controls.Add(this.btnvolt);
            this.Controls.Add(this.btnlimp);
            this.Controls.Add(this.btncalc);
            this.Controls.Add(this.btnadd);
            this.Controls.Add(this.txtA);
            this.Controls.Add(this.resultado);
            this.Name = "frmex2";
            this.Text = "Ex. 2";
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.TextBox resultado;
        private System.Windows.Forms.TextBox txtA;
        private System.Windows.Forms.Button btnadd;
        private System.Windows.Forms.Button btncalc;
        private System.Windows.Forms.Button btnlimp;
        private System.Windows.Forms.Button btnvolt;
        private System.Windows.Forms.Button btnconverter;
        private System.Windows.Forms.Label label1;
    }
}