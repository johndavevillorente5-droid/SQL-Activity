namespace Villorente_OOPCPE201
{
    partial class Activity24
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
            Display123 = new ListBox();
            SuspendLayout();
            // 
            // Display123
            // 
            Display123.FormattingEnabled = true;
            Display123.ItemHeight = 15;
            Display123.Location = new Point(12, -2);
            Display123.Name = "Display123";
            Display123.Size = new Size(1069, 499);
            Display123.TabIndex = 0;
            // 
            // Activity24
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1323, 606);
            Controls.Add(Display123);
            Name = "Activity24";
            Text = "Form9";
            ResumeLayout(false);
        }

        #endregion

        public ListBox Display123;
    }
}