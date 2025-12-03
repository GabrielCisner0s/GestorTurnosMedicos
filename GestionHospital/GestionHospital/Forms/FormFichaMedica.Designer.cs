namespace GestionHospital.Forms
{
    partial class FormFichaMedica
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(FormFichaMedica));
            txtConsultas = new TextBox();
            txtDiagnosticos = new TextBox();
            txtPrescripciones = new TextBox();
            txtObservaciones = new TextBox();
            txtBuscar = new TextBox();
            label1 = new Label();
            label2 = new Label();
            label3 = new Label();
            label4 = new Label();
            label5 = new Label();
            btnGuardar = new Button();
            btnEliminar = new Button();
            dgvPacientes = new DataGridView();
            pictureBox1 = new PictureBox();
            panelFicha = new Panel();
            lblObservaciones = new Label();
            lblPrescripciones = new Label();
            lblDiagnosticos = new Label();
            lblConsultas = new Label();
            label6 = new Label();
            ((System.ComponentModel.ISupportInitialize)dgvPacientes).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            panelFicha.SuspendLayout();
            SuspendLayout();
            // 
            // txtConsultas
            // 
            txtConsultas.Location = new Point(274, 28);
            txtConsultas.Name = "txtConsultas";
            txtConsultas.PlaceholderText = "ej:Dolor abdominal";
            txtConsultas.Size = new Size(148, 23);
            txtConsultas.TabIndex = 0;
            // 
            // txtDiagnosticos
            // 
            txtDiagnosticos.Location = new Point(274, 102);
            txtDiagnosticos.Name = "txtDiagnosticos";
            txtDiagnosticos.PlaceholderText = "ej:deshidratación";
            txtDiagnosticos.Size = new Size(148, 23);
            txtDiagnosticos.TabIndex = 1;
            // 
            // txtPrescripciones
            // 
            txtPrescripciones.Location = new Point(274, 64);
            txtPrescripciones.Name = "txtPrescripciones";
            txtPrescripciones.PlaceholderText = "ej:Tomar 2L de agua al día";
            txtPrescripciones.Size = new Size(148, 23);
            txtPrescripciones.TabIndex = 2;
            // 
            // txtObservaciones
            // 
            txtObservaciones.Location = new Point(274, 141);
            txtObservaciones.Name = "txtObservaciones";
            txtObservaciones.PlaceholderText = "ej:cuadro leve de deshidratación";
            txtObservaciones.Size = new Size(148, 23);
            txtObservaciones.TabIndex = 3;
            // 
            // txtBuscar
            // 
            txtBuscar.Location = new Point(349, 194);
            txtBuscar.Name = "txtBuscar";
            txtBuscar.PlaceholderText = "buscar por nombre";
            txtBuscar.Size = new Size(100, 23);
            txtBuscar.TabIndex = 4;
            txtBuscar.TextChanged += txtBuscar_TextChanged;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(182, 31);
            label1.Name = "label1";
            label1.Size = new Size(62, 15);
            label1.TabIndex = 5;
            label1.Text = "Consultas:";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(181, 105);
            label2.Name = "label2";
            label2.Size = new Size(73, 15);
            label2.TabIndex = 6;
            label2.Text = "Diagnostico:";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(182, 67);
            label3.Name = "label3";
            label3.Size = new Size(86, 15);
            label3.TabIndex = 7;
            label3.Text = "Prescripciones:";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(181, 144);
            label4.Name = "label4";
            label4.Size = new Size(87, 15);
            label4.TabIndex = 8;
            label4.Text = "Observaciones:";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(298, 197);
            label5.Name = "label5";
            label5.Size = new Size(45, 15);
            label5.TabIndex = 9;
            label5.Text = "Buscar:";
            // 
            // btnGuardar
            // 
            btnGuardar.Location = new Point(12, 193);
            btnGuardar.Name = "btnGuardar";
            btnGuardar.Size = new Size(75, 23);
            btnGuardar.TabIndex = 10;
            btnGuardar.Text = "Guardar";
            btnGuardar.UseVisualStyleBackColor = true;
            btnGuardar.Click += btnGuardar_Click;
            // 
            // btnEliminar
            // 
            btnEliminar.Location = new Point(116, 193);
            btnEliminar.Name = "btnEliminar";
            btnEliminar.Size = new Size(75, 23);
            btnEliminar.TabIndex = 11;
            btnEliminar.Text = "Eliminar";
            btnEliminar.UseVisualStyleBackColor = true;
            btnEliminar.Click += btnEliminar_Click;
            // 
            // dgvPacientes
            // 
            dgvPacientes.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.AllCells;
            dgvPacientes.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvPacientes.Location = new Point(12, 223);
            dgvPacientes.Name = "dgvPacientes";
            dgvPacientes.Size = new Size(437, 309);
            dgvPacientes.TabIndex = 14;
            dgvPacientes.CellClick += dgvPacientes_CellClick;
            // 
            // pictureBox1
            // 
            pictureBox1.Image = (Image)resources.GetObject("pictureBox1.Image");
            pictureBox1.Location = new Point(12, 23);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(141, 140);
            pictureBox1.SizeMode = PictureBoxSizeMode.Zoom;
            pictureBox1.TabIndex = 15;
            pictureBox1.TabStop = false;
            // 
            // panelFicha
            // 
            panelFicha.Controls.Add(lblObservaciones);
            panelFicha.Controls.Add(lblPrescripciones);
            panelFicha.Controls.Add(lblDiagnosticos);
            panelFicha.Controls.Add(lblConsultas);
            panelFicha.Location = new Point(491, 94);
            panelFicha.Name = "panelFicha";
            panelFicha.Size = new Size(281, 438);
            panelFicha.TabIndex = 16;
            // 
            // lblObservaciones
            // 
            lblObservaciones.AutoSize = true;
            lblObservaciones.Location = new Point(32, 216);
            lblObservaciones.Name = "lblObservaciones";
            lblObservaciones.Size = new Size(38, 15);
            lblObservaciones.TabIndex = 3;
            lblObservaciones.Text = "label9";
            // 
            // lblPrescripciones
            // 
            lblPrescripciones.AutoSize = true;
            lblPrescripciones.Location = new Point(32, 165);
            lblPrescripciones.Name = "lblPrescripciones";
            lblPrescripciones.Size = new Size(38, 15);
            lblPrescripciones.TabIndex = 2;
            lblPrescripciones.Text = "label8";
            // 
            // lblDiagnosticos
            // 
            lblDiagnosticos.AutoSize = true;
            lblDiagnosticos.Location = new Point(32, 120);
            lblDiagnosticos.Name = "lblDiagnosticos";
            lblDiagnosticos.Size = new Size(38, 15);
            lblDiagnosticos.TabIndex = 1;
            lblDiagnosticos.Text = "label7";
            // 
            // lblConsultas
            // 
            lblConsultas.AutoSize = true;
            lblConsultas.Location = new Point(32, 65);
            lblConsultas.Name = "lblConsultas";
            lblConsultas.Size = new Size(38, 15);
            lblConsultas.TabIndex = 0;
            lblConsultas.Text = "label6";
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label6.Location = new Point(523, 66);
            label6.Name = "label6";
            label6.Size = new Size(223, 21);
            label6.TabIndex = 4;
            label6.Text = "DIAGNOSTICO DE PACIENTE";
            // 
            // FormFichaMedica
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 605);
            Controls.Add(label6);
            Controls.Add(panelFicha);
            Controls.Add(pictureBox1);
            Controls.Add(dgvPacientes);
            Controls.Add(btnEliminar);
            Controls.Add(btnGuardar);
            Controls.Add(label5);
            Controls.Add(label4);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(label1);
            Controls.Add(txtBuscar);
            Controls.Add(txtObservaciones);
            Controls.Add(txtPrescripciones);
            Controls.Add(txtDiagnosticos);
            Controls.Add(txtConsultas);
            FormBorderStyle = FormBorderStyle.None;
            Name = "FormFichaMedica";
            Text = "FormFichaMedica";
            ((System.ComponentModel.ISupportInitialize)dgvPacientes).EndInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            panelFicha.ResumeLayout(false);
            panelFicha.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private TextBox txtConsultas;
        private TextBox txtDiagnosticos;
        private TextBox txtPrescripciones;
        private TextBox txtObservaciones;
        private TextBox txtBuscar;
        private Label label1;
        private Label label2;
        private Label label3;
        private Label label4;
        private Label label5;
        private Button btnGuardar;
        private Button btnEliminar;
        private DataGridView dgvPacientes;
        private PictureBox pictureBox1;
        private Panel panelFicha;
        private Label lblObservaciones;
        private Label lblPrescripciones;
        private Label lblDiagnosticos;
        private Label lblConsultas;
        private Label label6;
    }
}