using CV.LogicaNegocio;
using CV.Repositorios;
using Entities;

namespace ParcialSemestre2_Axel_De_Mora_
{
    public partial class FrmMain : Form
    {
        private GestorConsulta gestor = new GestorConsulta();
        public FrmMain()
        {
            InitializeComponent();
            dgvConsulta.DataSource = gestor.ObtenerConsultas();
        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }

        private void button2_Click(object sender, EventArgs e)
        {
            throw new NotImplementedException();
        }

        private void btnModificar_Click(object sender, EventArgs e)
        {
            Consulta consulta = (Consulta)dgvConsulta.SelectedRows[0].DataBoundItem;
            new FrmModificarConsulta(consulta).Show();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            new FrmAgregarConsulta().Show();
        }

        private void button3_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }
    }
}
