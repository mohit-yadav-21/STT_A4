namespace Lab11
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
            btnChangeColor = new Button();
            cmbColors = new ComboBox();
            btnChangeText = new Button();
            lblDisplay = new Label();
            SuspendLayout();
            // 
            // btnChangeColor
            // 
            btnChangeColor.Location = new Point(77, 37);
            btnChangeColor.Name = "btnChangeColor";
            btnChangeColor.Size = new Size(176, 29);
            btnChangeColor.TabIndex = 0;
            btnChangeColor.Text = "Change Colour";
            btnChangeColor.UseVisualStyleBackColor = true;
            btnChangeColor.Click += btnChangeColor_Click;
            // 
            // cmbColors
            // 
            cmbColors.FormattingEnabled = true;
            cmbColors.Location = new Point(77, 86);
            cmbColors.Name = "cmbColors";
            cmbColors.Size = new Size(176, 28);
            cmbColors.TabIndex = 1;
            cmbColors.Text = "Pick a Colour";
            // 
            // btnChangeText
            // 
            btnChangeText.Location = new Point(77, 140);
            btnChangeText.Name = "btnChangeText";
            btnChangeText.Size = new Size(176, 29);
            btnChangeText.TabIndex = 2;
            btnChangeText.Text = "Change Text";
            btnChangeText.UseVisualStyleBackColor = true;
            btnChangeText.Click += btnChangeText_Click;
            // 
            // lblDisplay
            // 
            lblDisplay.AutoSize = true;
            lblDisplay.Location = new Point(77, 193);
            lblDisplay.Name = "lblDisplay";
            lblDisplay.Size = new Size(163, 20);
            lblDisplay.TabIndex = 3;
            lblDisplay.Text = "Welcome to Events Lab";
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(336, 275);
            Controls.Add(lblDisplay);
            Controls.Add(btnChangeText);
            Controls.Add(cmbColors);
            Controls.Add(btnChangeColor);
            Name = "Form1";
            Text = "Form1";
            Load += Form1_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Button btnChangeColor;
        private ComboBox cmbColors;
        private Button btnChangeText;
        private Label lblDisplay;
    }
}
