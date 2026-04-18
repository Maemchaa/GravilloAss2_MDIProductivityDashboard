using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace MDI_Productivity
{
    public partial class DailyPlannerForm : Form
    {
        public DailyPlannerForm()
        {
            InitializeComponent();
        }
        private void btnAddTask_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtTaskName.Text))
            {
                MessageBox.Show("Task name is required.");
                return;
            }

            if (cmbPriority.SelectedIndex == -1)
            {
                MessageBox.Show("Select a priority.");
                return;
            }

            lstTasks.Items.Add($"{txtTaskName.Text} - {cmbPriority.Text}");

            txtTaskName.Clear();
            cmbPriority.SelectedIndex = -1;
        }

        private void btnClearTask_Click(object sender, EventArgs e)
        {
            txtTaskName.Clear();
            cmbPriority.SelectedIndex = -1;
        }

        private void DailyPlannerForm_Load(object sender, EventArgs e)
        {

        }
    }
}
