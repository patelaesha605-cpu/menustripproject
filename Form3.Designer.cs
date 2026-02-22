namespace menustripproject
{
    partial class Form3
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
            menuStrip1 = new MenuStrip();
            informationToolStripMenuItem = new ToolStripMenuItem();
            loginPageToolStripMenuItem = new ToolStripMenuItem();
            registerPageToolStripMenuItem = new ToolStripMenuItem();
            menuStrip1.SuspendLayout();
            SuspendLayout();
            // 
            // menuStrip1
            // 
            menuStrip1.ImageScalingSize = new Size(20, 20);
            menuStrip1.Items.AddRange(new ToolStripItem[] { informationToolStripMenuItem });
            menuStrip1.Location = new Point(0, 0);
            menuStrip1.Name = "menuStrip1";
            menuStrip1.Size = new Size(800, 28);
            menuStrip1.TabIndex = 0;
            menuStrip1.Text = "menuStrip1";
            // 
            // informationToolStripMenuItem
            // 
            informationToolStripMenuItem.DropDownItems.AddRange(new ToolStripItem[] { loginPageToolStripMenuItem, registerPageToolStripMenuItem });
            informationToolStripMenuItem.Name = "informationToolStripMenuItem";
            informationToolStripMenuItem.Size = new Size(101, 24);
            informationToolStripMenuItem.Text = "Information";
            // 
            // loginPageToolStripMenuItem
            // 
            loginPageToolStripMenuItem.Name = "loginPageToolStripMenuItem";
            loginPageToolStripMenuItem.Size = new Size(224, 26);
            loginPageToolStripMenuItem.Text = "Login Page";
            loginPageToolStripMenuItem.Click += loginPageToolStripMenuItem_Click;
            // 
            // registerPageToolStripMenuItem
            // 
            registerPageToolStripMenuItem.Name = "registerPageToolStripMenuItem";
            registerPageToolStripMenuItem.Size = new Size(224, 26);
            registerPageToolStripMenuItem.Text = "Register Page";
            registerPageToolStripMenuItem.Click += registerPageToolStripMenuItem_Click;
            // 
            // Form3
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(menuStrip1);
            IsMdiContainer = true;
            MainMenuStrip = menuStrip1;
            Name = "Form3";
            Text = "Form3";
            WindowState = FormWindowState.Maximized;
            menuStrip1.ResumeLayout(false);
            menuStrip1.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private MenuStrip menuStrip1;
        private ToolStripMenuItem informationToolStripMenuItem;
        private ToolStripMenuItem loginPageToolStripMenuItem;
        private ToolStripMenuItem registerPageToolStripMenuItem;
    }
}