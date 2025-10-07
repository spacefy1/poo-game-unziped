namespace MatchingGame
{
    partial class Final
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
            textBox1 = new TextBox();
            button1 = new Button();
            button2 = new Button();
            SuspendLayout();
            // 
            // textBox1
            // 
            textBox1.BackColor = SystemColors.Window;
            textBox1.Font = new Font("Yu Gothic UI", 33.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            textBox1.Location = new Point(1, 1);
            textBox1.Name = "textBox1";
            textBox1.Size = new Size(797, 67);
            textBox1.TabIndex = 0;
            textBox1.Text = "PARABÉNS, VOCE TERMINOU O JOGO";
            textBox1.TextChanged += textBox1_TextChanged_1;
            // 
            // button1
            // 
            button1.Location = new Point(350, 286);
            button1.Name = "button1";
            button1.Size = new Size(102, 63);
            button1.TabIndex = 1;
            button1.Text = "Fechar";
            button1.UseVisualStyleBackColor = true;
            button1.Click += button1_Click;
            // 
            // button2
            // 
            button2.Location = new Point(350, 196);
            button2.Name = "button2";
            button2.Size = new Size(102, 41);
            button2.TabIndex = 2;
            button2.Text = "Recomeçar";
            button2.UseVisualStyleBackColor = true;
            button2.Click += button2_Click;
            // 
            // Final
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(button2);
            Controls.Add(button1);
            Controls.Add(textBox1);
            Name = "Final";
            Text = "Final";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private TextBox textBox1;
        private Button button1;
        private Button button2;
    }
}