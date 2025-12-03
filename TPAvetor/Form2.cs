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
    public partial class frmex1 : Form
    {
        public frmex1()
        {
            InitializeComponent();
            i = 0;
        }

        Double[] A = new Double[15];
        Double[] B = new Double[15];
        Int32 i;
        double x;

        private void lstresult_TextChanged(object sender, EventArgs e)
        {

        }

        private void btnadd_Click(object sender, EventArgs e)
        {
            if (txtA.Text == "")
            {
                MessageBox.Show("Digite um valor!");
                txtA.Focus();
                return;

            }

            if (i <= 14)
            {
                x = Convert.ToDouble(txtA.Text);
                A[i] = x;
                txtA.Clear();
                txtA.Focus();
                btncalc.Visible = false;
                btnlimp.Visible = false;
                i++;


            }
            if (i > 14)
            {
                btnadd.Visible = false;
                txtA.Enabled = false;
                btncalc.Visible = true;

                i = 0;

            }

        }

        private void btnlimp_Click(object sender, EventArgs e)
        {
            resultado.Clear();
            txtA.Enabled = true;
            txtA.Focus();
            i = 0;
            btncalc.Visible = false;
            btnadd.Visible = true;
        }

        private void btnvolt_Click(object sender, EventArgs e)
        {
            Hide();
            frmmenu menu = new frmmenu();
            menu.Show();
        }

        private void btncalc_Click_1(object sender, EventArgs e)
        {
            for (i = 0; i <= 14; i++)
            {
                B[i] = A[i] * A[i];

                resultado.Text += A[i] + "=" + B[i] + "\r\n";
                btnlimp.Visible = true;
            }
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }
    }
    }
