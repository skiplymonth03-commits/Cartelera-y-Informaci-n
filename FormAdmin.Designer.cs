namespace Cartelera_y_Información
{
    partial class FormAdmin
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
            this.dataGridView1 = new System.Windows.Forms.DataGridView();
            this.panel1 = new System.Windows.Forms.Panel();
            this.btn_cerrarsesion = new System.Windows.Forms.Button();
            this.btn_eliminarusuario = new System.Windows.Forms.Button();
            this.btn_editarusuario = new System.Windows.Forms.Button();
            this.btn_nuevousuario = new System.Windows.Forms.Button();
            this.btn_cargarusuario = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).BeginInit();
            this.panel1.SuspendLayout();
            this.SuspendLayout();
            // 
            // dataGridView1
            // 
            this.dataGridView1.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dataGridView1.Location = new System.Drawing.Point(54, 89);
            this.dataGridView1.Name = "dataGridView1";
            this.dataGridView1.ReadOnly = true;
            this.dataGridView1.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dataGridView1.Size = new System.Drawing.Size(652, 322);
            this.dataGridView1.TabIndex = 0;
            this.dataGridView1.CellContentClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dataGridView1_CellContentClick);
            // 
            // panel1
            // 
            this.panel1.Controls.Add(this.btn_cerrarsesion);
            this.panel1.Controls.Add(this.btn_eliminarusuario);
            this.panel1.Controls.Add(this.btn_editarusuario);
            this.panel1.Controls.Add(this.btn_nuevousuario);
            this.panel1.Controls.Add(this.btn_cargarusuario);
            this.panel1.Location = new System.Drawing.Point(49, 12);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(657, 60);
            this.panel1.TabIndex = 1;
            // 
            // btn_cerrarsesion
            // 
            this.btn_cerrarsesion.Location = new System.Drawing.Point(553, 21);
            this.btn_cerrarsesion.Name = "btn_cerrarsesion";
            this.btn_cerrarsesion.Size = new System.Drawing.Size(75, 23);
            this.btn_cerrarsesion.TabIndex = 4;
            this.btn_cerrarsesion.Text = "cerrar sesion";
            this.btn_cerrarsesion.UseVisualStyleBackColor = true;
            this.btn_cerrarsesion.Click += new System.EventHandler(this.btn_cerrarsesion_Click);
            // 
            // btn_eliminarusuario
            // 
            this.btn_eliminarusuario.Location = new System.Drawing.Point(425, 21);
            this.btn_eliminarusuario.Name = "btn_eliminarusuario";
            this.btn_eliminarusuario.Size = new System.Drawing.Size(97, 23);
            this.btn_eliminarusuario.TabIndex = 3;
            this.btn_eliminarusuario.Text = "eliminar usuario";
            this.btn_eliminarusuario.UseVisualStyleBackColor = true;
            this.btn_eliminarusuario.Click += new System.EventHandler(this.btn_eliminarusuario_Click);
            // 
            // btn_editarusuario
            // 
            this.btn_editarusuario.Location = new System.Drawing.Point(285, 21);
            this.btn_editarusuario.Name = "btn_editarusuario";
            this.btn_editarusuario.Size = new System.Drawing.Size(84, 23);
            this.btn_editarusuario.TabIndex = 2;
            this.btn_editarusuario.Text = "editar usuario";
            this.btn_editarusuario.UseVisualStyleBackColor = true;
            this.btn_editarusuario.Click += new System.EventHandler(this.btn_editarusuario_Click);
            // 
            // btn_nuevousuario
            // 
            this.btn_nuevousuario.Location = new System.Drawing.Point(155, 21);
            this.btn_nuevousuario.Name = "btn_nuevousuario";
            this.btn_nuevousuario.Size = new System.Drawing.Size(95, 23);
            this.btn_nuevousuario.TabIndex = 1;
            this.btn_nuevousuario.Text = "nuevo usuario";
            this.btn_nuevousuario.UseVisualStyleBackColor = true;
            this.btn_nuevousuario.Click += new System.EventHandler(this.btn_nuevousuario_Click);
            // 
            // btn_cargarusuario
            // 
            this.btn_cargarusuario.Location = new System.Drawing.Point(26, 21);
            this.btn_cargarusuario.Name = "btn_cargarusuario";
            this.btn_cargarusuario.Size = new System.Drawing.Size(94, 23);
            this.btn_cargarusuario.TabIndex = 0;
            this.btn_cargarusuario.Text = "cargar usuarios";
            this.btn_cargarusuario.UseVisualStyleBackColor = true;
            this.btn_cargarusuario.Click += new System.EventHandler(this.btn_cargarusuario_Click);
            // 
            // FormAdmin
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(770, 450);
            this.Controls.Add(this.panel1);
            this.Controls.Add(this.dataGridView1);
            this.Name = "FormAdmin";
            this.Text = "FormAdmin";
            this.Load += new System.EventHandler(this.FormAdmin_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).EndInit();
            this.panel1.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.DataGridView dataGridView1;
        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.Button btn_cerrarsesion;
        private System.Windows.Forms.Button btn_eliminarusuario;
        private System.Windows.Forms.Button btn_editarusuario;
        private System.Windows.Forms.Button btn_nuevousuario;
        private System.Windows.Forms.Button btn_cargarusuario;
    }
}