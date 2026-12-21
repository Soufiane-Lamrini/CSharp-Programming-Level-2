namespace Pool_Club_Project_Idea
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Form1));
            this.ctrlTable4 = new Pool_Club_Project_Idea.ctrlTable();
            this.ctrlTable5 = new Pool_Club_Project_Idea.ctrlTable();
            this.ctrlTable6 = new Pool_Club_Project_Idea.ctrlTable();
            this.ctrlTable3 = new Pool_Club_Project_Idea.ctrlTable();
            this.ctrlTable2 = new Pool_Club_Project_Idea.ctrlTable();
            this.ctrlTable1 = new Pool_Club_Project_Idea.ctrlTable();
            this.SuspendLayout();
            // 
            // ctrlTable4
            // 
            this.ctrlTable4.BackgroundImage = ((System.Drawing.Image)(resources.GetObject("ctrlTable4.BackgroundImage")));
            this.ctrlTable4.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.ctrlTable4.Location = new System.Drawing.Point(821, 387);
            this.ctrlTable4.Name = "ctrlTable4";
            this.ctrlTable4.PlayerName = "Player 6";
            this.ctrlTable4.Size = new System.Drawing.Size(317, 342);
            this.ctrlTable4.TabIndex = 5;
            this.ctrlTable4.TableName = "Table 6";
            this.ctrlTable4.GameCompleted += new System.EventHandler<Pool_Club_Project_Idea.ctrlTable.TableCompletedEventArgs>(this.ctrlTable_GameCompleted);
            // 
            // ctrlTable5
            // 
            this.ctrlTable5.BackgroundImage = ((System.Drawing.Image)(resources.GetObject("ctrlTable5.BackgroundImage")));
            this.ctrlTable5.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.ctrlTable5.Location = new System.Drawing.Point(430, 387);
            this.ctrlTable5.Name = "ctrlTable5";
            this.ctrlTable5.PlayerName = "Player 5";
            this.ctrlTable5.Size = new System.Drawing.Size(317, 342);
            this.ctrlTable5.TabIndex = 4;
            this.ctrlTable5.TableName = "Table 5";
            this.ctrlTable5.GameCompleted += new System.EventHandler<Pool_Club_Project_Idea.ctrlTable.TableCompletedEventArgs>(this.ctrlTable_GameCompleted);
            // 
            // ctrlTable6
            // 
            this.ctrlTable6.BackgroundImage = ((System.Drawing.Image)(resources.GetObject("ctrlTable6.BackgroundImage")));
            this.ctrlTable6.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.ctrlTable6.Location = new System.Drawing.Point(39, 387);
            this.ctrlTable6.Name = "ctrlTable6";
            this.ctrlTable6.PlayerName = "Player 4";
            this.ctrlTable6.Size = new System.Drawing.Size(317, 342);
            this.ctrlTable6.TabIndex = 3;
            this.ctrlTable6.TableName = "Table 4";
            this.ctrlTable6.GameCompleted += new System.EventHandler<Pool_Club_Project_Idea.ctrlTable.TableCompletedEventArgs>(this.ctrlTable_GameCompleted);
            // 
            // ctrlTable3
            // 
            this.ctrlTable3.BackgroundImage = ((System.Drawing.Image)(resources.GetObject("ctrlTable3.BackgroundImage")));
            this.ctrlTable3.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.ctrlTable3.Location = new System.Drawing.Point(821, 12);
            this.ctrlTable3.Name = "ctrlTable3";
            this.ctrlTable3.PlayerName = "Player 3";
            this.ctrlTable3.Size = new System.Drawing.Size(317, 342);
            this.ctrlTable3.TabIndex = 2;
            this.ctrlTable3.TableName = "Table 3";
            this.ctrlTable3.GameCompleted += new System.EventHandler<Pool_Club_Project_Idea.ctrlTable.TableCompletedEventArgs>(this.ctrlTable_GameCompleted);
            // 
            // ctrlTable2
            // 
            this.ctrlTable2.BackgroundImage = ((System.Drawing.Image)(resources.GetObject("ctrlTable2.BackgroundImage")));
            this.ctrlTable2.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.ctrlTable2.Location = new System.Drawing.Point(430, 12);
            this.ctrlTable2.Name = "ctrlTable2";
            this.ctrlTable2.PlayerName = "Player 2";
            this.ctrlTable2.Size = new System.Drawing.Size(317, 342);
            this.ctrlTable2.TabIndex = 1;
            this.ctrlTable2.TableName = "Table 2";
            this.ctrlTable2.GameCompleted += new System.EventHandler<Pool_Club_Project_Idea.ctrlTable.TableCompletedEventArgs>(this.ctrlTable_GameCompleted);
            // 
            // ctrlTable1
            // 
            this.ctrlTable1.BackgroundImage = ((System.Drawing.Image)(resources.GetObject("ctrlTable1.BackgroundImage")));
            this.ctrlTable1.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.ctrlTable1.Location = new System.Drawing.Point(39, 12);
            this.ctrlTable1.Name = "ctrlTable1";
            this.ctrlTable1.PlayerName = "Player 1";
            this.ctrlTable1.Size = new System.Drawing.Size(317, 342);
            this.ctrlTable1.TabIndex = 0;
            this.ctrlTable1.TableName = "Table 1";
            this.ctrlTable1.GameCompleted += new System.EventHandler<Pool_Club_Project_Idea.ctrlTable.TableCompletedEventArgs>(this.ctrlTable_GameCompleted);
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackgroundImage = global::Pool_Club_Project_Idea.Properties.Resources.Pool_club_background_image_request_a41c5dbe_2K;
            this.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.ClientSize = new System.Drawing.Size(1175, 741);
            this.Controls.Add(this.ctrlTable4);
            this.Controls.Add(this.ctrlTable5);
            this.Controls.Add(this.ctrlTable6);
            this.Controls.Add(this.ctrlTable3);
            this.Controls.Add(this.ctrlTable2);
            this.Controls.Add(this.ctrlTable1);
            this.Name = "Form1";
            this.Text = "Form1";
            this.ResumeLayout(false);

        }

        #endregion

        private ctrlTable ctrlTable1;
        private ctrlTable ctrlTable2;
        private ctrlTable ctrlTable3;
        private ctrlTable ctrlTable4;
        private ctrlTable ctrlTable5;
        private ctrlTable ctrlTable6;
    }
}

