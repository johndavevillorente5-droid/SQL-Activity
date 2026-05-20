namespace Villorente_OOPCPE201
{
    partial class Form14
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
            components = new System.ComponentModel.Container();
            menuStrip1 = new MenuStrip();
            pRELIMToolStripMenuItem = new ToolStripMenuItem();
            mIDTERMToolStripMenuItem = new ToolStripMenuItem();
            wINDOWToolStripMenuItem = new ToolStripMenuItem();
            toolStrip1 = new ToolStrip();
            toolStripLabel1 = new ToolStripLabel();
            contextMenuStrip1 = new ContextMenuStrip(components);
            lESSONToolStripMenuItem = new ToolStripMenuItem();
            menuStrip1.SuspendLayout();
            toolStrip1.SuspendLayout();
            contextMenuStrip1.SuspendLayout();
            SuspendLayout();
            // 
            // menuStrip1
            // 
            menuStrip1.Items.AddRange(new ToolStripItem[] { pRELIMToolStripMenuItem, mIDTERMToolStripMenuItem, wINDOWToolStripMenuItem });
            menuStrip1.Location = new Point(0, 0);
            menuStrip1.Name = "menuStrip1";
            menuStrip1.Size = new Size(1380, 24);
            menuStrip1.TabIndex = 0;
            menuStrip1.Text = "menuStrip1";
            menuStrip1.ItemClicked += menuStrip1_ItemClicked;
            // 
            // pRELIMToolStripMenuItem
            // 
            pRELIMToolStripMenuItem.Name = "pRELIMToolStripMenuItem";
            pRELIMToolStripMenuItem.Size = new Size(59, 20);
            pRELIMToolStripMenuItem.Text = "PRELIM";
            pRELIMToolStripMenuItem.Click += pRELIMToolStripMenuItem_Click;
            // 
            // mIDTERMToolStripMenuItem
            // 
            mIDTERMToolStripMenuItem.Name = "mIDTERMToolStripMenuItem";
            mIDTERMToolStripMenuItem.Size = new Size(71, 20);
            mIDTERMToolStripMenuItem.Text = "MIDTERM";
            // 
            // wINDOWToolStripMenuItem
            // 
            wINDOWToolStripMenuItem.Name = "wINDOWToolStripMenuItem";
            wINDOWToolStripMenuItem.Size = new Size(70, 20);
            wINDOWToolStripMenuItem.Text = "WINDOW";
            // 
            // toolStrip1
            // 
            toolStrip1.Items.AddRange(new ToolStripItem[] { toolStripLabel1 });
            toolStrip1.Location = new Point(0, 24);
            toolStrip1.Name = "toolStrip1";
            toolStrip1.Size = new Size(1380, 25);
            toolStrip1.TabIndex = 1;
            toolStrip1.Text = "toolStrip1";
            // 
            // toolStripLabel1
            // 
            toolStripLabel1.Name = "toolStripLabel1";
            toolStripLabel1.Size = new Size(86, 22);
            toolStripLabel1.Text = "toolStripLabel1";
            // 
            // contextMenuStrip1
            // 
            contextMenuStrip1.Items.AddRange(new ToolStripItem[] { lESSONToolStripMenuItem });
            contextMenuStrip1.Name = "contextMenuStrip1";
            contextMenuStrip1.Size = new Size(117, 26);
            // 
            // lESSONToolStripMenuItem
            // 
            lESSONToolStripMenuItem.Name = "lESSONToolStripMenuItem";
            lESSONToolStripMenuItem.Size = new Size(116, 22);
            lESSONToolStripMenuItem.Text = "LESSON";
            // 
            // Form14
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1380, 634);
            Controls.Add(toolStrip1);
            Controls.Add(menuStrip1);
            MainMenuStrip = menuStrip1;
            Name = "Form14";
            Text = "Form14";
            menuStrip1.ResumeLayout(false);
            menuStrip1.PerformLayout();
            toolStrip1.ResumeLayout(false);
            toolStrip1.PerformLayout();
            contextMenuStrip1.ResumeLayout(false);
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private MenuStrip menuStrip1;
        private ToolStripMenuItem pRELIMToolStripMenuItem;
        private ToolStripMenuItem mIDTERMToolStripMenuItem;
        private ToolStrip toolStrip1;
        private ToolStripLabel toolStripLabel1;
        private ContextMenuStrip contextMenuStrip1;
        private ToolStripMenuItem lESSONToolStripMenuItem;
        private ToolStripMenuItem wINDOWToolStripMenuItem;
    }
}