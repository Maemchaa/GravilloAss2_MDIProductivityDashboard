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
    public partial class HabitTrackerForm : Form
    {
        public HabitTrackerForm()
        {
            InitializeComponent();
        }
        private void btnAddHabit_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtHabitName.Text))
            {
                MessageBox.Show("Enter a habit.");
                return;
            }

            lstHabits.Items.Add(txtHabitName.Text);
            txtHabitName.Clear();
        }
        private void btnMarkDone_Click(object sender, EventArgs e)
        {
            if (lstHabits.SelectedItem == null)
            {
                MessageBox.Show("Select a habit first.");
                return;
            }

            lstCompletedHabits.Items.Add(lstHabits.SelectedItem.ToString());
            lstHabits.Items.Remove(lstHabits.SelectedItem);
        }

        private void HabitTrackerForm_Load(object sender, EventArgs e)
        {

        }
    }
}
