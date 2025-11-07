namespace STIvotingSystem
{
    partial class addEvent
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
            label1 = new Label();
            label2 = new Label();
            eventTxt = new TextBox();
            button1 = new Button();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 14.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label1.ForeColor = SystemColors.ControlLightLight;
            label1.Location = new Point(12, 9);
            label1.Name = "label1";
            label1.Size = new Size(97, 25);
            label1.TabIndex = 0;
            label1.Text = "Add Event";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI", 14.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label2.ForeColor = SystemColors.ControlLightLight;
            label2.Location = new Point(32, 54);
            label2.Name = "label2";
            label2.Size = new Size(117, 25);
            label2.TabIndex = 1;
            label2.Text = "Event Name:";
            // 
            // eventTxt
            // 
            eventTxt.Location = new Point(155, 58);
            eventTxt.Name = "eventTxt";
            eventTxt.Size = new Size(237, 23);
            eventTxt.TabIndex = 2;
            // 
            // button1
            // 
            button1.Location = new Point(361, 103);
            button1.Name = "button1";
            button1.Size = new Size(47, 23);
            button1.TabIndex = 3;
            button1.Text = "s";
            button1.UseVisualStyleBackColor = true;
            button1.Click += button1_Click;
            // 
            // addEvent
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(90, 113, 130);
            ClientSize = new Size(431, 138);
            Controls.Add(button1);
            Controls.Add(eventTxt);
            Controls.Add(label2);
            Controls.Add(label1);
            Name = "addEvent";
            Text = "addEvent";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private Label label2;
        private TextBox eventTxt;
        private Button button1;
    }
}