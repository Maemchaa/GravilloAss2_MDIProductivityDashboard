namespace MDI_Productivity
{
    partial class DailyPlannerForm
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
            this.grpTaskInput = new System.Windows.Forms.GroupBox();
            this.lblTaskName = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.txtTaskName = new System.Windows.Forms.TextBox();
            this.cmbPriority = new System.Windows.Forms.ComboBox();
            this.button1 = new System.Windows.Forms.Button();
            this.btnClearTask = new System.Windows.Forms.Button();
            this.grpTaskList = new System.Windows.Forms.GroupBox();
            this.lstTasks = new System.Windows.Forms.ListBox();
            this.grpTaskInput.SuspendLayout();
            this.grpTaskList.SuspendLayout();
            this.SuspendLayout();
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Shine Monday", 7.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.Location = new System.Drawing.Point(64, 35);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(113, 17);
            this.label1.TabIndex = 0;
            this.label1.Text = "   DAILY PLANNER";
            // 
            // grpTaskInput
            // 
            this.grpTaskInput.Controls.Add(this.btnClearTask);
            this.grpTaskInput.Controls.Add(this.button1);
            this.grpTaskInput.Controls.Add(this.cmbPriority);
            this.grpTaskInput.Controls.Add(this.txtTaskName);
            this.grpTaskInput.Controls.Add(this.label3);
            this.grpTaskInput.Controls.Add(this.lblTaskName);
            this.grpTaskInput.Location = new System.Drawing.Point(19, 87);
            this.grpTaskInput.Name = "grpTaskInput";
            this.grpTaskInput.Size = new System.Drawing.Size(239, 244);
            this.grpTaskInput.TabIndex = 1;
            this.grpTaskInput.TabStop = false;
            this.grpTaskInput.Text = "Task Input";
            // 
            // lblTaskName
            // 
            this.lblTaskName.AutoSize = true;
            this.lblTaskName.Location = new System.Drawing.Point(7, 40);
            this.lblTaskName.Name = "lblTaskName";
            this.lblTaskName.Size = new System.Drawing.Size(79, 17);
            this.lblTaskName.TabIndex = 0;
            this.lblTaskName.Text = "Task Name:";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(10, 85);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(59, 17);
            this.label3.TabIndex = 1;
            this.label3.Text = "Priority:";
            // 
            // txtTaskName
            // 
            this.txtTaskName.Location = new System.Drawing.Point(99, 37);
            this.txtTaskName.Name = "txtTaskName";
            this.txtTaskName.Size = new System.Drawing.Size(121, 25);
            this.txtTaskName.TabIndex = 2;
            // 
            // cmbPriority
            // 
            this.cmbPriority.FormattingEnabled = true;
            this.cmbPriority.Items.AddRange(new object[] {
            "High",
            "Medium",
            "Low"});
            this.cmbPriority.Location = new System.Drawing.Point(99, 85);
            this.cmbPriority.Name = "cmbPriority";
            this.cmbPriority.Size = new System.Drawing.Size(121, 25);
            this.cmbPriority.TabIndex = 3;
            // 
            // button1
            // 
            this.button1.Location = new System.Drawing.Point(83, 149);
            this.button1.Name = "button1";
            this.button1.Size = new System.Drawing.Size(75, 23);
            this.button1.TabIndex = 4;
            this.button1.Text = "Add Task";
            this.button1.UseVisualStyleBackColor = true;
            // 
            // btnClearTask
            // 
            this.btnClearTask.Location = new System.Drawing.Point(74, 178);
            this.btnClearTask.Name = "btnClearTask";
            this.btnClearTask.Size = new System.Drawing.Size(93, 23);
            this.btnClearTask.TabIndex = 5;
            this.btnClearTask.Text = "Clear Task";
            this.btnClearTask.UseVisualStyleBackColor = true;
            // 
            // grpTaskList
            // 
            this.grpTaskList.Controls.Add(this.lstTasks);
            this.grpTaskList.Location = new System.Drawing.Point(285, 87);
            this.grpTaskList.Name = "grpTaskList";
            this.grpTaskList.Size = new System.Drawing.Size(225, 244);
            this.grpTaskList.TabIndex = 2;
            this.grpTaskList.TabStop = false;
            this.grpTaskList.Text = "Task List";
            // 
            // lstTasks
            // 
            this.lstTasks.FormattingEnabled = true;
            this.lstTasks.ItemHeight = 17;
            this.lstTasks.Location = new System.Drawing.Point(18, 40);
            this.lstTasks.Name = "lstTasks";
            this.lstTasks.Size = new System.Drawing.Size(184, 191);
            this.lstTasks.TabIndex = 0;
            // 
            // DailyPlannerForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 17F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 478);
            this.Controls.Add(this.grpTaskList);
            this.Controls.Add(this.grpTaskInput);
            this.Controls.Add(this.label1);
            this.Font = new System.Drawing.Font("Shine Monday", 7.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Name = "DailyPlannerForm";
            this.Text = "DailyPlannerForm";
            this.Load += new System.EventHandler(this.DailyPlannerForm_Load);
            this.grpTaskInput.ResumeLayout(false);
            this.grpTaskInput.PerformLayout();
            this.grpTaskList.ResumeLayout(false);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.GroupBox grpTaskInput;
        private System.Windows.Forms.TextBox txtTaskName;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label lblTaskName;
        private System.Windows.Forms.Button btnClearTask;
        private System.Windows.Forms.Button button1;
        private System.Windows.Forms.ComboBox cmbPriority;
        private System.Windows.Forms.GroupBox grpTaskList;
        private System.Windows.Forms.ListBox lstTasks;
    }
}