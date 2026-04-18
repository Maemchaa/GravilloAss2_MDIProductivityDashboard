namespace MDI_Productivity
{
    partial class FocusTimerForm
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
            this.components = new System.ComponentModel.Container();
            this.label1 = new System.Windows.Forms.Label();
            this.grpTimerSettings = new System.Windows.Forms.GroupBox();
            this.lblMinutes = new System.Windows.Forms.Label();
            this.txtMinutes = new System.Windows.Forms.TextBox();
            this.btnStart = new System.Windows.Forms.Button();
            this.btnStop = new System.Windows.Forms.Button();
            this.grpTimerDisplay = new System.Windows.Forms.GroupBox();
            this.timerFocus = new System.Windows.Forms.Timer(this.components);
            this.grpTimerSettings.SuspendLayout();
            this.SuspendLayout();
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(192, 39);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(82, 17);
            this.label1.TabIndex = 0;
            this.label1.Text = "Focus Timer";
            // 
            // grpTimerSettings
            // 
            this.grpTimerSettings.Controls.Add(this.btnStop);
            this.grpTimerSettings.Controls.Add(this.btnStart);
            this.grpTimerSettings.Controls.Add(this.txtMinutes);
            this.grpTimerSettings.Controls.Add(this.lblMinutes);
            this.grpTimerSettings.Location = new System.Drawing.Point(35, 84);
            this.grpTimerSettings.Name = "grpTimerSettings";
            this.grpTimerSettings.Size = new System.Drawing.Size(218, 206);
            this.grpTimerSettings.TabIndex = 1;
            this.grpTimerSettings.TabStop = false;
            this.grpTimerSettings.Text = "Timer Setting";
            // 
            // lblMinutes
            // 
            this.lblMinutes.AutoSize = true;
            this.lblMinutes.Location = new System.Drawing.Point(7, 25);
            this.lblMinutes.Name = "lblMinutes";
            this.lblMinutes.Size = new System.Drawing.Size(62, 17);
            this.lblMinutes.TabIndex = 0;
            this.lblMinutes.Text = "Minutes:";
            // 
            // txtMinutes
            // 
            this.txtMinutes.Location = new System.Drawing.Point(99, 25);
            this.txtMinutes.Name = "txtMinutes";
            this.txtMinutes.Size = new System.Drawing.Size(100, 25);
            this.txtMinutes.TabIndex = 1;
            // 
            // btnStart
            // 
            this.btnStart.Location = new System.Drawing.Point(67, 83);
            this.btnStart.Name = "btnStart";
            this.btnStart.Size = new System.Drawing.Size(75, 23);
            this.btnStart.TabIndex = 2;
            this.btnStart.Text = "Start";
            this.btnStart.UseVisualStyleBackColor = true;
            this.btnStart.Click += new System.EventHandler(this.btnStart_Click);
            // 
            // btnStop
            // 
            this.btnStop.Location = new System.Drawing.Point(67, 128);
            this.btnStop.Name = "btnStop";
            this.btnStop.Size = new System.Drawing.Size(75, 23);
            this.btnStop.TabIndex = 3;
            this.btnStop.Text = "Stop";
            this.btnStop.UseVisualStyleBackColor = true;
            this.btnStop.Click += new System.EventHandler(this.btnStop_Click);
            // 
            // grpTimerDisplay
            // 
            this.grpTimerDisplay.Location = new System.Drawing.Point(35, 306);
            this.grpTimerDisplay.Name = "grpTimerDisplay";
            this.grpTimerDisplay.Size = new System.Drawing.Size(218, 135);
            this.grpTimerDisplay.TabIndex = 2;
            this.grpTimerDisplay.TabStop = false;
            this.grpTimerDisplay.Text = "Timer Display";
            // 
            // FocusTimerForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 17F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 478);
            this.Controls.Add(this.grpTimerDisplay);
            this.Controls.Add(this.grpTimerSettings);
            this.Controls.Add(this.label1);
            this.Font = new System.Drawing.Font("Shine Monday", 7.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Name = "FocusTimerForm";
            this.Text = "FocusTimerForm";
            this.Load += new System.EventHandler(this.FocusTimerForm_Load);
            this.grpTimerSettings.ResumeLayout(false);
            this.grpTimerSettings.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.GroupBox grpTimerSettings;
        private System.Windows.Forms.Button btnStop;
        private System.Windows.Forms.Button btnStart;
        private System.Windows.Forms.TextBox txtMinutes;
        private System.Windows.Forms.Label lblMinutes;
        private System.Windows.Forms.GroupBox grpTimerDisplay;
        private System.Windows.Forms.Timer timerFocus;
    }
}