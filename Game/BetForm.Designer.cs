namespace Game
{
    partial class BetForm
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
            this.playerNameLabel = new System.Windows.Forms.Label();
            this.crownCheckBox = new System.Windows.Forms.CheckBox();
            this.anchorCheckBox = new System.Windows.Forms.CheckBox();
            this.diamondsCheckBox = new System.Windows.Forms.CheckBox();
            this.heartsCheckBox = new System.Windows.Forms.CheckBox();
            this.spadesCheckBox = new System.Windows.Forms.CheckBox();
            this.clubsCheckBox = new System.Windows.Forms.CheckBox();
            this.nextButton = new System.Windows.Forms.Button();
            this.clubsPictureBox = new System.Windows.Forms.PictureBox();
            this.spadesPictureBox = new System.Windows.Forms.PictureBox();
            this.heartsPictureBox = new System.Windows.Forms.PictureBox();
            this.diamondsPictureBox = new System.Windows.Forms.PictureBox();
            this.crownPictureBox = new System.Windows.Forms.PictureBox();
            this.anchorPictureBox = new System.Windows.Forms.PictureBox();
            ((System.ComponentModel.ISupportInitialize)(this.clubsPictureBox)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.spadesPictureBox)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.heartsPictureBox)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.diamondsPictureBox)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.crownPictureBox)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.anchorPictureBox)).BeginInit();
            this.SuspendLayout();
            this.playerNameLabel.AutoSize = true;
            this.playerNameLabel.Location = new System.Drawing.Point(267, 31);
            this.playerNameLabel.Name = "playerNameLabel";
            this.playerNameLabel.Size = new System.Drawing.Size(35, 13);
            this.playerNameLabel.TabIndex = 0;
            this.playerNameLabel.Text = "";
            this.crownCheckBox.AutoSize = true;
            this.crownCheckBox.Location = new System.Drawing.Point(90, 87);
            this.crownCheckBox.Name = "crownCheckBox";
            this.crownCheckBox.Size = new System.Drawing.Size(63, 17);
            this.crownCheckBox.TabIndex = 1;
            this.crownCheckBox.Text = "Корона";
            this.crownCheckBox.UseVisualStyleBackColor = true;
            this.anchorCheckBox.AutoSize = true;
            this.anchorCheckBox.Location = new System.Drawing.Point(270, 87);
            this.anchorCheckBox.Name = "anchorCheckBox";
            this.anchorCheckBox.Size = new System.Drawing.Size(58, 17);
            this.anchorCheckBox.TabIndex = 2;
            this.anchorCheckBox.Text = "Якорь";
            this.anchorCheckBox.UseVisualStyleBackColor = true;
            this.diamondsCheckBox.AutoSize = true;
            this.diamondsCheckBox.Location = new System.Drawing.Point(440, 87);
            this.diamondsCheckBox.Name = "diamondsCheckBox";
            this.diamondsCheckBox.Size = new System.Drawing.Size(58, 17);
            this.diamondsCheckBox.TabIndex = 3;
            this.diamondsCheckBox.Text = "Бубны";
            this.diamondsCheckBox.UseVisualStyleBackColor = true;
            this.heartsCheckBox.AutoSize = true;
            this.heartsCheckBox.Location = new System.Drawing.Point(90, 422);
            this.heartsCheckBox.Name = "heartsCheckBox";
            this.heartsCheckBox.Size = new System.Drawing.Size(58, 17);
            this.heartsCheckBox.TabIndex = 4;
            this.heartsCheckBox.Text = "Черви";
            this.heartsCheckBox.UseVisualStyleBackColor = true;
            this.spadesCheckBox.AutoSize = true;
            this.spadesCheckBox.Location = new System.Drawing.Point(270, 422);
            this.spadesCheckBox.Name = "spadesCheckBox";
            this.spadesCheckBox.Size = new System.Drawing.Size(52, 17);
            this.spadesCheckBox.TabIndex = 5;
            this.spadesCheckBox.Text = "Пики";
            this.spadesCheckBox.UseVisualStyleBackColor = true;
            this.clubsCheckBox.AutoSize = true;
            this.clubsCheckBox.Location = new System.Drawing.Point(440, 422);
            this.clubsCheckBox.Name = "clubsCheckBox";
            this.clubsCheckBox.Size = new System.Drawing.Size(61, 17);
            this.clubsCheckBox.TabIndex = 6;
            this.clubsCheckBox.Text = "Трефы";
            this.clubsCheckBox.UseVisualStyleBackColor = true;
            this.nextButton.Location = new System.Drawing.Point(270, 481);
            this.nextButton.Name = "nextButton";
            this.nextButton.Size = new System.Drawing.Size(75, 23);
            this.nextButton.TabIndex = 7;
            this.nextButton.Text = "Далее";
            this.nextButton.UseVisualStyleBackColor = true;
            this.nextButton.Click += new System.EventHandler(this.nextButton_Click);
            this.clubsPictureBox.Image = global::Game.Properties.Resources.clubs;
            this.clubsPictureBox.Location = new System.Drawing.Point(404, 267);
            this.clubsPictureBox.Name = "clubsPictureBox";
            this.clubsPictureBox.Size = new System.Drawing.Size(135, 133);
            this.clubsPictureBox.TabIndex = 13;
            this.clubsPictureBox.TabStop = false;
            this.spadesPictureBox.Image = global::Game.Properties.Resources.spades;
            this.spadesPictureBox.Location = new System.Drawing.Point(230, 267);
            this.spadesPictureBox.Name = "spadesPictureBox";
            this.spadesPictureBox.Size = new System.Drawing.Size(143, 133);
            this.spadesPictureBox.TabIndex = 12;
            this.spadesPictureBox.TabStop = false;
            this.heartsPictureBox.Image = global::Game.Properties.Resources.hearts;
            this.heartsPictureBox.Location = new System.Drawing.Point(52, 267);
            this.heartsPictureBox.Name = "heartsPictureBox";
            this.heartsPictureBox.Size = new System.Drawing.Size(143, 133);
            this.heartsPictureBox.TabIndex = 11;
            this.heartsPictureBox.TabStop = false;
            this.diamondsPictureBox.Image = global::Game.Properties.Resources.diamonds;
            this.diamondsPictureBox.Location = new System.Drawing.Point(404, 109);
            this.diamondsPictureBox.Name = "diamondsPictureBox";
            this.diamondsPictureBox.Size = new System.Drawing.Size(135, 134);
            this.diamondsPictureBox.TabIndex = 10;
            this.diamondsPictureBox.TabStop = false;
            this.crownPictureBox.Image = global::Game.Properties.Resources.crown;
            this.crownPictureBox.Location = new System.Drawing.Point(230, 109);
            this.crownPictureBox.Name = "crownPictureBox";
            this.crownPictureBox.Size = new System.Drawing.Size(143, 134);
            this.crownPictureBox.TabIndex = 9;
            this.crownPictureBox.TabStop = false;
            this.anchorPictureBox.BackgroundImage = global::Game.Properties.Resources.anchor;
            this.anchorPictureBox.Location = new System.Drawing.Point(52, 109);
            this.anchorPictureBox.Margin = new System.Windows.Forms.Padding(2);
            this.anchorPictureBox.Name = "anchorPictureBox";
            this.anchorPictureBox.Size = new System.Drawing.Size(143, 134);
            this.anchorPictureBox.TabIndex = 8;
            this.anchorPictureBox.TabStop = false;
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.PeachPuff;
            this.ClientSize = new System.Drawing.Size(652, 552);
            this.Controls.Add(this.clubsPictureBox);
            this.Controls.Add(this.spadesPictureBox);
            this.Controls.Add(this.heartsPictureBox);
            this.Controls.Add(this.diamondsPictureBox);
            this.Controls.Add(this.crownPictureBox);
            this.Controls.Add(this.anchorPictureBox);
            this.Controls.Add(this.nextButton);
            this.Controls.Add(this.clubsCheckBox);
            this.Controls.Add(this.spadesCheckBox);
            this.Controls.Add(this.heartsCheckBox);
            this.Controls.Add(this.diamondsCheckBox);
            this.Controls.Add(this.anchorCheckBox);
            this.Controls.Add(this.crownCheckBox);
            this.Controls.Add(this.playerNameLabel);
            this.Name = "BetForm";
            this.Text = "Ставки";
            ((System.ComponentModel.ISupportInitialize)(this.clubsPictureBox)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.spadesPictureBox)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.heartsPictureBox)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.diamondsPictureBox)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.crownPictureBox)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.anchorPictureBox)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        private System.Windows.Forms.Label playerNameLabel;
        private System.Windows.Forms.CheckBox crownCheckBox;
        private System.Windows.Forms.CheckBox anchorCheckBox;
        private System.Windows.Forms.CheckBox diamondsCheckBox;
        private System.Windows.Forms.CheckBox heartsCheckBox;
        private System.Windows.Forms.CheckBox spadesCheckBox;
        private System.Windows.Forms.CheckBox clubsCheckBox;
        private System.Windows.Forms.Button nextButton;
        private System.Windows.Forms.PictureBox anchorPictureBox;
        private System.Windows.Forms.PictureBox crownPictureBox;
        private System.Windows.Forms.PictureBox diamondsPictureBox;
        private System.Windows.Forms.PictureBox heartsPictureBox;
        private System.Windows.Forms.PictureBox spadesPictureBox;
        private System.Windows.Forms.PictureBox clubsPictureBox;
    }
}
