namespace MDI_Productivity
{
    partial class HabitTrackerForm
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.label1 = new System.Windows.Forms.Label();
            this.grpHabitInput = new System.Windows.Forms.GroupBox();
            this.lblHabitName = new System.Windows.Forms.Label();
            this.txtHabitName = new System.Windows.Forms.TextBox();
            this.btnAddHabit = new System.Windows.Forms.Button();
            this.btnMarkDone = new System.Windows.Forms.Button();
            this.grpHabitList = new System.Windows.Forms.GroupBox();
            this.lstHabits = new System.Windows.Forms.ListBox();
            this.lstCompletedHabits = new System.Windows.Forms.ListBox();
            this.grpHabitInput.SuspendLayout();
            this.grpHabitList.SuspendLayout();
            this.SuspendLayout();
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(207, 36);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(92, 17);
            this.label1.TabIndex = 0;
            this.label1.Text = "Habit Tracker";
            // 
            // grpHabitInput
            // 
            this.grpHabitInput.Controls.Add(this.btnMarkDone);
            this.grpHabitInput.Controls.Add(this.btnAddHabit);
            this.grpHabitInput.Controls.Add(this.txtHabitName);
            this.grpHabitInput.Controls.Add(this.lblHabitName);
            this.grpHabitInput.Location = new System.Drawing.Point(64, 73);
            this.grpHabitInput.Name = "grpHabitInput";
            this.grpHabitInput.Size = new System.Drawing.Size(235, 180);
            this.grpHabitInput.TabIndex = 1;
            this.grpHabitInput.TabStop = false;
            this.grpHabitInput.Text = "Habit Input";
            // 
            // lblHabitName
            // 
            this.lblHabitName.AutoSize = true;
            this.lblHabitName.Location = new System.Drawing.Point(7, 41);
            this.lblHabitName.Name = "lblHabitName";
            this.lblHabitName.Size = new System.Drawing.Size(84, 17);
            this.lblHabitName.TabIndex = 0;
            this.lblHabitName.Text = "Habit Name:";
            // 
            // txtHabitName
            // 
            this.txtHabitName.Location = new System.Drawing.Point(117, 35);
            this.txtHabitName.Name = "txtHabitName";
            this.txtHabitName.Size = new System.Drawing.Size(100, 25);
            this.txtHabitName.TabIndex = 1;
            // 
            // btnAddHabit
            // 
            this.btnAddHabit.Location = new System.Drawing.Point(72, 97);
            this.btnAddHabit.Name = "btnAddHabit";
            this.btnAddHabit.Size = new System.Drawing.Size(86, 23);
            this.btnAddHabit.TabIndex = 2;
            this.btnAddHabit.Text = "Add Habit";
            this.btnAddHabit.UseVisualStyleBackColor = true;
            // 
            // btnMarkDone
            // 
            this.btnMarkDone.Location = new System.Drawing.Point(63, 126);
            this.btnMarkDone.Name = "btnMarkDone";
            this.btnMarkDone.Size = new System.Drawing.Size(105, 26);
            this.btnMarkDone.TabIndex = 3;
            this.btnMarkDone.Text = "Mark as done";
            this.btnMarkDone.UseVisualStyleBackColor = true;
            // 
            // grpHabitList
            // 
            this.grpHabitList.Controls.Add(this.lstCompletedHabits);
            this.grpHabitList.Controls.Add(this.lstHabits);
            this.grpHabitList.Location = new System.Drawing.Point(74, 277);
            this.grpHabitList.Name = "grpHabitList";
            this.grpHabitList.Size = new System.Drawing.Size(291, 142);
            this.grpHabitList.TabIndex = 2;
            this.grpHabitList.TabStop = false;
            this.grpHabitList.Text = " Habit List";
            // 
            // lstHabits
            // 
            this.lstHabits.FormattingEnabled = true;
            this.lstHabits.ItemHeight = 17;
            this.lstHabits.Location = new System.Drawing.Point(7, 25);
            this.lstHabits.Name = "lstHabits";
            this.lstHabits.Size = new System.Drawing.Size(120, 89);
            this.lstHabits.TabIndex = 0;
            // 
            // lstCompletedHabits
            // 
            this.lstCompletedHabits.FormattingEnabled = true;
            this.lstCompletedHabits.ItemHeight = 17;
            this.lstCompletedHabits.Location = new System.Drawing.Point(151, 25);
            this.lstCompletedHabits.Name = "lstCompletedHabits";
            this.lstCompletedHabits.Size = new System.Drawing.Size(120, 89);
            this.lstCompletedHabits.TabIndex = 1;
            // 
            // HabitTrackerForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 17F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(541, 458);
            this.Controls.Add(this.grpHabitList);
            this.Controls.Add(this.grpHabitInput);
            this.Controls.Add(this.label1);
            this.Font = new System.Drawing.Font("Shine Monday", 7.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Name = "HabitTrackerForm";
            this.Text = "HabitTrackerForm";
            this.Load += new System.EventHandler(this.HabitTrackerForm_Load);
            this.grpHabitInput.ResumeLayout(false);
            this.grpHabitInput.PerformLayout();
            this.grpHabitList.ResumeLayout(false);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.GroupBox grpHabitInput;
        private System.Windows.Forms.TextBox txtHabitName;
        private System.Windows.Forms.Label lblHabitName;
        private System.Windows.Forms.Button btnMarkDone;
        private System.Windows.Forms.Button btnAddHabit;
        private System.Windows.Forms.GroupBox grpHabitList;
        private System.Windows.Forms.ListBox lstCompletedHabits;
        private System.Windows.Forms.ListBox lstHabits;
    }
}