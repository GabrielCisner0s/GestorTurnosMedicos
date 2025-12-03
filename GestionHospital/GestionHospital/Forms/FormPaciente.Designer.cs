namespace GestionHospital.Forms
{
    partial class FormPaciente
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(FormPaciente));
            label1 = new Label();
            label2 = new Label();
            label3 = new Label();
            label4 = new Label();
            txtNombre = new TextBox();
            txtApellido = new TextBox();
            txtDni = new TextBox();
            txtTelefono = new TextBox();
            btnGuardar = new Button();
            txtEdad = new TextBox();
            label5 = new Label();
            txtBuscar = new TextBox();
            label6 = new Label();
            btnEliminar = new Button();
            dgvPacientes = new DataGridView();
            txtDomicilio = new TextBox();
            label7 = new Label();
            cbGenero = new ComboBox();
            label8 = new Label();
            dtpFechaNacimiento = new DateTimePicker();
            label9 = new Label();
            pictureBox1 = new PictureBox();
            ((System.ComponentModel.ISupportInitialize)dgvPacientes).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label1.Location = new Point(177, 31);
            label1.Name = "label1";
            label1.Size = new Size(54, 15);
            label1.TabIndex = 0;
            label1.Text = "Nombre:";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label2.Location = new Point(177, 71);
            label2.Name = "label2";
            label2.Size = new Size(54, 15);
            label2.TabIndex = 1;
            label2.Text = "Apellido:";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Segoe UI", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label3.ForeColor = SystemColors.ActiveCaptionText;
            label3.Location = new Point(180, 109);
            label3.Name = "label3";
            label3.Size = new Size(28, 15);
            label3.TabIndex = 2;
            label3.Text = "Dni:";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Font = new Font("Segoe UI", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label4.Location = new Point(440, 71);
            label4.Name = "label4";
            label4.Size = new Size(55, 15);
            label4.TabIndex = 3;
            label4.Text = "Telefono:";
            // 
            // txtNombre
            // 
            txtNombre.Location = new Point(237, 28);
            txtNombre.Name = "txtNombre";
            txtNombre.PlaceholderText = "ej:Miguel";
            txtNombre.Size = new Size(132, 23);
            txtNombre.TabIndex = 4;
            // 
            // txtApellido
            // 
            txtApellido.Location = new Point(237, 68);
            txtApellido.Name = "txtApellido";
            txtApellido.PlaceholderText = "ej:Gutierrez";
            txtApellido.Size = new Size(132, 23);
            txtApellido.TabIndex = 5;
            // 
            // txtDni
            // 
            txtDni.Location = new Point(237, 106);
            txtDni.Name = "txtDni";
            txtDni.PlaceholderText = "ej:43226298";
            txtDni.Size = new Size(132, 23);
            txtDni.TabIndex = 6;
            // 
            // txtTelefono
            // 
            txtTelefono.Location = new Point(500, 68);
            txtTelefono.Name = "txtTelefono";
            txtTelefono.PlaceholderText = "ej:155103412";
            txtTelefono.Size = new Size(120, 23);
            txtTelefono.TabIndex = 7;
            // 
            // btnGuardar
            // 
            btnGuardar.Location = new Point(12, 214);
            btnGuardar.Name = "btnGuardar";
            btnGuardar.Size = new Size(75, 23);
            btnGuardar.TabIndex = 8;
            btnGuardar.Text = "Guardar";
            btnGuardar.UseVisualStyleBackColor = true;
            btnGuardar.Click += btnGuardar_Click;
            // 
            // txtEdad
            // 
            txtEdad.Location = new Point(237, 145);
            txtEdad.Name = "txtEdad";
            txtEdad.PlaceholderText = "ej:44";
            txtEdad.Size = new Size(132, 23);
            txtEdad.TabIndex = 9;
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Font = new Font("Segoe UI", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label5.Location = new Point(180, 148);
            label5.Name = "label5";
            label5.Size = new Size(36, 15);
            label5.TabIndex = 10;
            label5.Text = "Edad:";
            // 
            // txtBuscar
            // 
            txtBuscar.Location = new Point(584, 214);
            txtBuscar.Name = "txtBuscar";
            txtBuscar.PlaceholderText = "buscar...";
            txtBuscar.Size = new Size(116, 23);
            txtBuscar.TabIndex = 11;
            txtBuscar.TextChanged += txtBuscar_TextChanged;
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Location = new Point(533, 218);
            label6.Name = "label6";
            label6.Size = new Size(45, 15);
            label6.TabIndex = 12;
            label6.Text = "Buscar:";
            // 
            // btnEliminar
            // 
            btnEliminar.Location = new Point(109, 214);
            btnEliminar.Name = "btnEliminar";
            btnEliminar.Size = new Size(75, 23);
            btnEliminar.TabIndex = 14;
            btnEliminar.Text = "Eliminar";
            btnEliminar.UseVisualStyleBackColor = true;
            btnEliminar.Click += btnEliminar_Click;
            // 
            // dgvPacientes
            // 
            dgvPacientes.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.AllCells;
            dgvPacientes.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvPacientes.Location = new Point(12, 243);
            dgvPacientes.Name = "dgvPacientes";
            dgvPacientes.Size = new Size(689, 307);
            dgvPacientes.TabIndex = 15;
            dgvPacientes.CellClick += dgvPacientes_CellClick;
            // 
            // txtDomicilio
            // 
            txtDomicilio.Location = new Point(500, 106);
            txtDomicilio.Name = "txtDomicilio";
            txtDomicilio.PlaceholderText = "ej:av.24septiembre";
            txtDomicilio.Size = new Size(120, 23);
            txtDomicilio.TabIndex = 17;
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Font = new Font("Segoe UI", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label7.Location = new Point(434, 109);
            label7.Name = "label7";
            label7.Size = new Size(61, 15);
            label7.TabIndex = 16;
            label7.Text = "Domicilio:";
            // 
            // cbGenero
            // 
            cbGenero.FormattingEnabled = true;
            cbGenero.Location = new Point(500, 140);
            cbGenero.Name = "cbGenero";
            cbGenero.Size = new Size(121, 23);
            cbGenero.TabIndex = 18;
            // 
            // label8
            // 
            label8.AutoSize = true;
            label8.Font = new Font("Segoe UI", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label8.Location = new Point(447, 143);
            label8.Name = "label8";
            label8.Size = new Size(48, 15);
            label8.TabIndex = 19;
            label8.Text = "Genero:";
            // 
            // dtpFechaNacimiento
            // 
            dtpFechaNacimiento.Location = new Point(500, 28);
            dtpFechaNacimiento.Name = "dtpFechaNacimiento";
            dtpFechaNacimiento.Size = new Size(200, 23);
            dtpFechaNacimiento.TabIndex = 20;
            // 
            // label9
            // 
            label9.AutoSize = true;
            label9.Font = new Font("Segoe UI", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label9.Location = new Point(388, 31);
            label9.Name = "label9";
            label9.Size = new Size(106, 15);
            label9.TabIndex = 21;
            label9.Text = "Fecha Nacimiento:";
            // 
            // pictureBox1
            // 
            pictureBox1.Image = (Image)resources.GetObject("pictureBox1.Image");
            pictureBox1.Location = new Point(12, 28);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(141, 140);
            pictureBox1.SizeMode = PictureBoxSizeMode.Zoom;
            pictureBox1.TabIndex = 22;
            pictureBox1.TabStop = false;
            // 
            // FormPaciente
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = SystemColors.Control;
            ClientSize = new Size(800, 562);
            Controls.Add(pictureBox1);
            Controls.Add(label9);
            Controls.Add(dtpFechaNacimiento);
            Controls.Add(label8);
            Controls.Add(cbGenero);
            Controls.Add(txtDomicilio);
            Controls.Add(label7);
            Controls.Add(dgvPacientes);
            Controls.Add(btnEliminar);
            Controls.Add(label6);
            Controls.Add(txtBuscar);
            Controls.Add(label5);
            Controls.Add(txtEdad);
            Controls.Add(btnGuardar);
            Controls.Add(txtTelefono);
            Controls.Add(txtDni);
            Controls.Add(txtApellido);
            Controls.Add(txtNombre);
            Controls.Add(label4);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(label1);
            FormBorderStyle = FormBorderStyle.None;
            Name = "FormPaciente";
            Text = "FormPaciente";
            Load += FormPaciente_Load;
            ((System.ComponentModel.ISupportInitialize)dgvPacientes).EndInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private Label label2;
        private Label label3;
        private Label label4;
        private TextBox txtNombre;
        private TextBox txtApellido;
        private TextBox txtDni;
        private TextBox txtTelefono;
        private Button btnGuardar;
        private TextBox txtEdad;
        private Label label5;
        private TextBox txtBuscar;
        private Label label6;
      
        private Button btnEliminar;
        private DataGridView dgvPacientes;
        private TextBox txtDomicilio;
        private Label label7;
        private ComboBox cbGenero;
        private Label label8;
        private DateTimePicker dtpFechaNacimiento;
        private Label label9;
        private PictureBox pictureBox1;
    }
}