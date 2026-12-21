namespace Traffic_Light_Project
{
    partial class Form1
    {
        /// <summary>
        /// Variable nécessaire au concepteur.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Nettoyage des ressources utilisées.
        /// </summary>
        /// <param name="disposing">true si les ressources managées doivent être supprimées ; sinon, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Code généré par le Concepteur Windows Form

        /// <summary>
        /// Méthode requise pour la prise en charge du concepteur - ne modifiez pas
        /// le contenu de cette méthode avec l'éditeur de code.
        /// </summary>
        private void InitializeComponent()
        {
            this.lsLogFeu = new System.Windows.Forms.ListBox();
            this.chkLogScreen = new System.Windows.Forms.CheckBox();
            this.chkFile = new System.Windows.Forms.CheckBox();
            this.Feu2 = new Traffic_Light_Project.ctrlTrafficLight();
            this.Feu1 = new Traffic_Light_Project.ctrlTrafficLight();
            this.SuspendLayout();
            // 
            // lsLogFeu
            // 
            this.lsLogFeu.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lsLogFeu.FormattingEnabled = true;
            this.lsLogFeu.ItemHeight = 20;
            this.lsLogFeu.Location = new System.Drawing.Point(64, 252);
            this.lsLogFeu.Name = "lsLogFeu";
            this.lsLogFeu.SelectionMode = System.Windows.Forms.SelectionMode.MultiSimple;
            this.lsLogFeu.Size = new System.Drawing.Size(688, 224);
            this.lsLogFeu.TabIndex = 2;
            // 
            // chkLogScreen
            // 
            this.chkLogScreen.AutoSize = true;
            this.chkLogScreen.Checked = true;
            this.chkLogScreen.CheckState = System.Windows.Forms.CheckState.Checked;
            this.chkLogScreen.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.chkLogScreen.Location = new System.Drawing.Point(298, 22);
            this.chkLogScreen.Name = "chkLogScreen";
            this.chkLogScreen.Size = new System.Drawing.Size(95, 26);
            this.chkLogScreen.TabIndex = 3;
            this.chkLogScreen.Text = "Screen";
            this.chkLogScreen.UseVisualStyleBackColor = true;
            this.chkLogScreen.CheckedChanged += new System.EventHandler(this.chkLog_CheckedChanged);
            // 
            // chkFile
            // 
            this.chkFile.AutoSize = true;
            this.chkFile.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.chkFile.Location = new System.Drawing.Point(298, 69);
            this.chkFile.Name = "chkFile";
            this.chkFile.Size = new System.Drawing.Size(93, 26);
            this.chkFile.TabIndex = 4;
            this.chkFile.Text = "Fichier";
            this.chkFile.UseVisualStyleBackColor = true;
            this.chkFile.CheckedChanged += new System.EventHandler(this.chkFile_CheckedChanged);
            // 
            // Feu2
            // 
            this.Feu2.AutoChange = false;
            this.Feu2.BackColor = System.Drawing.Color.White;
            this.Feu2.CurrentLight = Traffic_Light_Project.ctrlTrafficLight.enCurrentLight.RedLight;
            this.Feu2.GreenTime = 10;
            this.Feu2.Location = new System.Drawing.Point(599, 12);
            this.Feu2.Name = "Feu2";
            this.Feu2.OrangeTime = 3;
            this.Feu2.RedTime = 10;
            this.Feu2.Size = new System.Drawing.Size(106, 194);
            this.Feu2.TabIndex = 1;
            this.Feu2.RedLightOn += new System.EventHandler<Traffic_Light_Project.ctrlTrafficLight.TrafficLightEventArgs>(this._LogLightInfo);
            this.Feu2.OrangeLightOn += new System.EventHandler<Traffic_Light_Project.ctrlTrafficLight.TrafficLightEventArgs>(this._LogLightInfo);
            this.Feu2.GreenLightOn += new System.EventHandler<Traffic_Light_Project.ctrlTrafficLight.TrafficLightEventArgs>(this._LogLightInfo);
            // 
            // Feu1
            // 
            this.Feu1.AutoChange = true;
            this.Feu1.BackColor = System.Drawing.Color.White;
            this.Feu1.CurrentLight = Traffic_Light_Project.ctrlTrafficLight.enCurrentLight.GreenLight;
            this.Feu1.GreenTime = 10;
            this.Feu1.Location = new System.Drawing.Point(64, 12);
            this.Feu1.Name = "Feu1";
            this.Feu1.OrangeTime = 3;
            this.Feu1.RedTime = 10;
            this.Feu1.Size = new System.Drawing.Size(110, 203);
            this.Feu1.TabIndex = 0;
            this.Feu1.RedLightOn += new System.EventHandler<Traffic_Light_Project.ctrlTrafficLight.TrafficLightEventArgs>(this._LogLightInfo);
            this.Feu1.OrangeLightOn += new System.EventHandler<Traffic_Light_Project.ctrlTrafficLight.TrafficLightEventArgs>(this._LogLightInfo);
            this.Feu1.GreenLightOn += new System.EventHandler<Traffic_Light_Project.ctrlTrafficLight.TrafficLightEventArgs>(this._LogLightInfo);
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.White;
            this.ClientSize = new System.Drawing.Size(800, 515);
            this.Controls.Add(this.chkLogScreen);
            this.Controls.Add(this.chkFile);
            this.Controls.Add(this.lsLogFeu);
            this.Controls.Add(this.Feu2);
            this.Controls.Add(this.Feu1);
            this.Name = "Form1";
            this.Text = "Form1";
            this.Load += new System.EventHandler(this.Form1_Load);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private ctrlTrafficLight Feu1;
        private ctrlTrafficLight Feu2;
        private System.Windows.Forms.ListBox lsLogFeu;
        private System.Windows.Forms.CheckBox chkLogScreen;
        private System.Windows.Forms.CheckBox chkFile;
    }
}

