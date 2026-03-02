namespace MARQUEZ_IT201NS_Lesson4Activity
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
            this.priDisplayListbox = new System.Windows.Forms.ListBox();
            this.SuspendLayout();
            // 
            // priDisplayListbox
            // 
            this.priDisplayListbox.FormattingEnabled = true;
            this.priDisplayListbox.Location = new System.Drawing.Point(12, 12);
            this.priDisplayListbox.Name = "priDisplayListbox";
            this.priDisplayListbox.Size = new System.Drawing.Size(776, 433);
            this.priDisplayListbox.TabIndex = 0;
            this.priDisplayListbox.SelectedIndexChanged += new System.EventHandler(this.priDisplayListbox_SelectedIndexChanged);
            // 
            // Form3
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.priDisplayListbox);
            this.Name = "Form3";
            this.Text = "Form3";
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.ListBox priDisplayListbox;
    }
}