namespace Cartelera_y_Información
{
    partial class RecuperarPassword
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
            this.btn_regresar = new System.Windows.Forms.Button();
            this.lbl_correo = new System.Windows.Forms.Label();
            this.lbl_tele = new System.Windows.Forms.Label();
            this.lbl_nuevacontra = new System.Windows.Forms.Label();
            this.txt_correo = new System.Windows.Forms.TextBox();
            this.txt_tele = new System.Windows.Forms.TextBox();
            this.txt_nuevacontra = new System.Windows.Forms.TextBox();
            this.btn_recuperar = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // btn_regresar
            // 
            this.btn_regresar.Location = new System.Drawing.Point(12, 12);
            this.btn_regresar.Name = "btn_regresar";
            this.btn_regresar.Size = new System.Drawing.Size(107, 50);
            this.btn_regresar.TabIndex = 0;
            this.btn_regresar.Text = "regresar";
            this.btn_regresar.UseVisualStyleBackColor = true;
            this.btn_regresar.Click += new System.EventHandler(this.btn_regresar_Click);
            // 
            // lbl_correo
            // 
            this.lbl_correo.AutoSize = true;
            this.lbl_correo.Location = new System.Drawing.Point(120, 124);
            this.lbl_correo.Name = "lbl_correo";
            this.lbl_correo.Size = new System.Drawing.Size(143, 13);
            this.lbl_correo.TabIndex = 1;
            this.lbl_correo.Text = "ingrese su correo electronico";
            // 
            // lbl_tele
            // 
            this.lbl_tele.AutoSize = true;
            this.lbl_tele.Location = new System.Drawing.Point(120, 201);
            this.lbl_tele.Name = "lbl_tele";
            this.lbl_tele.Size = new System.Drawing.Size(149, 13);
            this.lbl_tele.TabIndex = 2;
            this.lbl_tele.Text = "ingrese su numero de telefono";
            // 
            // lbl_nuevacontra
            // 
            this.lbl_nuevacontra.AutoSize = true;
            this.lbl_nuevacontra.Location = new System.Drawing.Point(134, 285);
            this.lbl_nuevacontra.Name = "lbl_nuevacontra";
            this.lbl_nuevacontra.Size = new System.Drawing.Size(93, 13);
            this.lbl_nuevacontra.TabIndex = 3;
            this.lbl_nuevacontra.Text = "nueva contraseña";
            // 
            // txt_correo
            // 
            this.txt_correo.Location = new System.Drawing.Point(309, 121);
            this.txt_correo.Name = "txt_correo";
            this.txt_correo.Size = new System.Drawing.Size(146, 20);
            this.txt_correo.TabIndex = 4;
            // 
            // txt_tele
            // 
            this.txt_tele.Location = new System.Drawing.Point(309, 198);
            this.txt_tele.Name = "txt_tele";
            this.txt_tele.Size = new System.Drawing.Size(146, 20);
            this.txt_tele.TabIndex = 5;
            // 
            // txt_nuevacontra
            // 
            this.txt_nuevacontra.Location = new System.Drawing.Point(309, 282);
            this.txt_nuevacontra.Name = "txt_nuevacontra";
            this.txt_nuevacontra.Size = new System.Drawing.Size(146, 20);
            this.txt_nuevacontra.TabIndex = 6;
            // 
            // btn_recuperar
            // 
            this.btn_recuperar.Location = new System.Drawing.Point(309, 352);
            this.btn_recuperar.Name = "btn_recuperar";
            this.btn_recuperar.Size = new System.Drawing.Size(113, 53);
            this.btn_recuperar.TabIndex = 7;
            this.btn_recuperar.Text = "recuperar";
            this.btn_recuperar.UseVisualStyleBackColor = true;
            this.btn_recuperar.Click += new System.EventHandler(this.btn_recuperar_Click);
            // 
            // RecuperarPassword
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.btn_recuperar);
            this.Controls.Add(this.txt_nuevacontra);
            this.Controls.Add(this.txt_tele);
            this.Controls.Add(this.txt_correo);
            this.Controls.Add(this.lbl_nuevacontra);
            this.Controls.Add(this.lbl_tele);
            this.Controls.Add(this.lbl_correo);
            this.Controls.Add(this.btn_regresar);
            this.Name = "RecuperarPassword";
            this.Text = "RecuperarPassword";
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Button btn_regresar;
        private System.Windows.Forms.Label lbl_correo;
        private System.Windows.Forms.Label lbl_tele;
        private System.Windows.Forms.Label lbl_nuevacontra;
        private System.Windows.Forms.TextBox txt_correo;
        private System.Windows.Forms.TextBox txt_tele;
        private System.Windows.Forms.TextBox txt_nuevacontra;
        private System.Windows.Forms.Button btn_recuperar;
    }
}