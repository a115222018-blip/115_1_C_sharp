namespace PrintShop
{
    partial class Form1
    {
        private void InitializeComponent()
        {
            pageCountLabel = new System.Windows.Forms.Label();
            pageCountTextBox = new System.Windows.Forms.TextBox();
            printTypeGroupBox = new System.Windows.Forms.GroupBox();
            colorRadioButton = new System.Windows.Forms.RadioButton();
            blackWhiteRadioButton = new System.Windows.Forms.RadioButton();
            bindingCheckBox = new System.Windows.Forms.CheckBox();
            calculateButton = new System.Windows.Forms.Button();
            clearButton = new System.Windows.Forms.Button();
            errorLabel = new System.Windows.Forms.Label();
            pagePriceLabel = new System.Windows.Forms.Label();
            bindingFeeLabel = new System.Windows.Forms.Label();
            totalLabel = new System.Windows.Forms.Label();
            pagePriceResultLabel = new System.Windows.Forms.Label();
            bindingFeeResultLabel = new System.Windows.Forms.Label();
            totalResultLabel = new System.Windows.Forms.Label();
            label1 = new System.Windows.Forms.Label();
            printTypeGroupBox.SuspendLayout();
            SuspendLayout();
            // 
            // pageCountLabel
            // 
            pageCountLabel.AutoSize = true;
            pageCountLabel.Location = new System.Drawing.Point(45, 56);
            pageCountLabel.Name = "pageCountLabel";
            pageCountLabel.Size = new System.Drawing.Size(128, 46);
            pageCountLabel.TabIndex = 12;
            pageCountLabel.Text = "張數：";
            // 
            // pageCountTextBox
            // 
            pageCountTextBox.Location = new System.Drawing.Point(158, 53);
            pageCountTextBox.Name = "pageCountTextBox";
            pageCountTextBox.Size = new System.Drawing.Size(220, 53);
            pageCountTextBox.TabIndex = 11;
            // 
            // printTypeGroupBox
            // 
            printTypeGroupBox.Controls.Add(colorRadioButton);
            printTypeGroupBox.Controls.Add(blackWhiteRadioButton);
            printTypeGroupBox.Location = new System.Drawing.Point(45, 105);
            printTypeGroupBox.Name = "printTypeGroupBox";
            printTypeGroupBox.Size = new System.Drawing.Size(320, 145);
            printTypeGroupBox.TabIndex = 10;
            printTypeGroupBox.TabStop = false;
            printTypeGroupBox.Text = "列印類型";
            // 
            // colorRadioButton
            // 
            colorRadioButton.AutoSize = true;
            colorRadioButton.Location = new System.Drawing.Point(25, 90);
            colorRadioButton.Name = "colorRadioButton";
            colorRadioButton.Size = new System.Drawing.Size(117, 50);
            colorRadioButton.TabIndex = 0;
            colorRadioButton.Text = "彩色";
            colorRadioButton.UseVisualStyleBackColor = true;
            // 
            // blackWhiteRadioButton
            // 
            blackWhiteRadioButton.AutoSize = true;
            blackWhiteRadioButton.Checked = true;
            blackWhiteRadioButton.Location = new System.Drawing.Point(25, 42);
            blackWhiteRadioButton.Name = "blackWhiteRadioButton";
            blackWhiteRadioButton.Size = new System.Drawing.Size(117, 50);
            blackWhiteRadioButton.TabIndex = 1;
            blackWhiteRadioButton.TabStop = true;
            blackWhiteRadioButton.Text = "黑白";
            blackWhiteRadioButton.UseVisualStyleBackColor = true;
            // 
            // bindingCheckBox
            // 
            bindingCheckBox.AutoSize = true;
            bindingCheckBox.Location = new System.Drawing.Point(45, 291);
            bindingCheckBox.Name = "bindingCheckBox";
            bindingCheckBox.Size = new System.Drawing.Size(364, 50);
            bindingCheckBox.TabIndex = 9;
            bindingCheckBox.Text = "加購裝訂(每筆10元)";
            bindingCheckBox.UseVisualStyleBackColor = true;
            // 
            // calculateButton
            // 
            calculateButton.Location = new System.Drawing.Point(38, 381);
            calculateButton.Name = "calculateButton";
            calculateButton.Size = new System.Drawing.Size(125, 50);
            calculateButton.TabIndex = 8;
            calculateButton.Text = "試算";
            calculateButton.UseVisualStyleBackColor = true;
            calculateButton.Click += calculateButton_Click;
            // 
            // clearButton
            // 
            clearButton.Location = new System.Drawing.Point(199, 381);
            clearButton.Name = "clearButton";
            clearButton.Size = new System.Drawing.Size(125, 50);
            clearButton.TabIndex = 7;
            clearButton.Text = "清除";
            clearButton.UseVisualStyleBackColor = true;
            clearButton.Click += clearButton_Click;
            // 
            // errorLabel
            // 
            errorLabel.AutoSize = true;
            errorLabel.ForeColor = System.Drawing.Color.Red;
            errorLabel.Location = new System.Drawing.Point(45, 410);
            errorLabel.Name = "errorLabel";
            errorLabel.Size = new System.Drawing.Size(0, 46);
            errorLabel.TabIndex = 6;
            // 
            // pagePriceLabel
            // 
            pagePriceLabel.AutoSize = true;
            pagePriceLabel.Location = new System.Drawing.Point(38, 456);
            pagePriceLabel.Name = "pagePriceLabel";
            pagePriceLabel.Size = new System.Drawing.Size(200, 46);
            pagePriceLabel.TabIndex = 5;
            pagePriceLabel.Text = "每張單價：";
            // 
            // bindingFeeLabel
            // 
            bindingFeeLabel.AutoSize = true;
            bindingFeeLabel.Location = new System.Drawing.Point(38, 525);
            bindingFeeLabel.Name = "bindingFeeLabel";
            bindingFeeLabel.Size = new System.Drawing.Size(164, 46);
            bindingFeeLabel.TabIndex = 3;
            bindingFeeLabel.Text = "裝訂費：";
            // 
            // totalLabel
            // 
            totalLabel.AutoSize = true;
            totalLabel.Location = new System.Drawing.Point(38, 586);
            totalLabel.Name = "totalLabel";
            totalLabel.Size = new System.Drawing.Size(200, 46);
            totalLabel.TabIndex = 1;
            totalLabel.Text = "應付金額：";
            // 
            // pagePriceResultLabel
            // 
            pagePriceResultLabel.AutoSize = true;
            pagePriceResultLabel.Location = new System.Drawing.Point(230, 467);
            pagePriceResultLabel.Name = "pagePriceResultLabel";
            pagePriceResultLabel.Size = new System.Drawing.Size(59, 46);
            pagePriceResultLabel.TabIndex = 4;
            pagePriceResultLabel.Text = "—";
            // 
            // bindingFeeResultLabel
            // 
            bindingFeeResultLabel.AutoSize = true;
            bindingFeeResultLabel.Location = new System.Drawing.Point(230, 540);
            bindingFeeResultLabel.Name = "bindingFeeResultLabel";
            bindingFeeResultLabel.Size = new System.Drawing.Size(59, 46);
            bindingFeeResultLabel.TabIndex = 2;
            bindingFeeResultLabel.Text = "—";
            // 
            // totalResultLabel
            // 
            totalResultLabel.AutoSize = true;
            totalResultLabel.Location = new System.Drawing.Point(230, 600);
            totalResultLabel.Name = "totalResultLabel";
            totalResultLabel.Size = new System.Drawing.Size(59, 46);
            totalResultLabel.TabIndex = 0;
            totalResultLabel.Text = "—";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new System.Drawing.Point(45, 4);
            label1.Name = "label1";
            label1.Size = new System.Drawing.Size(344, 46);
            label1.TabIndex = 13;
            label1.Text = "校園影印店費用試算";
            // 
            // Form1
            // 
            AutoScaleDimensions = new System.Drawing.SizeF(21F, 46F);
            AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            ClientSize = new System.Drawing.Size(700, 680);
            Controls.Add(label1);
            Controls.Add(totalResultLabel);
            Controls.Add(totalLabel);
            Controls.Add(bindingFeeResultLabel);
            Controls.Add(bindingFeeLabel);
            Controls.Add(pagePriceResultLabel);
            Controls.Add(pagePriceLabel);
            Controls.Add(errorLabel);
            Controls.Add(clearButton);
            Controls.Add(calculateButton);
            Controls.Add(bindingCheckBox);
            Controls.Add(printTypeGroupBox);
            Controls.Add(pageCountTextBox);
            Controls.Add(pageCountLabel);
            Font = new System.Drawing.Font("Microsoft JhengHei UI", 18F);
            Name = "Form1";
            Text = "列印店";
            printTypeGroupBox.ResumeLayout(false);
            printTypeGroupBox.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        private System.Windows.Forms.Label pageCountLabel;
        private System.Windows.Forms.TextBox pageCountTextBox;
        private System.Windows.Forms.GroupBox printTypeGroupBox;
        private System.Windows.Forms.RadioButton blackWhiteRadioButton;
        private System.Windows.Forms.RadioButton colorRadioButton;
        private System.Windows.Forms.CheckBox bindingCheckBox;
        private System.Windows.Forms.Button calculateButton;
        private System.Windows.Forms.Button clearButton;
        private System.Windows.Forms.Label errorLabel;
        private System.Windows.Forms.Label pagePriceLabel;
        private System.Windows.Forms.Label bindingFeeLabel;
        private System.Windows.Forms.Label totalLabel;
        private System.Windows.Forms.Label pagePriceResultLabel;
        private System.Windows.Forms.Label bindingFeeResultLabel;
        private System.Windows.Forms.Label totalResultLabel;
        private System.Windows.Forms.Label label1;
    }
}
