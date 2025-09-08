namespace Frontend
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
            URLTextBox = new TextBox();
            labelName = new Label();
            QRBox = new PictureBox();
            generateButton = new Button();
            labelServerResponse = new Label();
            labelServerOutput = new Label();
            ((System.ComponentModel.ISupportInitialize)QRBox).BeginInit();
            SuspendLayout();
            // 
            // URLTextBox
            // 
            URLTextBox.Location = new Point(150, 143);
            URLTextBox.Name = "URLTextBox";
            URLTextBox.Size = new Size(400, 23);
            URLTextBox.TabIndex = 0;
            // 
            // labelName
            // 
            labelName.AutoSize = true;
            labelName.Font = new Font("Arial", 15.75F, FontStyle.Regular, GraphicsUnit.Point, 204);
            labelName.Location = new Point(250, 74);
            labelName.Name = "labelName";
            labelName.Size = new Size(167, 24);
            labelName.TabIndex = 1;
            labelName.Text = "Input URL below:";
            // 
            // QRBox
            // 
            QRBox.Location = new Point(510, 225);
            QRBox.Name = "QRBox";
            QRBox.Size = new Size(200, 200);
            QRBox.TabIndex = 2;
            QRBox.TabStop = false;
            // 
            // generateButton
            // 
            generateButton.Font = new Font("Arial", 15.75F, FontStyle.Bold, GraphicsUnit.Point, 204);
            generateButton.Location = new Point(596, 125);
            generateButton.Name = "generateButton";
            generateButton.Size = new Size(114, 53);
            generateButton.TabIndex = 3;
            generateButton.Text = "Generate";
            generateButton.UseVisualStyleBackColor = true;
            // 
            // labelServerResponse
            // 
            labelServerResponse.AutoSize = true;
            labelServerResponse.Font = new Font("Arial", 15.75F, FontStyle.Regular, GraphicsUnit.Point, 204);
            labelServerResponse.Location = new Point(150, 225);
            labelServerResponse.Name = "labelServerResponse";
            labelServerResponse.Size = new Size(172, 24);
            labelServerResponse.TabIndex = 4;
            labelServerResponse.Text = "Server response:";
            // 
            // labelServerOutput
            // 
            labelServerOutput.AutoSize = true;
            labelServerOutput.Font = new Font("Arial", 15.75F, FontStyle.Regular, GraphicsUnit.Point, 204);
            labelServerOutput.Location = new Point(150, 294);
            labelServerOutput.Name = "labelServerOutput";
            labelServerOutput.Size = new Size(93, 24);
            labelServerOutput.TabIndex = 5;
            labelServerOutput.Text = "OK/Error";
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(802, 494);
            Controls.Add(labelServerOutput);
            Controls.Add(labelServerResponse);
            Controls.Add(generateButton);
            Controls.Add(QRBox);
            Controls.Add(labelName);
            Controls.Add(URLTextBox);
            Name = "Form1";
            Text = "Form1";
            ((System.ComponentModel.ISupportInitialize)QRBox).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private TextBox URLTextBox;
        private Label labelName;
        private PictureBox QRBox;
        private Button generateButton;
        private Label labelServerResponse;
        private Label labelServerOutput;
    }
}
