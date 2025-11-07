namespace STIvotingSystem
{
    partial class addSomeone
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
            button1 = new Button();
            nameTxt = new TextBox();
            label2 = new Label();
            label1 = new Label();
            label3 = new Label();
            partyTxt = new TextBox();
            label4 = new Label();
            submitBtn = new Button();
            pictureDisplay = new PictureBox();
            ((System.ComponentModel.ISupportInitialize)pictureDisplay).BeginInit();
            SuspendLayout();
            // 
            // button1
            // 
            button1.Location = new Point(447, 306);
            button1.Name = "button1";
            button1.Size = new Size(47, 23);
            button1.TabIndex = 7;
            button1.Text = "Done";
            button1.UseVisualStyleBackColor = true;
            button1.Click += button1_Click;
            // 
            // nameTxt
            // 
            nameTxt.Location = new Point(89, 58);
            nameTxt.Name = "nameTxt";
            nameTxt.Size = new Size(237, 23);
            nameTxt.TabIndex = 6;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI", 14.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label2.ForeColor = SystemColors.ControlLightLight;
            label2.Location = new Point(17, 54);
            label2.Name = "label2";
            label2.Size = new Size(66, 25);
            label2.TabIndex = 5;
            label2.Text = "Name:";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 14.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label1.ForeColor = SystemColors.ControlLightLight;
            label1.Location = new Point(17, 11);
            label1.Name = "label1";
            label1.Size = new Size(97, 25);
            label1.TabIndex = 4;
            label1.Text = "Add Event";
            label1.Click += label1_Click;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Segoe UI", 14.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label3.ForeColor = SystemColors.ControlLightLight;
            label3.Location = new Point(17, 101);
            label3.Name = "label3";
            label3.Size = new Size(58, 25);
            label3.TabIndex = 8;
            label3.Text = "Party:";
            // 
            // partyTxt
            // 
            partyTxt.Location = new Point(89, 106);
            partyTxt.Name = "partyTxt";
            partyTxt.Size = new Size(237, 23);
            partyTxt.TabIndex = 9;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Font = new Font("Segoe UI", 14.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label4.ForeColor = SystemColors.ControlLightLight;
            label4.Location = new Point(17, 152);
            label4.Name = "label4";
            label4.Size = new Size(66, 25);
            label4.TabIndex = 10;
            label4.Text = "Photo:";
            // 
            // submitBtn
            // 
            submitBtn.Location = new Point(105, 156);
            submitBtn.Name = "submitBtn";
            submitBtn.Size = new Size(55, 23);
            submitBtn.TabIndex = 11;
            submitBtn.Text = "Submit:";
            submitBtn.UseVisualStyleBackColor = true;
            submitBtn.Click += submitBtn_Click;
            // 
            // pictureDisplay
            // 
            pictureDisplay.BackgroundImageLayout = ImageLayout.Zoom;
            pictureDisplay.Location = new Point(340, 54);
            pictureDisplay.Name = "pictureDisplay";
            pictureDisplay.Size = new Size(172, 231);
            pictureDisplay.SizeMode = PictureBoxSizeMode.StretchImage;
            pictureDisplay.TabIndex = 12;
            pictureDisplay.TabStop = false;
            // 
            // addSomeone
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(90, 113, 130);
            ClientSize = new Size(524, 350);
            Controls.Add(pictureDisplay);
            Controls.Add(submitBtn);
            Controls.Add(label4);
            Controls.Add(partyTxt);
            Controls.Add(label3);
            Controls.Add(button1);
            Controls.Add(nameTxt);
            Controls.Add(label2);
            Controls.Add(label1);
            Name = "addSomeone";
            Text = "addSomeone";
            ((System.ComponentModel.ISupportInitialize)pictureDisplay).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Button button1;
        private TextBox nameTxt;
        private Label label2;
        private Label label1;
        private Label label3;
        private TextBox partyTxt;
        private Label label4;
        private Button submitBtn;
        private PictureBox pictureDisplay;
    }
}