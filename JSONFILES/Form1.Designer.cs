namespace JSONFILES
{
    partial class Form1
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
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
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            dgvDatos = new DataGridView();
            btnColumna = new Button();
            btnCrear = new Button();
            btnCargar = new Button();
            btnEliminar = new Button();
            txtColumna = new TextBox();
            ofdJson = new OpenFileDialog();
            ((System.ComponentModel.ISupportInitialize)dgvDatos).BeginInit();
            SuspendLayout();
            // 
            // dgvDatos
            // 
            dgvDatos.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvDatos.Location = new Point(12, 12);
            dgvDatos.Name = "dgvDatos";
            dgvDatos.RowHeadersWidth = 51;
            dgvDatos.Size = new Size(695, 342);
            dgvDatos.TabIndex = 0;
            // 
            // btnColumna
            // 
            btnColumna.Location = new Point(533, 360);
            btnColumna.Name = "btnColumna";
            btnColumna.Size = new Size(94, 29);
            btnColumna.TabIndex = 1;
            btnColumna.Text = "+Columna";
            btnColumna.UseVisualStyleBackColor = true;
            btnColumna.Click += btnColumna_Click;
            // 
            // btnCrear
            // 
            btnCrear.Location = new Point(12, 360);
            btnCrear.Name = "btnCrear";
            btnCrear.Size = new Size(94, 29);
            btnCrear.TabIndex = 2;
            btnCrear.Text = "Crear JSON";
            btnCrear.UseVisualStyleBackColor = true;
            btnCrear.Click += btnCrear_Click;
            // 
            // btnCargar
            // 
            btnCargar.Location = new Point(112, 360);
            btnCargar.Name = "btnCargar";
            btnCargar.Size = new Size(105, 29);
            btnCargar.TabIndex = 3;
            btnCargar.Text = "Cargar JSON";
            btnCargar.UseVisualStyleBackColor = true;
            btnCargar.Click += btnCargar_Click;
            // 
            // btnEliminar
            // 
            btnEliminar.Location = new Point(223, 360);
            btnEliminar.Name = "btnEliminar";
            btnEliminar.Size = new Size(110, 29);
            btnEliminar.TabIndex = 4;
            btnEliminar.Text = "Eliminar JSON";
            btnEliminar.UseVisualStyleBackColor = true;
            btnEliminar.Click += btnEliminar_Click;
            // 
            // txtColumna
            // 
            txtColumna.Location = new Point(533, 395);
            txtColumna.Name = "txtColumna";
            txtColumna.Size = new Size(174, 27);
            txtColumna.TabIndex = 7;
            txtColumna.KeyPress += txtColumna_KeyPress;
            // 
            // ofdJson
            // 
            ofdJson.FileName = "openFileDialog1";
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(718, 450);
            Controls.Add(txtColumna);
            Controls.Add(btnEliminar);
            Controls.Add(btnCargar);
            Controls.Add(btnCrear);
            Controls.Add(btnColumna);
            Controls.Add(dgvDatos);
            Name = "Form1";
            Text = "Form1";
            Load += Form1_Load;
            ((System.ComponentModel.ISupportInitialize)dgvDatos).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private DataGridView dgvDatos;
        private Button btnColumna;
        private Button btnCrear;
        private Button btnCargar;
        private Button btnEliminar;
        private TextBox txtColumna;
        private OpenFileDialog ofdJson;
    }
}
