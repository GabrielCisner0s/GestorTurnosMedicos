namespace GestionHospital.Forms
{
    partial class FormMedico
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(FormMedico));
            label1 = new Label();
            label2 = new Label();
            label3 = new Label();
            label4 = new Label();
            cmbEspecialidad = new ComboBox();
            label5 = new Label();
            txtTelefono = new TextBox();
            txtDni = new TextBox();
            txtApellido = new TextBox();
            txtNombre = new TextBox();
            btnGuardar = new Button();
            btnEliminar = new Button();
            dgvMedicos = new DataGridView();
            label6 = new Label();
            txtMatricula = new TextBox();
            cmbGenero = new ComboBox();
            label7 = new Label();
            txtEmail = new TextBox();
            label8 = new Label();
            txtEdad = new TextBox();
            label9 = new Label();
            txtDomicilio = new TextBox();
            label10 = new Label();
            dtpFechaNacimiento = new DateTimePicker();
            label11 = new Label();
            pictureBox1 = new PictureBox();
            txtBuscar = new TextBox();
            label12 = new Label();
            ((System.ComponentModel.ISupportInitialize)dgvMedicos).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(172, 35);
            label1.Name = "label1";
            label1.Size = new Size(54, 15);
            label1.TabIndex = 0;
            label1.Text = "Nombre:";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(172, 78);
            label2.Name = "label2";
            label2.Size = new Size(54, 15);
            label2.TabIndex = 1;
            label2.Text = "Apellido:";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(171, 121);
            label3.Name = "label3";
            label3.Size = new Size(28, 15);
            label3.TabIndex = 2;
            label3.Text = "Dni:";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(171, 164);
            label4.Name = "label4";
            label4.Size = new Size(55, 15);
            label4.TabIndex = 3;
            label4.Text = "Telefono:";
            // 
            // cmbEspecialidad
            // 
            cmbEspecialidad.FormattingEnabled = true;
            cmbEspecialidad.Location = new Point(715, 75);
            cmbEspecialidad.Name = "cmbEspecialidad";
            cmbEspecialidad.Size = new Size(121, 23);
            cmbEspecialidad.TabIndex = 4;
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(637, 78);
            label5.Name = "label5";
            label5.Size = new Size(75, 15);
            label5.TabIndex = 5;
            label5.Text = "Especialidad:";
            // 
            // txtTelefono
            // 
            txtTelefono.Location = new Point(248, 161);
            txtTelefono.Name = "txtTelefono";
            txtTelefono.PlaceholderText = "ej:155422312";
            txtTelefono.Size = new Size(121, 23);
            txtTelefono.TabIndex = 6;
            // 
            // txtDni
            // 
            txtDni.Location = new Point(248, 118);
            txtDni.Name = "txtDni";
            txtDni.PlaceholderText = "ej:143226298";
            txtDni.Size = new Size(121, 23);
            txtDni.TabIndex = 7;
            // 
            // txtApellido
            // 
            txtApellido.Location = new Point(248, 75);
            txtApellido.Name = "txtApellido";
            txtApellido.PlaceholderText = "ej:Aguirre";
            txtApellido.Size = new Size(121, 23);
            txtApellido.TabIndex = 8;
            // 
            // txtNombre
            // 
            txtNombre.Location = new Point(248, 32);
            txtNombre.Name = "txtNombre";
            txtNombre.PlaceholderText = "ej:Alberto";
            txtNombre.Size = new Size(121, 23);
            txtNombre.TabIndex = 9;
            // 
            // btnGuardar
            // 
            btnGuardar.Location = new Point(11, 224);
            btnGuardar.Name = "btnGuardar";
            btnGuardar.Size = new Size(75, 23);
            btnGuardar.TabIndex = 10;
            btnGuardar.Text = "Guardar";
            btnGuardar.UseVisualStyleBackColor = true;
            btnGuardar.Click += btnGuardar_Click;
            // 
            // btnEliminar
            // 
            btnEliminar.Location = new Point(118, 224);
            btnEliminar.Name = "btnEliminar";
            btnEliminar.Size = new Size(75, 23);
            btnEliminar.TabIndex = 11;
            btnEliminar.Text = "Eliminar";
            btnEliminar.UseVisualStyleBackColor = true;
            btnEliminar.Click += btnEliminar_Click;
            // 
            // dgvMedicos
            // 
            dgvMedicos.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.AllCells;
            dgvMedicos.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvMedicos.Location = new Point(12, 253);
            dgvMedicos.Name = "dgvMedicos";
            dgvMedicos.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvMedicos.Size = new Size(824, 297);
            dgvMedicos.TabIndex = 13;
            dgvMedicos.CellClick += dgvMedicos_CellClick;
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Location = new Point(652, 121);
            label6.Name = "label6";
            label6.Size = new Size(60, 15);
            label6.TabIndex = 14;
            label6.Text = "Matricula:";
            // 
            // txtMatricula
            // 
            txtMatricula.Location = new Point(715, 118);
            txtMatricula.Name = "txtMatricula";
            txtMatricula.Size = new Size(121, 23);
            txtMatricula.TabIndex = 15;
            // 
            // cmbGenero
            // 
            cmbGenero.FormattingEnabled = true;
            cmbGenero.Location = new Point(461, 118);
            cmbGenero.Name = "cmbGenero";
            cmbGenero.Size = new Size(121, 23);
            cmbGenero.TabIndex = 16;
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Location = new Point(384, 121);
            label7.Name = "label7";
            label7.Size = new Size(48, 15);
            label7.TabIndex = 17;
            label7.Text = "Genero:";
            // 
            // txtEmail
            // 
            txtEmail.Location = new Point(461, 32);
            txtEmail.Name = "txtEmail";
            txtEmail.PlaceholderText = "ej:jose@gmail.com";
            txtEmail.Size = new Size(121, 23);
            txtEmail.TabIndex = 19;
            // 
            // label8
            // 
            label8.AutoSize = true;
            label8.Location = new Point(384, 35);
            label8.Name = "label8";
            label8.Size = new Size(39, 15);
            label8.TabIndex = 18;
            label8.Text = "Email:";
            // 
            // txtEdad
            // 
            txtEdad.Location = new Point(461, 78);
            txtEdad.Name = "txtEdad";
            txtEdad.PlaceholderText = "ej:22";
            txtEdad.Size = new Size(121, 23);
            txtEdad.TabIndex = 21;
            // 
            // label9
            // 
            label9.AutoSize = true;
            label9.Location = new Point(384, 81);
            label9.Name = "label9";
            label9.Size = new Size(36, 15);
            label9.TabIndex = 20;
            label9.Text = "Edad:";
            // 
            // txtDomicilio
            // 
            txtDomicilio.Location = new Point(461, 161);
            txtDomicilio.Name = "txtDomicilio";
            txtDomicilio.PlaceholderText = "ej:Av.alem";
            txtDomicilio.Size = new Size(121, 23);
            txtDomicilio.TabIndex = 23;
            // 
            // label10
            // 
            label10.AutoSize = true;
            label10.Location = new Point(384, 164);
            label10.Name = "label10";
            label10.Size = new Size(61, 15);
            label10.TabIndex = 22;
            label10.Text = "Domicilio:";
            // 
            // dtpFechaNacimiento
            // 
            dtpFechaNacimiento.Location = new Point(715, 32);
            dtpFechaNacimiento.Name = "dtpFechaNacimiento";
            dtpFechaNacimiento.Size = new Size(200, 23);
            dtpFechaNacimiento.TabIndex = 24;
            // 
            // label11
            // 
            label11.AutoSize = true;
            label11.Location = new Point(606, 35);
            label11.Name = "label11";
            label11.Size = new Size(106, 15);
            label11.TabIndex = 25;
            label11.Text = "Fecha Nacimiento:";
            // 
            // pictureBox1
            // 
            pictureBox1.Image = (Image)resources.GetObject("pictureBox1.Image");
            pictureBox1.Location = new Point(12, 32);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(141, 140);
            pictureBox1.SizeMode = PictureBoxSizeMode.Zoom;
            pictureBox1.TabIndex = 26;
            pictureBox1.TabStop = false;
            // 
            // txtBuscar
            // 
            txtBuscar.Location = new Point(715, 224);
            txtBuscar.Name = "txtBuscar";
            txtBuscar.PlaceholderText = "buscar...";
            txtBuscar.Size = new Size(121, 23);
            txtBuscar.TabIndex = 27;
            txtBuscar.TextChanged += txtBuscar_TextChanged;
            // 
            // label12
            // 
            label12.AutoSize = true;
            label12.Location = new Point(664, 227);
            label12.Name = "label12";
            label12.Size = new Size(45, 15);
            label12.TabIndex = 28;
            label12.Text = "Buscar:";
            // 
            // FormMedico
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(946, 584);
            Controls.Add(label12);
            Controls.Add(txtBuscar);
            Controls.Add(pictureBox1);
            Controls.Add(label11);
            Controls.Add(dtpFechaNacimiento);
            Controls.Add(txtDomicilio);
            Controls.Add(label10);
            Controls.Add(txtEdad);
            Controls.Add(label9);
            Controls.Add(txtEmail);
            Controls.Add(label8);
            Controls.Add(label7);
            Controls.Add(cmbGenero);
            Controls.Add(txtMatricula);
            Controls.Add(label6);
            Controls.Add(dgvMedicos);
            Controls.Add(btnEliminar);
            Controls.Add(btnGuardar);
            Controls.Add(txtNombre);
            Controls.Add(txtApellido);
            Controls.Add(txtDni);
            Controls.Add(txtTelefono);
            Controls.Add(label5);
            Controls.Add(cmbEspecialidad);
            Controls.Add(label4);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(label1);
            FormBorderStyle = FormBorderStyle.None;
            Name = "FormMedico";
            Text = "FormMedico";
            Load += FormMedico_Load;
            ((System.ComponentModel.ISupportInitialize)dgvMedicos).EndInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }



        #endregion

        private Label label1;
        private Label label2;
        private Label label3;
        private Label label4;
        private ComboBox cmbEspecialidad;
        private Label label5;
        private TextBox txtTelefono;
        private TextBox txtDni;
        private TextBox txtApellido;
        private TextBox txtNombre;
        private Button btnGuardar;
        private Button btnEliminar;
        private DataGridView dgvMedicos;
        private Label label6;
        private TextBox txtMatricula;
        private ComboBox cmbGenero;
        private Label label7;
        private TextBox txtEmail;
        private Label label8;
        private TextBox txtEdad;
        private Label label9;
        private TextBox txtDomicilio;
        private Label label10;
        private DateTimePicker dtpFechaNacimiento;
        private Label label11;
        private PictureBox pictureBox1;
        private TextBox txtBuscar;
        private Label label12;
    }
}