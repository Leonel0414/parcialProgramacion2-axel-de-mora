using Entities;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace ParcialSemestre2_Axel_De_Mora_
{
    public partial class FrmModificarConsulta : Form
    {
        private Consulta consulta;
        public FrmModificarConsulta(Consulta Mconsulta)
        {
            InitializeComponent();
            consulta = Mconsulta;

            tbxMotivo.Text = consulta.Motivo;
            dtpFecha.Value = consulta.Fecha;
            rtbDiagnostico.Text = consulta.Diagnostico;
            numImporte.Value = consulta.Importe;
            cbxVeterinario.SelectedValue = consulta.Veterinario;
            cbxMascota.SelectedValue = consulta.Mascota;



        }

        private void btnModificarConsulta_Click(object sender, EventArgs e)
        {
            DateTime fecha = dtpFecha.Value.Date;
            string motivo = tbxMotivo.Text;
            string diagnostico = rtbDiagnostico.Text;
            decimal importe = (decimal)numImporte.Value;
            Veterinario veterinario = (Veterinario)cbxVeterinario.SelectedValue;
            Mascota mascota = (Mascota)cbxMascota.SelectedValue;
            string observacion = rtbObservacion.Text;
            decimal importeDef = (decimal)numImporteDef.Value;


        }

        private void btnCerrar_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
