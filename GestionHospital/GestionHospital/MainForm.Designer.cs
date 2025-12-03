namespace GestionHospital
{
    partial class MainForm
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(MainForm));
            panelNav = new Panel();
            flowLayoutPanelBotones = new FlowLayoutPanel();
            btnPaciente = new Button();
            btnMedico = new Button();
            btnDiagnostico = new Button();
            btnTurnos = new Button();
            btnReportes = new Button();
            lblUsuario = new Label();
            btnMaximizar = new PictureBox();
            btnMinimizar = new PictureBox();
            btnRestaurar = new PictureBox();
            btnCerrar = new PictureBox();
            pictureBox1 = new PictureBox();
            panelContenido = new Panel();
            panelNav.SuspendLayout();
            flowLayoutPanelBotones.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)btnMaximizar).BeginInit();
            ((System.ComponentModel.ISupportInitialize)btnMinimizar).BeginInit();
            ((System.ComponentModel.ISupportInitialize)btnRestaurar).BeginInit();
            ((System.ComponentModel.ISupportInitialize)btnCerrar).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            SuspendLayout();
            // 
            // panelNav
            // 
            panelNav.BackColor = Color.MediumVioletRed;
            panelNav.Controls.Add(flowLayoutPanelBotones);
            panelNav.Controls.Add(btnMaximizar);
            panelNav.Controls.Add(btnMinimizar);
            panelNav.Controls.Add(btnRestaurar);
            panelNav.Controls.Add(btnCerrar);
            panelNav.Controls.Add(pictureBox1);
            panelNav.Dock = DockStyle.Top;
            panelNav.Location = new Point(0, 0);
            panelNav.Name = "panelNav";
            panelNav.Size = new Size(900, 80);
            panelNav.TabIndex = 0;
            panelNav.MouseDown += panelNav_MouseDown;
            // 
            // flowLayoutPanelBotones
            // 
            flowLayoutPanelBotones.Controls.Add(btnPaciente);
            flowLayoutPanelBotones.Controls.Add(btnMedico);
            flowLayoutPanelBotones.Controls.Add(btnDiagnostico);
            flowLayoutPanelBotones.Controls.Add(btnTurnos);
            flowLayoutPanelBotones.Controls.Add(btnReportes);
            flowLayoutPanelBotones.Controls.Add(lblUsuario);
            flowLayoutPanelBotones.Location = new Point(113, 0);
            flowLayoutPanelBotones.Margin = new Padding(0);
            flowLayoutPanelBotones.Name = "flowLayoutPanelBotones";
            flowLayoutPanelBotones.Size = new Size(650, 100);
            flowLayoutPanelBotones.TabIndex = 1;
            // 
            // btnPaciente
            // 
            btnPaciente.BackColor = Color.DeepPink;
            btnPaciente.FlatAppearance.BorderSize = 0;
            btnPaciente.FlatStyle = FlatStyle.Flat;
            btnPaciente.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnPaciente.ForeColor = SystemColors.ControlLightLight;
            btnPaciente.Location = new Point(0, 0);
            btnPaciente.Margin = new Padding(0);
            btnPaciente.Name = "btnPaciente";
            btnPaciente.Size = new Size(84, 80);
            btnPaciente.TabIndex = 4;
            btnPaciente.Text = "Paciente";
            btnPaciente.UseVisualStyleBackColor = false;
            btnPaciente.Click += btnPaciente_Click;
            // 
            // btnMedico
            // 
            btnMedico.BackColor = Color.DeepPink;
            btnMedico.FlatAppearance.BorderSize = 0;
            btnMedico.FlatStyle = FlatStyle.Flat;
            btnMedico.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnMedico.ForeColor = SystemColors.ControlLightLight;
            btnMedico.Location = new Point(84, 0);
            btnMedico.Margin = new Padding(0);
            btnMedico.Name = "btnMedico";
            btnMedico.Size = new Size(78, 80);
            btnMedico.TabIndex = 5;
            btnMedico.Text = "Medico";
            btnMedico.UseVisualStyleBackColor = false;
            btnMedico.Click += btnMedico_Click;
            // 
            // btnDiagnostico
            // 
            btnDiagnostico.BackColor = Color.DeepPink;
            btnDiagnostico.FlatAppearance.BorderSize = 0;
            btnDiagnostico.FlatStyle = FlatStyle.Flat;
            btnDiagnostico.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnDiagnostico.ForeColor = SystemColors.ControlLightLight;
            btnDiagnostico.Location = new Point(162, 0);
            btnDiagnostico.Margin = new Padding(0);
            btnDiagnostico.Name = "btnDiagnostico";
            btnDiagnostico.Size = new Size(119, 80);
            btnDiagnostico.TabIndex = 3;
            btnDiagnostico.Text = "Diagnostico";
            btnDiagnostico.UseVisualStyleBackColor = false;
            btnDiagnostico.Click += btnDiagnostico_Click;
            // 
            // btnTurnos
            // 
            btnTurnos.BackColor = Color.DeepPink;
            btnTurnos.FlatAppearance.BorderSize = 0;
            btnTurnos.FlatStyle = FlatStyle.Flat;
            btnTurnos.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnTurnos.ForeColor = SystemColors.ControlLightLight;
            btnTurnos.Location = new Point(281, 0);
            btnTurnos.Margin = new Padding(0);
            btnTurnos.Name = "btnTurnos";
            btnTurnos.Size = new Size(70, 80);
            btnTurnos.TabIndex = 10;
            btnTurnos.Text = "Turnos";
            btnTurnos.UseVisualStyleBackColor = false;
            btnTurnos.Click += btnTurnos_Click;
            // 
            // btnReportes
            // 
            btnReportes.BackColor = Color.DeepPink;
            btnReportes.FlatAppearance.BorderSize = 0;
            btnReportes.FlatStyle = FlatStyle.Flat;
            btnReportes.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnReportes.ForeColor = SystemColors.ControlLightLight;
            btnReportes.Location = new Point(351, 0);
            btnReportes.Margin = new Padding(0);
            btnReportes.Name = "btnReportes";
            btnReportes.Size = new Size(85, 80);
            btnReportes.TabIndex = 11;
            btnReportes.Text = "Reportes";
            btnReportes.UseVisualStyleBackColor = false;
            btnReportes.Click += btnReportes_Click;
            // 
            // lblUsuario
            // 
            lblUsuario.Anchor = AnchorStyles.None;
            lblUsuario.AutoSize = true;
            lblUsuario.Font = new Font("Segoe UI", 11.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblUsuario.ForeColor = SystemColors.ControlLightLight;
            lblUsuario.Location = new Point(439, 30);
            lblUsuario.Name = "lblUsuario";
            lblUsuario.Size = new Size(76, 20);
            lblUsuario.TabIndex = 0;
            lblUsuario.Text = "USUARIO";
            lblUsuario.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // btnMaximizar
            // 
            btnMaximizar.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnMaximizar.Cursor = Cursors.Hand;
            btnMaximizar.Image = (Image)resources.GetObject("btnMaximizar.Image");
            btnMaximizar.Location = new Point(809, 25);
            btnMaximizar.Name = "btnMaximizar";
            btnMaximizar.Size = new Size(37, 28);
            btnMaximizar.SizeMode = PictureBoxSizeMode.Zoom;
            btnMaximizar.TabIndex = 9;
            btnMaximizar.TabStop = false;
            btnMaximizar.Click += btnMaximizar_Click;
            // 
            // btnMinimizar
            // 
            btnMinimizar.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnMinimizar.Cursor = Cursors.Hand;
            btnMinimizar.Image = (Image)resources.GetObject("btnMinimizar.Image");
            btnMinimizar.Location = new Point(766, 25);
            btnMinimizar.Name = "btnMinimizar";
            btnMinimizar.Size = new Size(37, 28);
            btnMinimizar.SizeMode = PictureBoxSizeMode.Zoom;
            btnMinimizar.TabIndex = 8;
            btnMinimizar.TabStop = false;
            btnMinimizar.Click += btnMinimizar_Click;
            // 
            // btnRestaurar
            // 
            btnRestaurar.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnRestaurar.Cursor = Cursors.Hand;
            btnRestaurar.Image = (Image)resources.GetObject("btnRestaurar.Image");
            btnRestaurar.Location = new Point(809, 26);
            btnRestaurar.Name = "btnRestaurar";
            btnRestaurar.Size = new Size(37, 28);
            btnRestaurar.SizeMode = PictureBoxSizeMode.Zoom;
            btnRestaurar.TabIndex = 7;
            btnRestaurar.TabStop = false;
            btnRestaurar.Visible = false;
            btnRestaurar.Click += btnRestaurar_Click;
            // 
            // btnCerrar
            // 
            btnCerrar.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnCerrar.Cursor = Cursors.Hand;
            btnCerrar.Image = (Image)resources.GetObject("btnCerrar.Image");
            btnCerrar.Location = new Point(852, 26);
            btnCerrar.Name = "btnCerrar";
            btnCerrar.Size = new Size(37, 27);
            btnCerrar.SizeMode = PictureBoxSizeMode.Zoom;
            btnCerrar.TabIndex = 6;
            btnCerrar.TabStop = false;
            btnCerrar.Click += btnCerrar_Click;
            // 
            // pictureBox1
            // 
            pictureBox1.Image = (Image)resources.GetObject("pictureBox1.Image");
            pictureBox1.Location = new Point(0, 0);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(116, 73);
            pictureBox1.SizeMode = PictureBoxSizeMode.Zoom;
            pictureBox1.TabIndex = 0;
            pictureBox1.TabStop = false;
            pictureBox1.Click += pictureBox1_Click;
            // 
            // panelContenido
            // 
            panelContenido.BackColor = Color.FromArgb(49, 66, 82);
            panelContenido.BackgroundImageLayout = ImageLayout.Stretch;
            panelContenido.Dock = DockStyle.Fill;
            panelContenido.Location = new Point(0, 80);
            panelContenido.Name = "panelContenido";
            panelContenido.Size = new Size(900, 520);
            panelContenido.TabIndex = 1;
            // 
            // MainForm
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(900, 600);
            Controls.Add(panelContenido);
            Controls.Add(panelNav);
            FormBorderStyle = FormBorderStyle.None;
            Name = "MainForm";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Form1";
            panelNav.ResumeLayout(false);
            flowLayoutPanelBotones.ResumeLayout(false);
            flowLayoutPanelBotones.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)btnMaximizar).EndInit();
            ((System.ComponentModel.ISupportInitialize)btnMinimizar).EndInit();
            ((System.ComponentModel.ISupportInitialize)btnRestaurar).EndInit();
            ((System.ComponentModel.ISupportInitialize)btnCerrar).EndInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private Panel panelNav;
        private PictureBox pictureBox1;
        private Panel panelContenido;
        private Button btnDiagnostico;
        private Button btnMedico;
        private Button btnPaciente;
        private PictureBox btnMaximizar;
        private PictureBox btnMinimizar;
        private PictureBox btnRestaurar;
        private PictureBox btnCerrar;
        private Button btnTurnos;
        private Button btnReportes;
        private FlowLayoutPanel flowLayoutPanelBotones;
        private Label lblUsuario;
    }
}
