using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace TPAvetor
{
    public partial class frmex3 : Form
    {
        public frmex3()
        {
            InitializeComponent();
        }

        double[] A = new double[30];
        double[] B = new double[30];
        int i;
        double x;

        private void btnadd_Click(object sender, EventArgs e)
        {
            btnlimp.Visible = false;

            if (txtA.Text == "")
            {
                MessageBox.Show("Digite um valor!");
                txtA.Focus();
                return;
            }

            x = Convert.ToDouble(txtA.Text);

            A[i] = x;

            txtA.Clear();
            txtA.Focus();
            i++;

            if (i >= 30)
            {
                btnadd.Visible = false;
                txtA.Enabled = false;
                btnconverter.Visible = true;
                i = 0;
            }
        }


        private void btncalc_Click(object sender, EventArgs e)
        {

        }

        private void btnBuscar_Click(object sender, EventArgs e)
        {
            if (txtBuscar.Text == "")
        {
                MessageBox.Show("Digite um valor para buscar!");
                txtBuscar.Focus();
                return;
            }

            double valorBusca = Convert.ToDouble(txtBuscar.Text);
            bool encontrado = false;
            int posicao = -1;

            for (int j = 0; j < B.Length; j++)
            {
                if (B[j] == valorBusca)
                {
                    encontrado = true;
                    posicao = j;
                    break;
                }
            }

            if (encontrado)
            {
                txtBuscarA.Text = A[posicao].ToString();
                txtBuscarB.Text = B[posicao].ToString();
            }
            else
            {
                MessageBox.Show("Número não encontrado na matriz B!");
                txtBuscarA.Clear();
                txtBuscarB.Clear();
            }
        }

        private void btnlimp_Click(object sender, EventArgs e)
        {
            resultado.Clear();
            txtA.Clear();
            txtA.Enabled = true;
            txtA.Focus();
            i = 0;

            btnconverter.Visible = false;
            btnadd.Visible = true;

            txtBuscar.Clear();
            txtBuscarA.Clear();
            txtBuscarB.Clear();
        }

        private void btnvolt_Click(object sender, EventArgs e)
        {
            Hide();
            frmmenu menu = new frmmenu();
            menu.Show();
        }

        private void btnconverter_Click(object sender, EventArgs e)
        {
            resultado.Clear();

            for (i = 0; i < 30; i++)
            {
                B[i] = Math.Pow(A[i], 3); // cubo do elemento de A
                resultado.Text += $"A[{i}] = {A[i]}  →  B[{i}] = {B[i]}\r\n";
            }

            btnlimp.Visible = true;
        }

        private void frmex3_Load(object sender, EventArgs e)
        {

        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {

        }
    }
}
