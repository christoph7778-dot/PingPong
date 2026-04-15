namespace PingPong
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
            paddlePlayer = new PictureBox();
            paddleComputer = new PictureBox();
            Ball = new PictureBox();
            ((System.ComponentModel.ISupportInitialize)paddlePlayer).BeginInit();
            ((System.ComponentModel.ISupportInitialize)paddleComputer).BeginInit();
            ((System.ComponentModel.ISupportInitialize)Ball).BeginInit();
            SuspendLayout();
            // 
            // paddlePlayer
            // 
            paddlePlayer.Location = new Point(12, 160);
            paddlePlayer.Name = "paddlePlayer";
            paddlePlayer.Size = new Size(10, 53);
            paddlePlayer.TabIndex = 0;
            paddlePlayer.TabStop = false;
            // 
            // paddleComputer
            // 
            paddleComputer.Location = new Point(768, 174);
            paddleComputer.Name = "paddleComputer";
            paddleComputer.Size = new Size(10, 53);
            paddleComputer.TabIndex = 1;
            paddleComputer.TabStop = false;
            // 
            // Ball
            // 
            Ball.Location = new Point(390, 202);
            Ball.Name = "Ball";
            Ball.Size = new Size(10, 10);
            Ball.TabIndex = 2;
            Ball.TabStop = false;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(8F, 19F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = SystemColors.ActiveCaptionText;
            ClientSize = new Size(790, 456);
            Controls.Add(Ball);
            Controls.Add(paddleComputer);
            Controls.Add(paddlePlayer);
            Name = "Form1";
            Text = "Form1";
            ((System.ComponentModel.ISupportInitialize)paddlePlayer).EndInit();
            ((System.ComponentModel.ISupportInitialize)paddleComputer).EndInit();
            ((System.ComponentModel.ISupportInitialize)Ball).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private PictureBox paddlePlayer;
        private PictureBox paddleComputer;
        private PictureBox Ball;
    }
}
