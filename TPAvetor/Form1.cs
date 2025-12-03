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
    public partial class frmmenu : Form
    {
        public frmmenu()
        {
            InitializeComponent();
        }

        private void ex1ToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Hide();
            frmex1 ex1 = new frmex1();
            ex1.Show();
        }

        private void ex2ToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Hide();
            frmex2 frmex2 = new frmex2();
            frmex2.Show();
        }

        private void ex3ToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Hide();
            frmex3 frmex3 = new frmex3();
            frmex3.Show();
        }
    }
}
