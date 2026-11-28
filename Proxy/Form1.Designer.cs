namespace Proxy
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
            lblLog = new System.Windows.Forms.Label();
            lblQuestion = new System.Windows.Forms.Label();
            comboBox1 = new ComboBox();
            button1 = new Button();
            button2 = new Button();
            textBox1 = new TextBox();
            label1 = new Label();
            listBox1 = new ListBox();
            SuspendLayout();
            // 
            // comboBox1
            // 
            comboBox1.FormattingEnabled = true;
            comboBox1.Location = new System.Drawing.Point(20, 36);
            comboBox1.Name = "comboBox1";
            comboBox1.Size = new System.Drawing.Size(300, 23);
            comboBox1.TabIndex = 0;
            // 
            // button1
            // 
            button1.Location = new System.Drawing.Point(330, 33);
            button1.Name = "button1";
            button1.Size = new System.Drawing.Size(170, 30);
            button1.TabIndex = 1;
            button1.Text = "Отримати відповідь";
            button1.UseVisualStyleBackColor = true;
            button1.Click += button1_Click;
            // 
            // button2
            // 
            button2.Location = new System.Drawing.Point(510, 33);
            button2.Name = "button2";
            button2.Size = new System.Drawing.Size(230, 30);
            button2.TabIndex = 2;
            button2.Text = "Показати список питань";
            button2.UseVisualStyleBackColor = true;
            button2.Click += button2_Click;
            // 
            // textBox1
            // 
            textBox1.Location = new System.Drawing.Point(20, 104);
            textBox1.Multiline = true;
            textBox1.Name = "textBox1";
            textBox1.BackColor = System.Drawing.Color.White;
            textBox1.ReadOnly = true;
            textBox1.Size = new System.Drawing.Size(420, 280);
            textBox1.TabIndex = 3;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new System.Drawing.Point(20, 82);
            label1.Name = "label1";
            label1.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            label1.Size = new Size(57, 15);
            label1.TabIndex = 4;
            label1.Text = "Джерело";
            // 
            // listBox1
            // 
            listBox1.FormattingEnabled = true;
            listBox1.ItemHeight = 15;
            listBox1.Location = new System.Drawing.Point(460, 104);
            listBox1.Name = "listBox1";
            listBox1.Size = new System.Drawing.Size(280, 280);
            listBox1.TabIndex = 5;
            // 
            // lblQuestion
            // 
            lblQuestion.AutoSize = true;
            lblQuestion.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            lblQuestion.Location = new System.Drawing.Point(20, 14);
            lblQuestion.Name = "lblQuestion";
            lblQuestion.Text = "Питання";
            // 
            // lblLog
            // 
            lblLog.AutoSize = true;
            lblLog.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            lblLog.Location = new System.Drawing.Point(460, 82);
            lblLog.Name = "lblLog";
            lblLog.Text = "Журнал проксі";
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new System.Drawing.Size(760, 404);
            Controls.Add(lblLog);
            Controls.Add(lblQuestion);
            Controls.Add(listBox1);
            Controls.Add(label1);
            Controls.Add(textBox1);
            Controls.Add(button2);
            Controls.Add(button1);
            Controls.Add(comboBox1);
            Name = "Form1";
            Text = "Банківська консультація";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion
        private System.Windows.Forms.Label lblLog;
        private System.Windows.Forms.Label lblQuestion;

        private ComboBox comboBox1;
        private Button button1;
        private Button button2;
        private TextBox textBox1;
        private Label label1;
        private ListBox listBox1;
    }
}
