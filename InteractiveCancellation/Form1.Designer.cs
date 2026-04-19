namespace InteractiveCancellation
{
    partial class Form1
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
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
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            progressBar1 = new ProgressBar();
            buttonDownload = new Button();
            buttonCancel = new Button();
            labelStatus = new Label();
            buttonProcess = new Button();
            SuspendLayout();
            // 
            // progressBar1
            // 
            progressBar1.Location = new Point(65, 99);
            progressBar1.Name = "progressBar1";
            progressBar1.Size = new Size(231, 23);
            progressBar1.TabIndex = 0;
            // 
            // buttonDownload
            // 
            buttonDownload.Location = new Point(65, 55);
            buttonDownload.Name = "buttonDownload";
            buttonDownload.Size = new Size(111, 23);
            buttonDownload.TabIndex = 1;
            buttonDownload.Text = "Download File";
            buttonDownload.UseVisualStyleBackColor = true;
            buttonDownload.Click += buttonDownload_Click;
            // 
            // buttonCancel
            // 
            buttonCancel.Location = new Point(185, 55);
            buttonCancel.Name = "buttonCancel";
            buttonCancel.Size = new Size(111, 23);
            buttonCancel.TabIndex = 3;
            buttonCancel.Text = "Cancel Download";
            buttonCancel.UseVisualStyleBackColor = true;
            buttonCancel.Click += buttonCancel_Click;
            // 
            // labelStatus
            // 
            labelStatus.AutoSize = true;
            labelStatus.Location = new Point(65, 81);
            labelStatus.Name = "labelStatus";
            labelStatus.Size = new Size(0, 15);
            labelStatus.TabIndex = 4;
            // 
            // buttonProcess
            // 
            buttonProcess.Location = new Point(65, 142);
            buttonProcess.Name = "buttonProcess";
            buttonProcess.Size = new Size(75, 23);
            buttonProcess.TabIndex = 5;
            buttonProcess.Text = "Process";
            buttonProcess.UseVisualStyleBackColor = true;
            buttonProcess.Click += buttonProcess_Click;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(374, 209);
            Controls.Add(buttonProcess);
            Controls.Add(labelStatus);
            Controls.Add(buttonCancel);
            Controls.Add(buttonDownload);
            Controls.Add(progressBar1);
            Name = "Form1";
            Text = "User-Driven Operations";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private ProgressBar progressBar1;
        private Button buttonDownload;
        private Button buttonCancel;
        private Label labelStatus;
        private Button buttonProcess;
    }
}
