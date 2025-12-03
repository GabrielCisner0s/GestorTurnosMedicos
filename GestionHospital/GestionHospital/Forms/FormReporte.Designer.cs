namespace GestionHospital.Forms
{
    partial class FormReporte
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(FormReporte));
            dgvPacientes = new DataGridView();
            txtBuscar = new TextBox();
            panelDetalle = new Panel();
            lblDetalle = new Label();
            btnImprimir = new Button();
            label1 = new Label();
            btnExportarExcel = new Button();
            pictureBox1 = new PictureBox();
            label2 = new Label();
            ((System.ComponentModel.ISupportInitialize)dgvPacientes).BeginInit();
            panelDetalle.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            SuspendLayout();
            // 
            // dgvPacientes
            // 
            dgvPacientes.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.AllCells;
            dgvPacientes.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvPacientes.Location = new Point(12, 229);
            dgvPacientes.Name = "dgvPacientes";
            dgvPacientes.ReadOnly = true;
            dgvPacientes.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvPacientes.Size = new Size(447, 330);
            dgvPacientes.TabIndex = 0;
            dgvPacientes.CellClick += dgvPacientes_CellClick;
            // 
            // txtBuscar
            // 
            txtBuscar.Location = new Point(259, 188);
            txtBuscar.Name = "txtBuscar";
            txtBuscar.PlaceholderText = "Buscar por nombre completo o ID...";
            txtBuscar.Size = new Size(200, 23);
            txtBuscar.TabIndex = 1;
            txtBuscar.TextChanged += txtBuscar_TextChanged;
            // 
            // panelDetalle
            // 
            panelDetalle.BorderStyle = BorderStyle.FixedSingle;
            panelDetalle.Controls.Add(lblDetalle);
            panelDetalle.Location = new Point(489, 122);
            panelDetalle.Name = "panelDetalle";
            panelDetalle.Size = new Size(391, 437);
            panelDetalle.TabIndex = 2;
            // 
            // lblDetalle
            // 
            lblDetalle.AutoSize = true;
            lblDetalle.Location = new Point(76, 31);
            lblDetalle.Name = "lblDetalle";
            lblDetalle.Size = new Size(243, 15);
            lblDetalle.TabIndex = 0;
            lblDetalle.Text = "Seleccione un paciente para ver los detalles...";
            // 
            // btnImprimir
            // 
            btnImprimir.Location = new Point(588, 565);
            btnImprimir.Name = "btnImprimir";
            btnImprimir.Size = new Size(75, 23);
            btnImprimir.TabIndex = 3;
            btnImprimir.Text = "PDF";
            btnImprimir.UseVisualStyleBackColor = true;
            btnImprimir.Click += btnImprimir_Click;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(208, 191);
            label1.Name = "label1";
            label1.Size = new Size(45, 15);
            label1.TabIndex = 4;
            label1.Text = "Buscar:";
            // 
            // btnExportarExcel
            // 
            btnExportarExcel.Location = new Point(684, 565);
            btnExportarExcel.Name = "btnExportarExcel";
            btnExportarExcel.Size = new Size(75, 23);
            btnExportarExcel.TabIndex = 5;
            btnExportarExcel.Text = "Excel";
            btnExportarExcel.UseVisualStyleBackColor = true;
            btnExportarExcel.Click += btnExportarExcel_Click;
            // 
            // pictureBox1
            // 
            pictureBox1.Image = (Image)resources.GetObject("pictureBox1.Image");
            pictureBox1.Location = new Point(308, 26);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(151, 143);
            pictureBox1.SizeMode = PictureBoxSizeMode.Zoom;
            pictureBox1.TabIndex = 6;
            pictureBox1.TabStop = false;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI", 11.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label2.Location = new Point(607, 85);
            label2.Name = "label2";
            label2.Size = new Size(145, 20);
            label2.TabIndex = 7;
            label2.Text = "REPORTES MEDICOS";
            // 
            // FormReporte
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(916, 608);
            Controls.Add(label2);
            Controls.Add(pictureBox1);
            Controls.Add(btnExportarExcel);
            Controls.Add(label1);
            Controls.Add(btnImprimir);
            Controls.Add(panelDetalle);
            Controls.Add(txtBuscar);
            Controls.Add(dgvPacientes);
            FormBorderStyle = FormBorderStyle.None;
            Name = "FormReporte";
            Text = "FormReporte";
            ((System.ComponentModel.ISupportInitialize)dgvPacientes).EndInit();
            panelDetalle.ResumeLayout(false);
            panelDetalle.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private DataGridView dgvPacientes;
        private TextBox txtBuscar;
        private Panel panelDetalle;
        private Button btnImprimir;
        private Label label1;
        private Label lblDetalle;
        private Button btnExportarExcel;
        private PictureBox pictureBox1;
        private Label label2;
    }
}