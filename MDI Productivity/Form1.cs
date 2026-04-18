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
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }
        private Form OpenChildForm(Type formType)
        {
            foreach (Form frm in this.MdiChildren)
            {
                if (frm.GetType() == formType)
                {
                    frm.Activate();
                    return frm;
                }
            }

            Form newForm = (Form)Activator.CreateInstance(formType);
            newForm.MdiParent = this;
            newForm.Show();
            return newForm;
        }
        

        private void mnuHabitTracker_Click(object sender, EventArgs e)
        {
            OpenChildForm(typeof(HabitTrackerForm));
        }

        private void mnuNotes_Click(object sender, EventArgs e)
        {
            OpenChildForm(typeof(NotesForm));
        }

        private void mnuTimer_Click(object sender, EventArgs e)
        {
            OpenChildForm(typeof(FocusTimerForm));
        }

        private void mnuAbout_Click(object sender, EventArgs e)
        {
            OpenChildForm(typeof(lblSystemTitle));
        }

        private void mnuExit_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void mnuCascade_Click(object sender, EventArgs e)
        {
            LayoutMdi(MdiLayout.Cascade);
        }
        private void mnuTileH_Click(object sender, EventArgs e)
        {
            LayoutMdi(MdiLayout.TileHorizontal);
        }

        private void mnuTileV_Click(object sender, EventArgs e)
        {
            LayoutMdi(MdiLayout.TileVertical);
        }
        private void OpenChildForm(Form childForm)
        {
            foreach (Form openForm in this.MdiChildren)
            {
                if (openForm.GetType() == childForm.GetType())
                {
                    openForm.Activate();
                    return;
                }
            }

            childForm.MdiParent = this;
            childForm.Show();
        }
        private void dailyPlannerToolStripMenuItem_Click(object sender, EventArgs e)
        {
           
        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }
    }
}
