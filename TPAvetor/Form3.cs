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
    public partial class frmex2 : Form
    {
        public frmex2()
        {
            InitializeComponent();
            i = 0;
        }

        Double[] A = new Double[10];
        Double[] B = new Double[10];
        Int32 i;
        double x;


        private void btncalc_Click(object sender, EventArgs e)
        {

        }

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

            if (x <= 0)
            {
                MessageBox.Show("Digite apenas valores positivos!");
                txtA.Clear();
                txtA.Focus();
                return;
            }

            A[i] = x;

            txtA.Clear();
            txtA.Focus();
            i++;


            if (i > 9)
            {
                btnadd.Visible = false;
                txtA.Enabled = false;
                btnconverter.Visible = true;
                i = 0;
            }
        }
        

        private void btnlimp_Click(object sender, EventArgs e)
        {
            resultado.Clear();
            txtA.Enabled = true;
            txtA.Focus();
            txtA.Clear();

            i = 0;

            btnconverter.Visible = false;
            btnadd.Visible = true;
        }

        private void btnvolt_Click(object sender, EventArgs e)
        {
            Hide();
            frmmenu menu = new frmmenu();
            menu.Show();
        }

        private void resultado_TextChanged(object sender, EventArgs e)
        {


        }

        private void btnconverter_Click(object sender, EventArgs e)
        {
            resultado.Clear();

            for (i = 0; i <= 9; i++)
            {
                B[i] = A[i] * (-1);

                resultado.Text += A[i] + "= " + B[i] + "\r\n";

            }

            btnlimp.Visible = true;
        }
    }
}
