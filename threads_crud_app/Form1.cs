using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace threads_crud_app
{
    public partial class CrudForm : Form
    {
        public CrudForm()
        {
            InitializeComponent();
        }

        private void btnCreate_Click(object sender, EventArgs e)
        {
            listBoxDisplay.Items.Add("Create!");
        }

        private void btnRead_Click(object sender, EventArgs e)
        {
            listBoxDisplay.Items.Add("Read!");
        }

        private void btnUpdate_Click(object sender, EventArgs e)
        {
            listBoxDisplay.Items.Add("Update!");
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            listBoxDisplay.Items.Add("Delete!");
        }

        private void btnClear_Click(object sender, EventArgs e)
        {
            listBoxDisplay.Items.Clear();
        }
    }
}
