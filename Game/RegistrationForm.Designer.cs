namespace Game
{
    partial class RegistrationForm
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
            this.nicknameTextBox = new System.Windows.Forms.TextBox();
            this.nicknameLabel = new System.Windows.Forms.Label();
            this.finishButton = new System.Windows.Forms.Button();
            this.addButton = new System.Windows.Forms.Button();
            this.SuspendLayout();
            this.nicknameTextBox.Location = new System.Drawing.Point(206, 105);
            this.nicknameTextBox.Name = "nicknameTextBox";
            this.nicknameTextBox.Size = new System.Drawing.Size(370, 20);
            this.nicknameTextBox.TabIndex = 0;
            this.nicknameLabel.AutoSize = true;
            this.nicknameLabel.Location = new System.Drawing.Point(372, 57);
            this.nicknameLabel.Name = "nicknameLabel";
            this.nicknameLabel.Size = new System.Drawing.Size(49, 13);
            this.nicknameLabel.TabIndex = 1;
            this.nicknameLabel.Text = "Ваш ник";
            this.finishButton.Location = new System.Drawing.Point(206, 143);
            this.finishButton.Name = "finishButton";
            this.finishButton.Size = new System.Drawing.Size(189, 53);
            this.finishButton.TabIndex = 2;
            this.finishButton.Text = "Закончить";
            this.finishButton.UseVisualStyleBackColor = true;
            this.finishButton.Click += new System.EventHandler(this.finishButton_Click);
            this.addButton.Location = new System.Drawing.Point(393, 143);
            this.addButton.Name = "addButton";
            this.addButton.Size = new System.Drawing.Size(183, 53);
            this.addButton.TabIndex = 3;
            this.addButton.Text = "Далее";
            this.addButton.UseVisualStyleBackColor = true;
            this.addButton.Click += new System.EventHandler(this.addButton_Click);
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.PeachPuff;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.addButton);
            this.Controls.Add(this.finishButton);
            this.Controls.Add(this.nicknameLabel);
            this.Controls.Add(this.nicknameTextBox);
            this.Name = "RegistrationForm";
            this.Text = "Регистрация";
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        private System.Windows.Forms.TextBox nicknameTextBox;
        private System.Windows.Forms.Label nicknameLabel;
        private System.Windows.Forms.Button finishButton;
        private System.Windows.Forms.Button addButton;
    }
}
