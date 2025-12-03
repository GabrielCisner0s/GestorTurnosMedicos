namespace GestionHospital.Forms
{
    partial class FormTurno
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(FormTurno));
            label1 = new Label();
            label2 = new Label();
            label3 = new Label();
            label4 = new Label();
            cmbPacientes = new ComboBox();
            cmbMedicos = new ComboBox();
            dtpFechaHora = new DateTimePicker();
            txtMotivo = new TextBox();
            dgvTurnos = new DataGridView();
            btnGuardar = new Button();
            btnEliminar = new Button();
            txtBuscarPaciente = new TextBox();
            label5 = new Label();
            pictureBox1 = new PictureBox();
            ((System.ComponentModel.ISupportInitialize)dgvTurnos).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            SuspendLayout();


            

            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(203, 30);
            label1.Name = "label1";
            label1.Size = new Size(55, 15);
            label1.TabIndex = 0;
            label1.Text = "Paciente:";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(203, 68);
            label2.Name = "label2";
            label2.Size = new Size(50, 15);
            label2.TabIndex = 1;
            label2.Text = "Medico:";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(203, 106);
            label3.Name = "label3";
            label3.Size = new Size(41, 15);
            label3.TabIndex = 2;
            label3.Text = "Fecha:";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(203, 148);
            label4.Name = "label4";
            label4.Size = new Size(48, 15);
            label4.TabIndex = 3;
            label4.Text = "Motivo:";
            // 
            // cmbPacientes
            // 
            cmbPacientes.FormattingEnabled = true;
            cmbPacientes.Location = new Point(282, 27);
            cmbPacientes.Name = "cmbPacientes";
            cmbPacientes.Size = new Size(200, 23);
            cmbPacientes.TabIndex = 5;
            // 
            // cmbMedicos
            // 
            cmbMedicos.FormattingEnabled = true;
            cmbMedicos.Location = new Point(282, 65);
            cmbMedicos.Name = "cmbMedicos";
            cmbMedicos.Size = new Size(200, 23);
            cmbMedicos.TabIndex = 6;
            // 
            // dtpFechaHora
            // 
            dtpFechaHora.Location = new Point(282, 106);
            dtpFechaHora.Name = "dtpFechaHora";
            dtpFechaHora.Size = new Size(200, 23);
            dtpFechaHora.TabIndex = 7;
            // 
            // txtMotivo
            // 
            txtMotivo.Location = new Point(282, 145);
            txtMotivo.Name = "txtMotivo";
            txtMotivo.PlaceholderText = "ej:Dolor de cabeza";
            txtMotivo.Size = new Size(200, 23);
            txtMotivo.TabIndex = 8;
            // 
            // dgvTurnos
            // 
            dgvTurnos.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvTurnos.Location = new Point(12, 257);
            dgvTurnos.Name = "dgvTurnos";
            dgvTurnos.Size = new Size(615, 290);
            dgvTurnos.TabIndex = 9;
            // 
            // btnGuardar
            // 
            btnGuardar.Location = new Point(12, 228);
            btnGuardar.Name = "btnGuardar";
            btnGuardar.Size = new Size(75, 23);
            btnGuardar.TabIndex = 10;
            btnGuardar.Text = "Guardar";
            btnGuardar.UseVisualStyleBackColor = true;
            btnGuardar.Click += btnGuardar_Click;
            // 
            // btnEliminar
            // 
            btnEliminar.Location = new Point(117, 228);
            btnEliminar.Name = "btnEliminar";
            btnEliminar.Size = new Size(75, 23);
            btnEliminar.TabIndex = 11;
            btnEliminar.Text = "Eliminar";
            btnEliminar.UseVisualStyleBackColor = true;
            btnEliminar.Click += btnEliminar_Click;
            // 
            // txtBuscarPaciente
            // 
            txtBuscarPaciente.Location = new Point(527, 228);
            txtBuscarPaciente.Name = "txtBuscarPaciente";
            txtBuscarPaciente.PlaceholderText = "buscar por nombre";
            txtBuscarPaciente.Size = new Size(100, 23);
            txtBuscarPaciente.TabIndex = 12;
            txtBuscarPaciente.TextChanged += txtBuscarPaciente_TextChanged;
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(476, 231);
            label5.Name = "label5";
            label5.Size = new Size(45, 15);
            label5.TabIndex = 13;
            label5.Text = "Buscar:";
            // 
            // pictureBox1
            // 
            pictureBox1.Image = (Image)resources.GetObject("pictureBox1.Image");
            pictureBox1.Location = new Point(12, 30);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(150, 138);
            pictureBox1.SizeMode = PictureBoxSizeMode.Zoom;
            pictureBox1.TabIndex = 14;
            pictureBox1.TabStop = false;
            // 
            // FormTurno
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 559);
            Controls.Add(pictureBox1);
            Controls.Add(label5);
            Controls.Add(txtBuscarPaciente);
            Controls.Add(btnEliminar);
            Controls.Add(btnGuardar);
            Controls.Add(dgvTurnos);
            Controls.Add(txtMotivo);
            Controls.Add(dtpFechaHora);
            Controls.Add(cmbMedicos);
            Controls.Add(cmbPacientes);
            Controls.Add(label4);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(label1);
            FormBorderStyle = FormBorderStyle.None;
            Name = "FormTurno";
            Text = "FormTurno";
            ((System.ComponentModel.ISupportInitialize)dgvTurnos).EndInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private Label label2;
        private Label label3;
        private Label label4;
        private ComboBox cmbPacientes;
        private ComboBox cmbMedicos;
        private DateTimePicker dtpFechaHora;
        private TextBox txtMotivo;
        private DataGridView dgvTurnos;
        private Button btnGuardar;
        private Button btnEliminar;
        private TextBox txtBuscarPaciente;
        private Label label5;
        private PictureBox pictureBox1;
    }
}