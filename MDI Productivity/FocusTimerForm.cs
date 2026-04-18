using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.Header;

namespace MDI_Productivity
{
    public partial class FocusTimerForm : Form
    {
        public FocusTimerForm()
        {
            InitializeComponent();
        }
        

        private void groupBox1_Enter(object sender, EventArgs e)
        {

        }

        private void FocusTimerForm_Load(object sender, EventArgs e)
        {

        }

        private void btnStart_Click(object sender, EventArgs e)
        {
            try
            {
                int minutes = int.Parse(txtMinutes.Text);

                if (minutes <= 0)
                {
                    MessageBox.Show("Enter valid minutes.");
                    return;
                }
                timerFocus.Start();
            }
            catch
            {
                MessageBox.Show("Please enter a valid number.");
            }
        }

        private void btnStop_Click(object sender, EventArgs e)
        {
            timerFocus.Stop();
        }

    }
}
