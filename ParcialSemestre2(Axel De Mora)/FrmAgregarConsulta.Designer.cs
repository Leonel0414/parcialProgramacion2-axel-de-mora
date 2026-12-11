namespace ParcialSemestre2_Axel_De_Mora_
{
    partial class FrmAgregarConsulta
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
            btnAgregarConsulta = new Button();
            btnCerrar = new Button();
            label1 = new Label();
            label2 = new Label();
            label3 = new Label();
            label4 = new Label();
            label5 = new Label();
            label6 = new Label();
            tbxMotivo = new TextBox();
            rtbDiagnostico = new RichTextBox();
            dtpFecha = new DateTimePicker();
            numImporte = new NumericUpDown();
            cbxVeterinario = new ComboBox();
            cbxMascota = new ComboBox();
            label7 = new Label();
            ((System.ComponentModel.ISupportInitialize)numImporte).BeginInit();
            SuspendLayout();
            // 
            // btnAgregarConsulta
            // 
            btnAgregarConsulta.Location = new Point(442, 397);
            btnAgregarConsulta.Name = "btnAgregarConsulta";
            btnAgregarConsulta.Size = new Size(75, 23);
            btnAgregarConsulta.TabIndex = 0;
            btnAgregarConsulta.Text = "Agregar";
            btnAgregarConsulta.UseVisualStyleBackColor = true;
            btnAgregarConsulta.Click += btnAgregarConsulta_Click;
            // 
            // btnCerrar
            // 
            btnCerrar.Location = new Point(94, 397);
            btnCerrar.Name = "btnCerrar";
            btnCerrar.Size = new Size(75, 23);
            btnCerrar.TabIndex = 1;
            btnCerrar.Text = "Cerrar";
            btnCerrar.UseVisualStyleBackColor = true;
            btnCerrar.Click += btnCerrar_Click;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(77, 301);
            label1.Name = "label1";
            label1.Size = new Size(38, 15);
            label1.TabIndex = 2;
            label1.Text = "Fecha";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(77, 61);
            label2.Name = "label2";
            label2.Size = new Size(45, 15);
            label2.TabIndex = 3;
            label2.Text = "Motivo";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(77, 115);
            label3.Name = "label3";
            label3.Size = new Size(70, 15);
            label3.TabIndex = 4;
            label3.Text = "Diagnostico";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(351, 297);
            label4.Name = "label4";
            label4.Size = new Size(49, 15);
            label4.TabIndex = 5;
            label4.Text = "Importe";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(77, 245);
            label5.Name = "label5";
            label5.Size = new Size(63, 15);
            label5.TabIndex = 6;
            label5.Text = "Veterinario";
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Location = new Point(351, 245);
            label6.Name = "label6";
            label6.Size = new Size(52, 15);
            label6.TabIndex = 7;
            label6.Text = "Mascota";
            // 
            // tbxMotivo
            // 
            tbxMotivo.Location = new Point(77, 89);
            tbxMotivo.Name = "tbxMotivo";
            tbxMotivo.Size = new Size(440, 23);
            tbxMotivo.TabIndex = 8;
            // 
            // rtbDiagnostico
            // 
            rtbDiagnostico.Location = new Point(77, 138);
            rtbDiagnostico.Name = "rtbDiagnostico";
            rtbDiagnostico.Size = new Size(440, 94);
            rtbDiagnostico.TabIndex = 10;
            rtbDiagnostico.Text = "";
            // 
            // dtpFecha
            // 
            dtpFecha.Location = new Point(94, 319);
            dtpFecha.Name = "dtpFecha";
            dtpFecha.Size = new Size(155, 23);
            dtpFecha.TabIndex = 11;
            // 
            // numImporte
            // 
            numImporte.Location = new Point(362, 315);
            numImporte.Name = "numImporte";
            numImporte.Size = new Size(155, 23);
            numImporte.TabIndex = 12;
            // 
            // cbxVeterinario
            // 
            cbxVeterinario.FormattingEnabled = true;
            cbxVeterinario.Location = new Point(94, 263);
            cbxVeterinario.Name = "cbxVeterinario";
            cbxVeterinario.Size = new Size(155, 23);
            cbxVeterinario.TabIndex = 13;
            // 
            // cbxMascota
            // 
            cbxMascota.FormattingEnabled = true;
            cbxMascota.Location = new Point(362, 263);
            cbxMascota.Name = "cbxMascota";
            cbxMascota.Size = new Size(155, 23);
            cbxMascota.TabIndex = 14;
            cbxMascota.SelectedIndexChanged += comboBox2_SelectedIndexChanged;
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Location = new Point(236, 22);
            label7.Name = "label7";
            label7.Size = new Size(99, 15);
            label7.TabIndex = 15;
            label7.Text = "Agregar Consulta";
            // 
            // FrmAgregarConsulta
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(624, 450);
            Controls.Add(label7);
            Controls.Add(cbxMascota);
            Controls.Add(cbxVeterinario);
            Controls.Add(numImporte);
            Controls.Add(dtpFecha);
            Controls.Add(rtbDiagnostico);
            Controls.Add(tbxMotivo);
            Controls.Add(label6);
            Controls.Add(label5);
            Controls.Add(label4);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(label1);
            Controls.Add(btnCerrar);
            Controls.Add(btnAgregarConsulta);
            Name = "FrmAgregarConsulta";
            Text = "FrmAgregarConsulta";
            Load += FrmAgregarConsulta_Load;
            ((System.ComponentModel.ISupportInitialize)numImporte).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Button btnAgregarConsulta;
        private Button btnCerrar;
        private Label label1;
        private Label label2;
        private Label label3;
        private Label label4;
        private Label label5;
        private Label label6;
        private TextBox tbxMotivo;
        private RichTextBox rtbDiagnostico;
        private DateTimePicker dtpFecha;
        private NumericUpDown numImporte;
        private ComboBox cbxVeterinario;
        private ComboBox cbxMascota;
        private Label label7;
    }
}