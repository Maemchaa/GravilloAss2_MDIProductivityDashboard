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
    public partial class lblSystemTitle : Form
    {
        public lblSystemTitle()
        {
            InitializeComponent();
        }

        private void lblSystemTitle_Load(object sender, EventArgs e)
        {

        }

        private void btnStop_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
