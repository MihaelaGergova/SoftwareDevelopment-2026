namespace Christmas_Card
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
            components = new System.ComponentModel.Container();
            start = new Button();
            stop = new Button();
            pictureBox1 = new PictureBox();
            textBox1 = new TextBox();
            timer1 = new System.Windows.Forms.Timer(components);
            pictureBox2 = new PictureBox();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox2).BeginInit();
            SuspendLayout();
            // 
            // start
            // 
            start.BackColor = Color.White;
            start.Font = new Font("Script MT Bold", 22.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            start.ForeColor = Color.Lime;
            start.Location = new Point(319, 154);
            start.Name = "start";
            start.Size = new Size(165, 58);
            start.TabIndex = 0;
            start.Text = "start";
            start.UseVisualStyleBackColor = false;
            start.Click += button1_Click;
            // 
            // stop
            // 
            stop.Font = new Font("Script MT Bold", 22.2F, FontStyle.Bold | FontStyle.Italic, GraphicsUnit.Point, 0);
            stop.ForeColor = Color.Red;
            stop.Location = new Point(319, 301);
            stop.Name = "stop";
            stop.Size = new Size(165, 58);
            stop.TabIndex = 1;
            stop.Text = "stop";
            stop.UseVisualStyleBackColor = true;
            stop.Click += stop_Click;
            // 
            // pictureBox1
            // 
            pictureBox1.BackColor = Color.Transparent;
            pictureBox1.BackgroundImage = Properties.Resources.images__1_;
            pictureBox1.BackgroundImageLayout = ImageLayout.Stretch;
            pictureBox1.Location = new Point(-2, -2);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(298, 453);
            pictureBox1.TabIndex = 2;
            pictureBox1.TabStop = false;
            pictureBox1.Click += pictureBox1_Click;
            // 
            // textBox1
            // 
            textBox1.BackColor = Color.Pink;
            textBox1.BorderStyle = BorderStyle.None;
            textBox1.Font = new Font("Vladimir Script", 36F, FontStyle.Bold, GraphicsUnit.Point, 0);
            textBox1.ForeColor = Color.LightSteelBlue;
            textBox1.Location = new Point(328, 12);
            textBox1.Name = "textBox1";
            textBox1.Size = new Size(391, 73);
            textBox1.TabIndex = 5;
            textBox1.Text = "Merry Christmas!";
            // 
            // timer1
            // 
            timer1.Interval = 30;
            timer1.Tick += timer1_Tick;
            // 
            // pictureBox2
            // 
            pictureBox2.BackgroundImage = Properties.Resources._6f02a54f1be758bf4cd54fe062cb563e;
            pictureBox2.BackgroundImageLayout = ImageLayout.Stretch;
            pictureBox2.Location = new Point(535, 154);
            pictureBox2.Name = "pictureBox2";
            pictureBox2.Size = new Size(262, 297);
            pictureBox2.TabIndex = 6;
            pictureBox2.TabStop = false;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.Pink;
            ClientSize = new Size(800, 450);
            Controls.Add(pictureBox2);
            Controls.Add(textBox1);
            Controls.Add(pictureBox1);
            Controls.Add(stop);
            Controls.Add(start);
            Name = "Form1";
            Text = "Form1";
            Load += Form1_Load;
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox2).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Button start;
        private Button stop;
        private PictureBox pictureBox1;
        private TextBox textBox1;
        private System.Windows.Forms.Timer timer1;
        private PictureBox pictureBox2;
    }
}
