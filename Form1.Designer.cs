namespace WinFormsApp2
{
    partial class Form1
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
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
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            L1 = new Label();
            button1 = new Button();
            B2 = new Button();
            button3 = new Button();
            SuspendLayout();
            // 
            // L1
            // 
            L1.BackColor = Color.FromArgb(255, 192, 192);
            L1.FlatStyle = FlatStyle.Flat;
            L1.Font = new Font("Segoe UI", 16F);
            L1.Location = new Point(363, 114);
            L1.Margin = new Padding(0);
            L1.Name = "L1";
            L1.Size = new Size(50, 50);
            L1.TabIndex = 0;
            L1.Text = "0";
            L1.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // button1
            // 
            button1.BackColor = Color.FromArgb(255, 255, 192);
            button1.FlatStyle = FlatStyle.Flat;
            button1.Font = new Font("Segoe UI", 16F);
            button1.Location = new Point(444, 223);
            button1.Margin = new Padding(0);
            button1.Name = "button1";
            button1.Size = new Size(94, 64);
            button1.TabIndex = 1;
            button1.Text = "+";
            button1.UseVisualStyleBackColor = false;
            button1.Click += button1_Click;
            // 
            // B2
            // 
            B2.BackColor = Color.FromArgb(192, 255, 255);
            B2.FlatStyle = FlatStyle.Flat;
            B2.Font = new Font("Segoe UI", 16F);
            B2.Location = new Point(344, 223);
            B2.Name = "B2";
            B2.Size = new Size(94, 64);
            B2.TabIndex = 2;
            B2.Text = "-";
            B2.UseVisualStyleBackColor = false;
            B2.Click += B2_Click;
            // 
            // button3
            // 
            button3.BackColor = Color.FromArgb(192, 192, 255);
            button3.FlatStyle = FlatStyle.Flat;
            button3.Font = new Font("Segoe UI", 16F);
            button3.Location = new Point(244, 223);
            button3.Margin = new Padding(0);
            button3.Name = "button3";
            button3.Size = new Size(94, 64);
            button3.TabIndex = 3;
            button3.Text = "0";
            button3.UseVisualStyleBackColor = false;
            button3.Click += button3_Click;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(button3);
            Controls.Add(B2);
            Controls.Add(button1);
            Controls.Add(L1);
            Name = "Form1";
            Text = "Form1";
            ResumeLayout(false);
        }

        #endregion

        private Label L1;
        private Button button1;
        private Button B2;
        private Button button3;
    }
}
