namespace UserControle
{
    partial class Form2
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
            this.ctrlCalculatrice1 = new UserControle.ctrlCalculatrice();
            this.SuspendLayout();
            // 
            // ctrlCalculatrice1
            // 
            this.ctrlCalculatrice1.Location = new System.Drawing.Point(233, 40);
            this.ctrlCalculatrice1.Name = "ctrlCalculatrice1";
            this.ctrlCalculatrice1.Size = new System.Drawing.Size(326, 366);
            this.ctrlCalculatrice1.TabIndex = 0;
            this.ctrlCalculatrice1.OnCalculationComplete += new System.Action<int>(this.ctrlCalculatrice1_OnCalculationComplete);
            // 
            // Form2
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.ctrlCalculatrice1);
            this.Name = "Form2";
            this.Text = "Form2";
            this.ResumeLayout(false);

        }

        #endregion

        private ctrlCalculatrice ctrlCalculatrice1;
    }
}