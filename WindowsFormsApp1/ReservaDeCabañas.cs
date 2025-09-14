using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace WindowsFormsApp1
{

    public partial class frmReservaDeCabañas : Form
    {
        private const float TIPOA = 20;
        public const float TIPOB = 34;
        const float COCINA = 1;
        const float HELADERA = 1.5f;
        const float TELEVISOR = 2;
        const float PORPERSONA = 1;



        public frmReservaDeCabañas()
        {
            InitializeComponent();
        }

        private void cmbTipo_SelectedIndexChanged(object sender, EventArgs e)
        {
            int I = 0;

            cmbPersonas.Items.Clear();

            if (cmbTipo.SelectedIndex == 0)
            {
                for (I = 1; I <= 4; I++)
                {
                    cmbPersonas.Items.Add(I);

                }
            }
            else
            {
                for (I = 1; I <= 8; I++)
                {
                    cmbPersonas.Items.Add(I);
                }
            }
            cmbPersonas.SelectedIndex = 0;
        }

        private void frmReservaDeCabañas_Load(object sender, EventArgs e)
        {
            cmbTipo.Items.Clear();
            cmbTipo.Items.Add("Tipo A");
            cmbTipo.Items.Add("Tipo B");

            cmbTipo.SelectedIndex = 0;

            txtDías.Text = "1";

            chkCocina.Checked = false;
            chkHeladera.Checked = false;
            chkTelevisor.Checked = false;

            optEfectivo.Checked = true;
            txtNombre.Text = "";
            txtTeléfonos.Text = "";

            cmbTarjetas.Items.Clear();
            cmbTarjetas.Items.Add("Card Red");
            cmbTarjetas.Items.Add("Card Green");
            cmbTarjetas.Items.Add("Card Blue");

            btnAceptar.Enabled = false;
        }

        private void optEfectivo_CheckedChanged(object sender, EventArgs e)
        {
            cmbTarjetas.Enabled = false;
            cmbTarjetas.SelectedIndex = -1;
        }

        private void optTarjeta_CheckedChanged(object sender, EventArgs e)
        {
            cmbTarjetas.Enabled = true;
            cmbTarjetas.SelectedIndex = 0;
        }

        private void txtDías_TextChanged(object sender, EventArgs e)
        {
            if (txtDías.Text != "" && txtDías.Text != "0" && txtNombre.Text != "" && txtTeléfonos.Text != "")
            {
                btnAceptar.Enabled = true;
            }
            else
            {
                btnAceptar.Enabled = false;
            }
            
        }

        private void txtNombre_TextChanged(object sender, EventArgs e)
        {
            if (txtDías.Text != "" && txtDías.Text != "0" && txtNombre.Text != "" && txtTeléfonos.Text != "")
            {
                btnAceptar.Enabled = true;
            }
            else
            {
                btnAceptar.Enabled = false;
            }
        }

        private void txtTeléfonos_TextChanged(object sender, EventArgs e)
        {
            if (txtDías.Text != "" && txtDías.Text != "0" && txtNombre.Text != "" && txtTeléfonos.Text != "")
            {
                btnAceptar.Enabled = true;
            }
            else
            {
                btnAceptar.Enabled = false;
            }
        }

        private void btnAceptar_Click(object sender, EventArgs e)
        {
            float PrecioBase;
            float Opcionales = 0; // Inicializar Opcionales en 0
            float Recargo;
            int Días;
            float Total;

            Días = int.Parse(txtDías.Text);

            if (cmbTipo.SelectedIndex == 0)
            {
                PrecioBase = TIPOA;
            }
            else
            {
                PrecioBase = TIPOB;
            }

            PrecioBase = PrecioBase + (PORPERSONA * int.Parse(cmbPersonas.Text));

            if (chkCocina.Checked == true)
            {
                Opcionales = Opcionales + COCINA;

                if (chkHeladera.Checked == true)
                {
                    Opcionales = Opcionales + HELADERA;
                    if (chkTelevisor.Checked == true)
                    {
                        Opcionales = Opcionales + TELEVISOR;
                    }
                }
                else
                {
                    if (chkTelevisor.Checked == true)
                    {
                        Opcionales = Opcionales + TELEVISOR;
                    }
                }
            }

            Total = (PrecioBase + Opcionales) * Días;

            if (cmbTarjetas.SelectedIndex == 0)
            {
                Recargo = Total * 10 / 100;
            }
            else
            {
                Recargo = Total * 20 / 100;
            }
            Total = Total + Recargo;

            MessageBox.Show("Total = " + Total.ToString(), "Importe de la reserva",
                MessageBoxButtons.OK, MessageBoxIcon.Information);

            cmbTipo.SelectedIndex = 0;
            txtDías.Text = "1";
            chkCocina.Checked = false;
            chkHeladera.Checked = false;
            chkTelevisor.Checked = false;

            optEfectivo.Checked = true;
            txtNombre.Text = "";
            txtTeléfonos.Text = "";

        }
         