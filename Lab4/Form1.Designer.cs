namespace Lab4
{
    partial class MainWindow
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
            loadimage = new Button();
            pictureBox1 = new PictureBox();
            btnRotate = new Button();
            radio90 = new RadioButton();
            radio180 = new RadioButton();
            radio270 = new RadioButton();
            btnInvert = new Button();
            btnUpsideDown = new Button();
            button1 = new Button();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            SuspendLayout();
            // 
            // loadimage
            // 
            loadimage.Location = new Point(44, 350);
            loadimage.Name = "loadimage";
            loadimage.Size = new Size(108, 29);
            loadimage.TabIndex = 4;
            loadimage.Text = "Load";
            loadimage.UseVisualStyleBackColor = true;
            loadimage.Click += loadimage_Click;
            // 
            // pictureBox1
            // 
            pictureBox1.Location = new Point(256, 12);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(316, 426);
            pictureBox1.SizeMode = PictureBoxSizeMode.Zoom;
            pictureBox1.TabIndex = 8;
            pictureBox1.TabStop = false;
            pictureBox1.Click += pictureBox1_Click;
            // 
            // btnRotate
            // 
            btnRotate.Location = new Point(44, 135);
            btnRotate.Name = "btnRotate";
            btnRotate.Size = new Size(108, 29);
            btnRotate.TabIndex = 9;
            btnRotate.Text = "Rotate";
            btnRotate.UseVisualStyleBackColor = true;
            btnRotate.Click += btnRotate_Click;
            // 
            // radio90
            // 
            radio90.AutoSize = true;
            radio90.Location = new Point(44, 32);
            radio90.Name = "radio90";
            radio90.Size = new Size(46, 24);
            radio90.TabIndex = 10;
            radio90.TabStop = true;
            radio90.Text = "90";
            radio90.UseVisualStyleBackColor = true;
            // 
            // radio180
            // 
            radio180.AutoSize = true;
            radio180.Location = new Point(44, 62);
            radio180.Name = "radio180";
            radio180.Size = new Size(54, 24);
            radio180.TabIndex = 11;
            radio180.TabStop = true;
            radio180.Text = "180";
            radio180.UseVisualStyleBackColor = true;
            // 
            // radio270
            // 
            radio270.AutoSize = true;
            radio270.Location = new Point(44, 92);
            radio270.Name = "radio270";
            radio270.Size = new Size(54, 24);
            radio270.TabIndex = 12;
            radio270.TabStop = true;
            radio270.Text = "270";
            radio270.UseVisualStyleBackColor = true;
            // 
            // btnInvert
            // 
            btnInvert.Location = new Point(44, 186);
            btnInvert.Name = "btnInvert";
            btnInvert.Size = new Size(108, 29);
            btnInvert.TabIndex = 13;
            btnInvert.Text = "Invert Colors";
            btnInvert.UseVisualStyleBackColor = true;
            btnInvert.Click += btnInvert_Click;
            // 
            // btnUpsideDown
            // 
            btnUpsideDown.Location = new Point(44, 240);
            btnUpsideDown.Name = "btnUpsideDown";
            btnUpsideDown.Size = new Size(108, 29);
            btnUpsideDown.TabIndex = 14;
            btnUpsideDown.Text = "Upside Down";
            btnUpsideDown.UseVisualStyleBackColor = true;
            btnUpsideDown.Click += btnUpsideDown_Click;
            // 
            // button1
            // 
            button1.Location = new Point(44, 297);
            button1.Name = "button1";
            button1.Size = new Size(108, 29);
            button1.TabIndex = 9;
            button1.Text = "Only Green";
            button1.UseVisualStyleBackColor = true;
            button1.Click += button1_Click;
            // 
            // MainWindow
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(584, 450);
            Controls.Add(btnUpsideDown);
            Controls.Add(btnInvert);
            Controls.Add(radio270);
            Controls.Add(radio180);
            Controls.Add(radio90);
            Controls.Add(btnRotate);
            Controls.Add(button1);
            Controls.Add(pictureBox1);
            Controls.Add(loadimage);
            Name = "MainWindow";
            Text = "Form1";
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion
        private Button loadimage;
        private PictureBox pictureBox1;
        private Button btnRotate;
        private RadioButton radio90;
        private RadioButton radio180;
        private RadioButton radio270;
        private Button btnInvert;
        private Button btnUpsideDown;
        private Button button1;
    }
}
