using CV.LogicaNegocio;
using CV.Repositorios;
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
    public partial class FrmAgregarConsulta : Form
    {
        private GestorConsulta gestorConsulta = new GestorConsulta();

        public FrmAgregarConsulta()
        {
            InitializeComponent();
            
        }

        private void FrmAgregarConsulta_Load(object sender, EventArgs e)
        {

        }

        private void comboBox2_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void btnCerrar_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void btnAgregarConsulta_Click(object sender, EventArgs e)
        {
            DateTime fecha = dtpFecha.Value.Date;
            string motivo = tbxMotivo.Text;
            string diagnostico = rtbDiagnostico.Text;
            decimal importe = (decimal) numImporte.Value;
            Veterinario veterinario = (Veterinario) cbxVeterinario.SelectedValue;
            Mascota mascota = (Mascota)cbxMascota.SelectedValue;


            Consulta consulta = new Consulta() 
            {
                Fecha = fecha,
                Motivo = motivo,
                Diagnostico = diagnostico,
                Importe = importe,
                Estado = Entities.Enumerators.EstadoConsulta.enProceso,
                Veterinario = veterinario,
                Mascota = mascota

            };
            
            bool validacion = gestorConsulta.ValidarConsulta(consulta);

            if (validacion == true)
                gestorConsulta.RegistrarConsulta(consulta);

            

            
        }
    }
}
