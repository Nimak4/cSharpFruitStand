namespace FruitStand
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
            pictureBanana = new PictureBox();
            picturePear = new PictureBox();
            pictureApple = new PictureBox();
            pictureOrange = new PictureBox();
            buttonReset = new Button();
            labelTotal = new Label();
            buttonExit = new Button();
            labelTotalAmount = new Label();
            ((System.ComponentModel.ISupportInitialize)pictureBanana).BeginInit();
            ((System.ComponentModel.ISupportInitialize)picturePear).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pictureApple).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pictureOrange).BeginInit();
            SuspendLayout();
            // 
            // pictureBanana
            // 
            pictureBanana.Image = Properties.Resources.BananaPrice;
            pictureBanana.Location = new Point(12, 12);
            pictureBanana.Name = "pictureBanana";
            pictureBanana.Size = new Size(127, 157);
            pictureBanana.TabIndex = 0;
            pictureBanana.TabStop = false;
            pictureBanana.Click += pictureBanana_Click;
            // 
            // picturePear
            // 
            picturePear.Image = Properties.Resources.PearPrice;
            picturePear.Location = new Point(145, 175);
            picturePear.Name = "picturePear";
            picturePear.Size = new Size(127, 157);
            picturePear.TabIndex = 1;
            picturePear.TabStop = false;
            picturePear.Click += picturePear_Click;
            // 
            // pictureApple
            // 
            pictureApple.Image = Properties.Resources.ApplePrice;
            pictureApple.Location = new Point(145, 12);
            pictureApple.Name = "pictureApple";
            pictureApple.Size = new Size(127, 157);
            pictureApple.TabIndex = 2;
            pictureApple.TabStop = false;
            pictureApple.Click += pictureApple_Click;
            // 
            // pictureOrange
            // 
            pictureOrange.Image = Properties.Resources.OrangePrice;
            pictureOrange.Location = new Point(12, 175);
            pictureOrange.Name = "pictureOrange";
            pictureOrange.Size = new Size(127, 157);
            pictureOrange.TabIndex = 3;
            pictureOrange.TabStop = false;
            pictureOrange.Click += pictureOrange_Click;
            // 
            // buttonReset
            // 
            buttonReset.Location = new Point(311, 268);
            buttonReset.Name = "buttonReset";
            buttonReset.Size = new Size(75, 23);
            buttonReset.TabIndex = 4;
            buttonReset.Text = "Reset";
            buttonReset.UseVisualStyleBackColor = true;
            buttonReset.Click += buttonReset_Click;
            // 
            // labelTotal
            // 
            labelTotal.AutoSize = true;
            labelTotal.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            labelTotal.Location = new Point(329, 26);
            labelTotal.Name = "labelTotal";
            labelTotal.Size = new Size(34, 15);
            labelTotal.TabIndex = 5;
            labelTotal.Text = "Total";
            // 
            // buttonExit
            // 
            buttonExit.Location = new Point(311, 297);
            buttonExit.Name = "buttonExit";
            buttonExit.Size = new Size(75, 23);
            buttonExit.TabIndex = 6;
            buttonExit.Text = "Exit";
            buttonExit.UseVisualStyleBackColor = true;
            buttonExit.Click += buttonExit_Click;
            // 
            // labelTotalAmount
            // 
            labelTotalAmount.BorderStyle = BorderStyle.FixedSingle;
            labelTotalAmount.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            labelTotalAmount.Location = new Point(311, 51);
            labelTotalAmount.Name = "labelTotalAmount";
            labelTotalAmount.Size = new Size(75, 17);
            labelTotalAmount.TabIndex = 7;
            labelTotalAmount.Text = "Total";
            labelTotalAmount.TextAlign = ContentAlignment.MiddleCenter;
            labelTotalAmount.Click += labelTotalAmount_Click;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(423, 354);
            Controls.Add(labelTotalAmount);
            Controls.Add(buttonExit);
            Controls.Add(labelTotal);
            Controls.Add(buttonReset);
            Controls.Add(pictureOrange);
            Controls.Add(pictureApple);
            Controls.Add(picturePear);
            Controls.Add(pictureBanana);
            Name = "Form1";
            Text = "Fruit Stand";
            ((System.ComponentModel.ISupportInitialize)pictureBanana).EndInit();
            ((System.ComponentModel.ISupportInitialize)picturePear).EndInit();
            ((System.ComponentModel.ISupportInitialize)pictureApple).EndInit();
            ((System.ComponentModel.ISupportInitialize)pictureOrange).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private PictureBox pictureBanana;
        private PictureBox picturePear;
        private PictureBox pictureApple;
        private PictureBox pictureOrange;
        private Button buttonReset;
        private Label labelTotal;
        private Button buttonExit;
        private Label labelTotalAmount;
    }
}
