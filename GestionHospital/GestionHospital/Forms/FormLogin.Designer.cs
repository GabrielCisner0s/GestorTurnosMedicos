namespace GestionHospital.Forms
{
    partial class FormLogin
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(FormLogin));
            txtUsuario = new TextBox();
            txtContraseña = new TextBox();
            label1 = new Label();
            label2 = new Label();
            btnLogin = new Button();
            btnRegistro = new Button();
            panel1 = new Panel();
            pnlRegistro = new Panel();
            label6 = new Label();
            btnAtras = new PictureBox();
            cbRol = new ComboBox();
            label5 = new Label();
            label4 = new Label();
            label3 = new Label();
            txtNuevaContraseña = new TextBox();
            txtNuevoUsuario = new TextBox();
            btnRegistrar = new Button();
            btnCerrar = new PictureBox();
            pictureBox1 = new PictureBox();
            panel1.SuspendLayout();
            pnlRegistro.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)btnAtras).BeginInit();
            ((System.ComponentModel.ISupportInitialize)btnCerrar).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            SuspendLayout();
            // 
            // txtUsuario
            // 
            txtUsuario.Location = new Point(222, 277);
            txtUsuario.Name = "txtUsuario";
            txtUsuario.PlaceholderText = "usuario";
            txtUsuario.Size = new Size(167, 23);
            txtUsuario.TabIndex = 0;
            // 
            // txtContraseña
            // 
            txtContraseña.Anchor = AnchorStyles.Left | AnchorStyles.Right;
            txtContraseña.Location = new Point(222, 327);
            txtContraseña.Name = "txtContraseña";
            txtContraseña.PlaceholderText = "contraseña";
            txtContraseña.Size = new Size(167, 23);
            txtContraseña.TabIndex = 1;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.ForeColor = SystemColors.ControlLightLight;
            label1.Location = new Point(272, 253);
            label1.Name = "label1";
            label1.Size = new Size(69, 21);
            label1.TabIndex = 2;
            label1.Text = "Usuario";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label2.ForeColor = SystemColors.ControlLightLight;
            label2.Location = new Point(256, 303);
            label2.Name = "label2";
            label2.Size = new Size(96, 21);
            label2.TabIndex = 3;
            label2.Text = "Contraseña";
            // 
            // btnLogin
            // 
            btnLogin.AutoSize = true;
            btnLogin.BackColor = Color.MediumVioletRed;
            btnLogin.BackgroundImageLayout = ImageLayout.None;
            btnLogin.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnLogin.ForeColor = SystemColors.ControlLightLight;
            btnLogin.Location = new Point(222, 365);
            btnLogin.Margin = new Padding(0);
            btnLogin.Name = "btnLogin";
            btnLogin.Size = new Size(167, 31);
            btnLogin.TabIndex = 4;
            btnLogin.Text = "Iniciar";
            btnLogin.UseVisualStyleBackColor = false;
            btnLogin.Click += btnLogin_Click;
            // 
            // btnRegistro
            // 
            btnRegistro.AutoSize = true;
            btnRegistro.BackColor = Color.MediumVioletRed;
            btnRegistro.BackgroundImageLayout = ImageLayout.None;
            btnRegistro.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnRegistro.ForeColor = SystemColors.ControlLightLight;
            btnRegistro.Location = new Point(222, 404);
            btnRegistro.Margin = new Padding(0);
            btnRegistro.Name = "btnRegistro";
            btnRegistro.Size = new Size(167, 31);
            btnRegistro.TabIndex = 6;
            btnRegistro.Text = "Registrar";
            btnRegistro.UseVisualStyleBackColor = false;
            btnRegistro.Click += btnRegistro_Click;
            // 
            // panel1
            // 
            panel1.BackColor = Color.MediumVioletRed;
            panel1.Controls.Add(pnlRegistro);
            panel1.Controls.Add(btnCerrar);
            panel1.Controls.Add(pictureBox1);
            panel1.Controls.Add(btnRegistro);
            panel1.Controls.Add(btnLogin);
            panel1.Controls.Add(txtContraseña);
            panel1.Controls.Add(label2);
            panel1.Controls.Add(txtUsuario);
            panel1.Controls.Add(label1);
            panel1.Location = new Point(0, 0);
            panel1.Name = "panel1";
            panel1.Size = new Size(603, 548);
            panel1.TabIndex = 6;
            // 
            // pnlRegistro
            // 
            pnlRegistro.Controls.Add(label6);
            pnlRegistro.Controls.Add(btnAtras);
            pnlRegistro.Controls.Add(cbRol);
            pnlRegistro.Controls.Add(label5);
            pnlRegistro.Controls.Add(label4);
            pnlRegistro.Controls.Add(label3);
            pnlRegistro.Controls.Add(txtNuevaContraseña);
            pnlRegistro.Controls.Add(txtNuevoUsuario);
            pnlRegistro.Controls.Add(btnRegistrar);
            pnlRegistro.Location = new Point(0, 223);
            pnlRegistro.Name = "pnlRegistro";
            pnlRegistro.Size = new Size(603, 325);
            pnlRegistro.TabIndex = 8;
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label6.ForeColor = SystemColors.ControlLightLight;
            label6.Location = new Point(36, 288);
            label6.Name = "label6";
            label6.Size = new Size(49, 21);
            label6.TabIndex = 14;
            label6.Text = "Atras";
            // 
            // btnAtras
            // 
            btnAtras.Image = (Image)resources.GetObject("btnAtras.Image");
            btnAtras.Location = new Point(12, 288);
            btnAtras.Name = "btnAtras";
            btnAtras.Size = new Size(27, 24);
            btnAtras.SizeMode = PictureBoxSizeMode.Zoom;
            btnAtras.TabIndex = 13;
            btnAtras.TabStop = false;
            btnAtras.Click += btnAtras_Click;
            // 
            // cbRol
            // 
            cbRol.FormattingEnabled = true;
            cbRol.Location = new Point(222, 164);
            cbRol.Name = "cbRol";
            cbRol.Size = new Size(167, 23);
            cbRol.TabIndex = 12;
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label5.ForeColor = SystemColors.ControlLightLight;
            label5.Location = new Point(286, 140);
            label5.Name = "label5";
            label5.Size = new Size(35, 21);
            label5.TabIndex = 11;
            label5.Text = "Rol";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label4.ForeColor = SystemColors.ControlLightLight;
            label4.Location = new Point(241, 84);
            label4.Name = "label4";
            label4.Size = new Size(148, 21);
            label4.TabIndex = 10;
            label4.Text = "Nueva contraseña";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label3.ForeColor = SystemColors.ControlLightLight;
            label3.Location = new Point(248, 29);
            label3.Name = "label3";
            label3.Size = new Size(122, 21);
            label3.TabIndex = 9;
            label3.Text = "Nuevo usuario";
            // 
            // txtNuevaContraseña
            // 
            txtNuevaContraseña.Location = new Point(222, 108);
            txtNuevaContraseña.Name = "txtNuevaContraseña";
            txtNuevaContraseña.PlaceholderText = "Nueva contraseña";
            txtNuevaContraseña.Size = new Size(167, 23);
            txtNuevaContraseña.TabIndex = 8;
            // 
            // txtNuevoUsuario
            // 
            txtNuevoUsuario.Location = new Point(222, 53);
            txtNuevoUsuario.Name = "txtNuevoUsuario";
            txtNuevoUsuario.PlaceholderText = "Nuevo usuario";
            txtNuevoUsuario.Size = new Size(167, 23);
            txtNuevoUsuario.TabIndex = 7;
            // 
            // btnRegistrar
            // 
            btnRegistrar.AutoSize = true;
            btnRegistrar.BackColor = Color.MediumVioletRed;
            btnRegistrar.BackgroundImageLayout = ImageLayout.None;
            btnRegistrar.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnRegistrar.ForeColor = SystemColors.ControlLightLight;
            btnRegistrar.Location = new Point(222, 217);
            btnRegistrar.Margin = new Padding(0);
            btnRegistrar.Name = "btnRegistrar";
            btnRegistrar.Size = new Size(170, 31);
            btnRegistrar.TabIndex = 6;
            btnRegistrar.Text = "Crear cuenta";
            btnRegistrar.UseVisualStyleBackColor = false;
            btnRegistrar.Click += btnRegistrar_Click;
            // 
            // btnCerrar
            // 
            btnCerrar.BackgroundImage = (Image)resources.GetObject("btnCerrar.BackgroundImage");
            btnCerrar.Image = (Image)resources.GetObject("btnCerrar.Image");
            btnCerrar.Location = new Point(551, 12);
            btnCerrar.Name = "btnCerrar";
            btnCerrar.Size = new Size(40, 31);
            btnCerrar.SizeMode = PictureBoxSizeMode.Zoom;
            btnCerrar.TabIndex = 7;
            btnCerrar.TabStop = false;
            btnCerrar.Click += btnCerrar_Click;
            // 
            // pictureBox1
            // 
            pictureBox1.Image = (Image)resources.GetObject("pictureBox1.Image");
            pictureBox1.Location = new Point(194, 73);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(217, 144);
            pictureBox1.SizeMode = PictureBoxSizeMode.Zoom;
            pictureBox1.TabIndex = 6;
            pictureBox1.TabStop = false;
            // 
            // FormLogin
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(603, 547);
            Controls.Add(panel1);
            FormBorderStyle = FormBorderStyle.None;
            MaximizeBox = false;
            MaximumSize = new Size(603, 547);
            MinimumSize = new Size(603, 547);
            Name = "FormLogin";
            Text = "FormLogin";
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            pnlRegistro.ResumeLayout(false);
            pnlRegistro.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)btnAtras).EndInit();
            ((System.ComponentModel.ISupportInitialize)btnCerrar).EndInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private TextBox txtUsuario;
        private TextBox txtContraseña;
        private Label label1;
        private Label label2;
        private Button btnLogin;
        private Panel panel1;
        private PictureBox pictureBox1;
        private PictureBox btnCerrar;
        private Panel pnlRegistro;
        private Button btnRegistrar;
        private TextBox txtNuevaContraseña;
        private TextBox txtNuevoUsuario;
        private Label label3;
        private Label label5;
        private Label label4;
        private ComboBox cbRol;
        private Button btnRegistro;
        private Label label6;
        private PictureBox btnAtras;
    }
}