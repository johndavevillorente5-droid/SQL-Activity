namespace Villorente_OOPCPE201
{
    partial class Form11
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
            backgroundWorker1 = new System.ComponentModel.BackgroundWorker();
            Display342 = new ListBox();
            SuspendLayout();
            // 
            // Display342
            // 
            Display342.FormattingEnabled = true;
            Display342.ItemHeight = 15;
            Display342.Location = new Point(34, 22);
            Display342.Name = "Display342";
            Display342.Size = new Size(1096, 499);
            Display342.TabIndex = 1;
            Display342.SelectedIndexChanged += Display342_SelectedIndexChanged;
            // 
            // Form11
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1484, 652);
            Controls.Add(Display342);
            Name = "Form11";
            Text = "Form11";
            Load += Form11_Load;
            ResumeLayout(false);
        }

        #endregion

        private System.ComponentModel.BackgroundWorker backgroundWorker1;
        public ListBox Display342;
    }
}