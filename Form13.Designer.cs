namespace Villorente_OOPCPE201
{
    partial class Form13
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
            Displaylistbox = new ListBox();
            Countrybox = new ComboBox();
            ShowBtn = new Button();
            NumberBox = new TextBox();
            label1 = new Label();
            label2 = new Label();
            SuspendLayout();
            // 
            // Displaylistbox
            // 
            Displaylistbox.FormattingEnabled = true;
            Displaylistbox.ItemHeight = 15;
            Displaylistbox.Location = new Point(191, 225);
            Displaylistbox.Name = "Displaylistbox";
            Displaylistbox.Size = new Size(481, 334);
            Displaylistbox.TabIndex = 0;
            // 
            // Countrybox
            // 
            Countrybox.FormattingEnabled = true;
            Countrybox.Items.AddRange(new object[] { "South Korea", "Thailand", "Hawaii", "Hong Kong", "Canada", "Japan" });
            Countrybox.Location = new Point(337, 196);
            Countrybox.Name = "Countrybox";
            Countrybox.Size = new Size(229, 23);
            Countrybox.TabIndex = 4;
            Countrybox.SelectedIndexChanged += Countrybox_SelectedIndexChanged;
            // 
            // ShowBtn
            // 
            ShowBtn.Location = new Point(559, 133);
            ShowBtn.Name = "ShowBtn";
            ShowBtn.Size = new Size(87, 40);
            ShowBtn.TabIndex = 5;
            ShowBtn.Text = "Show";
            ShowBtn.UseVisualStyleBackColor = true;
            ShowBtn.Click += ShowBtn_Click;
            // 
            // NumberBox
            // 
            NumberBox.Location = new Point(327, 133);
            NumberBox.Name = "NumberBox";
            NumberBox.Size = new Size(226, 23);
            NumberBox.TabIndex = 6;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(337, 178);
            label1.Name = "label1";
            label1.Size = new Size(262, 15);
            label1.TabIndex = 7;
            label1.Text = "SELECT COUNTRY TO DISPLAY AT THE LSIT BOX";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(209, 133);
            label2.Name = "label2";
            label2.Size = new Size(81, 15);
            label2.TabIndex = 8;
            label2.Text = "Enter Number";
            // 
            // Form13
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(964, 571);
            Controls.Add(label2);
            Controls.Add(label1);
            Controls.Add(NumberBox);
            Controls.Add(ShowBtn);
            Controls.Add(Countrybox);
            Controls.Add(Displaylistbox);
            Name = "Form13";
            Text = "Form13";
            Load += Form13_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private ListBox Displaylistbox;
        private ComboBox Countrybox;
        private Button ShowBtn;
        private TextBox NumberBox;
        private Label label1;
        private Label label2;
    }
}