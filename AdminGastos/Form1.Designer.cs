namespace AdminGastos
{
    partial class Form1
    {
        /// <summary>
        /// Variable del diseñador necesaria.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Limpiar los recursos que se estén usando.
        /// </summary>
        /// <param name="disposing">true si los recursos administrados se deben desechar; false en caso contrario.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Código generado por el Diseñador de Windows Forms

        /// <summary>
        /// Método necesario para admitir el Diseñador. No se puede modificar
        /// el contenido de este método con el editor de código.
        /// </summary>
        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Form1));
            this.label1 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.label5 = new System.Windows.Forms.Label();
            this.txtdescripcionG = new System.Windows.Forms.TextBox();
            this.tipo_gastos = new System.Windows.Forms.ComboBox();
            this.txtcantidad = new System.Windows.Forms.TextBox();
            this.añoG = new System.Windows.Forms.ComboBox();
            this.mesG = new System.Windows.Forms.ComboBox();
            this.diaG = new System.Windows.Forms.ComboBox();
            this.btnguardarG = new System.Windows.Forms.Button();
            this.label6 = new System.Windows.Forms.Label();
            this.label7 = new System.Windows.Forms.Label();
            this.label8 = new System.Windows.Forms.Label();
            this.label9 = new System.Windows.Forms.Label();
            this.txtdescripcionI = new System.Windows.Forms.TextBox();
            this.txtcantidadI = new System.Windows.Forms.TextBox();
            this.label10 = new System.Windows.Forms.Label();
            this.tipo_ingreso = new System.Windows.Forms.ComboBox();
            this.añoI = new System.Windows.Forms.ComboBox();
            this.mesI = new System.Windows.Forms.ComboBox();
            this.diaI = new System.Windows.Forms.ComboBox();
            this.btnguardarI = new System.Windows.Forms.Button();
            this.button3 = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.BackColor = System.Drawing.Color.Transparent;
            this.label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 26.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.ForeColor = System.Drawing.Color.White;
            this.label1.Location = new System.Drawing.Point(30, 80);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(213, 39);
            this.label1.TabIndex = 0;
            this.label1.Text = "descripcion: ";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.BackColor = System.Drawing.Color.Transparent;
            this.label2.Font = new System.Drawing.Font("Microsoft Sans Serif", 26.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.ForeColor = System.Drawing.Color.White;
            this.label2.Location = new System.Drawing.Point(30, 141);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(83, 39);
            this.label2.TabIndex = 1;
            this.label2.Text = "tipo:";
            this.label2.Click += new System.EventHandler(this.label2_Click);
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.BackColor = System.Drawing.Color.Transparent;
            this.label3.Font = new System.Drawing.Font("Microsoft Sans Serif", 26.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label3.ForeColor = System.Drawing.Color.White;
            this.label3.Location = new System.Drawing.Point(33, 208);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(167, 39);
            this.label3.TabIndex = 2;
            this.label3.Text = "cantidad: ";
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.BackColor = System.Drawing.Color.Transparent;
            this.label4.Font = new System.Drawing.Font("Microsoft Sans Serif", 26.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label4.ForeColor = System.Drawing.Color.White;
            this.label4.Location = new System.Drawing.Point(33, 276);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(102, 39);
            this.label4.TabIndex = 3;
            this.label4.Text = "fecha";
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.BackColor = System.Drawing.Color.Transparent;
            this.label5.Font = new System.Drawing.Font("Microsoft Sans Serif", 26.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label5.ForeColor = System.Drawing.Color.White;
            this.label5.Location = new System.Drawing.Point(78, 22);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(237, 39);
            this.label5.TabIndex = 4;
            this.label5.Text = "ingresar gasto";
            // 
            // txtdescripcionG
            // 
            this.txtdescripcionG.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.txtdescripcionG.Font = new System.Drawing.Font("Microsoft Sans Serif", 26.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtdescripcionG.Location = new System.Drawing.Point(255, 82);
            this.txtdescripcionG.Name = "txtdescripcionG";
            this.txtdescripcionG.Size = new System.Drawing.Size(184, 40);
            this.txtdescripcionG.TabIndex = 5;
            // 
            // tipo_gastos
            // 
            this.tipo_gastos.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.tipo_gastos.Font = new System.Drawing.Font("Microsoft Sans Serif", 26.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.tipo_gastos.FormattingEnabled = true;
            this.tipo_gastos.Location = new System.Drawing.Point(120, 141);
            this.tipo_gastos.Name = "tipo_gastos";
            this.tipo_gastos.Size = new System.Drawing.Size(210, 47);
            this.tipo_gastos.TabIndex = 6;
            // 
            // txtcantidad
            // 
            this.txtcantidad.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.txtcantidad.Font = new System.Drawing.Font("Microsoft Sans Serif", 26.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtcantidad.Location = new System.Drawing.Point(208, 208);
            this.txtcantidad.Name = "txtcantidad";
            this.txtcantidad.Size = new System.Drawing.Size(144, 40);
            this.txtcantidad.TabIndex = 7;
            // 
            // añoG
            // 
            this.añoG.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.añoG.Font = new System.Drawing.Font("Microsoft Sans Serif", 26.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.añoG.FormattingEnabled = true;
            this.añoG.Location = new System.Drawing.Point(141, 276);
            this.añoG.Name = "añoG";
            this.añoG.Size = new System.Drawing.Size(119, 47);
            this.añoG.TabIndex = 8;
            // 
            // mesG
            // 
            this.mesG.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.mesG.Font = new System.Drawing.Font("Microsoft Sans Serif", 26.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.mesG.FormattingEnabled = true;
            this.mesG.Location = new System.Drawing.Point(290, 276);
            this.mesG.Name = "mesG";
            this.mesG.Size = new System.Drawing.Size(65, 47);
            this.mesG.TabIndex = 9;
            // 
            // diaG
            // 
            this.diaG.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.diaG.Font = new System.Drawing.Font("Microsoft Sans Serif", 26.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.diaG.FormattingEnabled = true;
            this.diaG.Location = new System.Drawing.Point(375, 276);
            this.diaG.Name = "diaG";
            this.diaG.Size = new System.Drawing.Size(64, 47);
            this.diaG.TabIndex = 9;
            this.diaG.SelectedIndexChanged += new System.EventHandler(this.diaG_SelectedIndexChanged);
            // 
            // btnguardarG
            // 
            this.btnguardarG.FlatStyle = System.Windows.Forms.FlatStyle.System;
            this.btnguardarG.Font = new System.Drawing.Font("Microsoft Sans Serif", 26.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnguardarG.Location = new System.Drawing.Point(141, 345);
            this.btnguardarG.Name = "btnguardarG";
            this.btnguardarG.Size = new System.Drawing.Size(156, 97);
            this.btnguardarG.TabIndex = 10;
            this.btnguardarG.Text = "ingresar gastos";
            this.btnguardarG.UseVisualStyleBackColor = true;
            this.btnguardarG.Click += new System.EventHandler(this.btnguardarG_Click_1);
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.BackColor = System.Drawing.Color.Transparent;
            this.label6.Font = new System.Drawing.Font("Microsoft Sans Serif", 26.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label6.ForeColor = System.Drawing.Color.White;
            this.label6.Location = new System.Drawing.Point(501, 84);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(213, 39);
            this.label6.TabIndex = 0;
            this.label6.Text = "descripcion: ";
            // 
            // label7
            // 
            this.label7.AutoSize = true;
            this.label7.BackColor = System.Drawing.Color.Transparent;
            this.label7.Font = new System.Drawing.Font("Microsoft Sans Serif", 26.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label7.ForeColor = System.Drawing.Color.White;
            this.label7.Location = new System.Drawing.Point(501, 149);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(83, 39);
            this.label7.TabIndex = 1;
            this.label7.Text = "tipo:";
            this.label7.Click += new System.EventHandler(this.label2_Click);
            // 
            // label8
            // 
            this.label8.AutoSize = true;
            this.label8.BackColor = System.Drawing.Color.Transparent;
            this.label8.Font = new System.Drawing.Font("Microsoft Sans Serif", 26.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label8.ForeColor = System.Drawing.Color.White;
            this.label8.Location = new System.Drawing.Point(504, 221);
            this.label8.Name = "label8";
            this.label8.Size = new System.Drawing.Size(167, 39);
            this.label8.TabIndex = 2;
            this.label8.Text = "cantidad: ";
            // 
            // label9
            // 
            this.label9.AutoSize = true;
            this.label9.BackColor = System.Drawing.Color.Transparent;
            this.label9.Font = new System.Drawing.Font("Microsoft Sans Serif", 26.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label9.ForeColor = System.Drawing.Color.White;
            this.label9.Location = new System.Drawing.Point(504, 283);
            this.label9.Name = "label9";
            this.label9.Size = new System.Drawing.Size(102, 39);
            this.label9.TabIndex = 3;
            this.label9.Text = "fecha";
            // 
            // txtdescripcionI
            // 
            this.txtdescripcionI.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.txtdescripcionI.Font = new System.Drawing.Font("Microsoft Sans Serif", 26.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtdescripcionI.Location = new System.Drawing.Point(721, 84);
            this.txtdescripcionI.Name = "txtdescripcionI";
            this.txtdescripcionI.Size = new System.Drawing.Size(186, 40);
            this.txtdescripcionI.TabIndex = 11;
            // 
            // txtcantidadI
            // 
            this.txtcantidadI.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.txtcantidadI.Font = new System.Drawing.Font("Microsoft Sans Serif", 26.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtcantidadI.Location = new System.Drawing.Point(707, 221);
            this.txtcantidadI.Name = "txtcantidadI";
            this.txtcantidadI.Size = new System.Drawing.Size(100, 40);
            this.txtcantidadI.TabIndex = 13;
            // 
            // label10
            // 
            this.label10.AutoSize = true;
            this.label10.BackColor = System.Drawing.Color.Transparent;
            this.label10.Font = new System.Drawing.Font("Microsoft Sans Serif", 26.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label10.ForeColor = System.Drawing.Color.White;
            this.label10.Location = new System.Drawing.Point(606, 22);
            this.label10.Name = "label10";
            this.label10.Size = new System.Drawing.Size(284, 39);
            this.label10.TabIndex = 4;
            this.label10.Text = "ingresar ingresos";
            // 
            // tipo_ingreso
            // 
            this.tipo_ingreso.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.tipo_ingreso.Font = new System.Drawing.Font("Microsoft Sans Serif", 26.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.tipo_ingreso.FormattingEnabled = true;
            this.tipo_ingreso.Location = new System.Drawing.Point(707, 149);
            this.tipo_ingreso.Name = "tipo_ingreso";
            this.tipo_ingreso.Size = new System.Drawing.Size(167, 47);
            this.tipo_ingreso.TabIndex = 15;
            // 
            // añoI
            // 
            this.añoI.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.añoI.Font = new System.Drawing.Font("Microsoft Sans Serif", 26.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.añoI.FormattingEnabled = true;
            this.añoI.Location = new System.Drawing.Point(613, 280);
            this.añoI.Name = "añoI";
            this.añoI.Size = new System.Drawing.Size(101, 47);
            this.añoI.TabIndex = 16;
            // 
            // mesI
            // 
            this.mesI.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.mesI.Font = new System.Drawing.Font("Microsoft Sans Serif", 26.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.mesI.FormattingEnabled = true;
            this.mesI.Location = new System.Drawing.Point(740, 280);
            this.mesI.Name = "mesI";
            this.mesI.Size = new System.Drawing.Size(81, 47);
            this.mesI.TabIndex = 17;
            // 
            // diaI
            // 
            this.diaI.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.diaI.Font = new System.Drawing.Font("Microsoft Sans Serif", 26.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.diaI.FormattingEnabled = true;
            this.diaI.Location = new System.Drawing.Point(840, 280);
            this.diaI.Name = "diaI";
            this.diaI.Size = new System.Drawing.Size(67, 47);
            this.diaI.TabIndex = 18;
            // 
            // btnguardarI
            // 
            this.btnguardarI.FlatStyle = System.Windows.Forms.FlatStyle.System;
            this.btnguardarI.Font = new System.Drawing.Font("Microsoft Sans Serif", 26.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnguardarI.Location = new System.Drawing.Point(686, 345);
            this.btnguardarI.Name = "btnguardarI";
            this.btnguardarI.Size = new System.Drawing.Size(167, 97);
            this.btnguardarI.TabIndex = 19;
            this.btnguardarI.Text = "ingresar ingresos";
            this.btnguardarI.UseVisualStyleBackColor = true;
            this.btnguardarI.Click += new System.EventHandler(this.btnguardarI_Click);
            // 
            // button3
            // 
            this.button3.FlatStyle = System.Windows.Forms.FlatStyle.System;
            this.button3.Font = new System.Drawing.Font("Microsoft Sans Serif", 26.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.button3.Location = new System.Drawing.Point(416, 430);
            this.button3.Name = "button3";
            this.button3.Size = new System.Drawing.Size(122, 42);
            this.button3.TabIndex = 20;
            this.button3.Text = "volver";
            this.button3.UseVisualStyleBackColor = true;
            this.button3.Click += new System.EventHandler(this.button3_Click);
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackgroundImage = ((System.Drawing.Image)(resources.GetObject("$this.BackgroundImage")));
            this.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.ClientSize = new System.Drawing.Size(1344, 503);
            this.Controls.Add(this.button3);
            this.Controls.Add(this.btnguardarI);
            this.Controls.Add(this.diaI);
            this.Controls.Add(this.mesI);
            this.Controls.Add(this.añoI);
            this.Controls.Add(this.tipo_ingreso);
            this.Controls.Add(this.txtcantidadI);
            this.Controls.Add(this.txtdescripcionI);
            this.Controls.Add(this.btnguardarG);
            this.Controls.Add(this.diaG);
            this.Controls.Add(this.mesG);
            this.Controls.Add(this.añoG);
            this.Controls.Add(this.txtcantidad);
            this.Controls.Add(this.tipo_gastos);
            this.Controls.Add(this.txtdescripcionG);
            this.Controls.Add(this.label10);
            this.Controls.Add(this.label5);
            this.Controls.Add(this.label9);
            this.Controls.Add(this.label8);
            this.Controls.Add(this.label4);
            this.Controls.Add(this.label7);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.label6);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.label1);
            this.Name = "Form1";
            this.Text = "Form1";
            this.Load += new System.EventHandler(this.Form1_Load);
            this.Leave += new System.EventHandler(this.Form1_Leave);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.TextBox txtdescripcionG;
        private System.Windows.Forms.ComboBox tipo_gastos;
        private System.Windows.Forms.TextBox txtcantidad;
        private System.Windows.Forms.ComboBox añoG;
        private System.Windows.Forms.ComboBox mesG;
        private System.Windows.Forms.ComboBox diaG;
        private System.Windows.Forms.Button btnguardarG;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.Label label7;
        private System.Windows.Forms.Label label8;
        private System.Windows.Forms.Label label9;
        private System.Windows.Forms.TextBox txtdescripcionI;
        private System.Windows.Forms.TextBox txtcantidadI;
        private System.Windows.Forms.Label label10;
        private System.Windows.Forms.ComboBox tipo_ingreso;
        private System.Windows.Forms.ComboBox añoI;
        private System.Windows.Forms.ComboBox mesI;
        private System.Windows.Forms.ComboBox diaI;
        private System.Windows.Forms.Button btnguardarI;
        private System.Windows.Forms.Button button3;
    }
}

