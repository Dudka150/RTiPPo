namespace Game
{
    partial class LeaderForm
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.playersListBox = new System.Windows.Forms.ListBox();
            this.leaderListBox = new System.Windows.Forms.ListBox();
            this.continueButton = new System.Windows.Forms.Button();
            this.playersLabel = new System.Windows.Forms.Label();
            this.leaderLabel = new System.Windows.Forms.Label();
            this.SuspendLayout();
            this.playersListBox.FormattingEnabled = true;
            this.playersListBox.Location = new System.Drawing.Point(58, 67);
            this.playersListBox.Name = "playersListBox";
            this.playersListBox.Size = new System.Drawing.Size(120, 95);
            this.playersListBox.TabIndex = 0;
            this.leaderListBox.FormattingEnabled = true;
            this.leaderListBox.Location = new System.Drawing.Point(241, 67);
            this.leaderListBox.Margin = new System.Windows.Forms.Padding(2);
            this.leaderListBox.Name = "leaderListBox";
            this.leaderListBox.Size = new System.Drawing.Size(120, 95);
            this.leaderListBox.TabIndex = 1;
            this.continueButton.Location = new System.Drawing.Point(168, 302);
            this.continueButton.Name = "continueButton";
            this.continueButton.Size = new System.Drawing.Size(75, 23);
            this.continueButton.TabIndex = 2;
            this.continueButton.Text = "Хорошо";
            this.continueButton.UseVisualStyleBackColor = true;
            this.continueButton.Click += new System.EventHandler(this.continueButton_Click);
            this.playersLabel.AutoSize = true;
            this.playersLabel.Location = new System.Drawing.Point(55, 51);
            this.playersLabel.Name = "playersLabel";
            this.playersLabel.Size = new System.Drawing.Size(64, 13);
            this.playersLabel.TabIndex = 3;
            this.playersLabel.Text = "Все игроки";
            this.leaderLabel.AutoSize = true;
            this.leaderLabel.Location = new System.Drawing.Point(238, 51);
            this.leaderLabel.Name = "leaderLabel";
            this.leaderLabel.Size = new System.Drawing.Size(52, 13);
            this.leaderLabel.TabIndex = 4;
            this.leaderLabel.Text = "Ведущий";
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.PeachPuff;
            this.ClientSize = new System.Drawing.Size(416, 450);
            this.Controls.Add(this.leaderLabel);
            this.Controls.Add(this.playersLabel);
            this.Controls.Add(this.continueButton);
            this.Controls.Add(this.leaderListBox);
            this.Controls.Add(this.playersListBox);
            this.Name = "LeaderForm";
            this.Text = "Определение ведущего";
            this.Load += new System.EventHandler(this.LeaderForm_Load);
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        private System.Windows.Forms.ListBox playersListBox;
        private System.Windows.Forms.ListBox leaderListBox;
        private System.Windows.Forms.Button continueButton;
        private System.Windows.Forms.Label playersLabel;
        private System.Windows.Forms.Label leaderLabel;
    }
}
