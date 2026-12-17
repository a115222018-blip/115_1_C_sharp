namespace PassByValueDemo
{
    partial class Form1
    {
        private Label labelOriginalValue;
        private TextBox textBoxOriginalValue;
        private Label labelModifyingValue;
        private Label labelModifyingValueContent;
        private Label lblEditingValue;
        private Label labelModifiedValueContent;
        private Button buttonStart;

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
            labelOriginalValue = new Label();
            textBoxOriginalValue = new TextBox();
            labelModifyingValue = new Label();
            labelModifyingValueContent = new Label();
            lblEditingValue = new Label();
            labelModifiedValueContent = new Label();
            buttonStart = new Button();
            txtOriginalValue = new TextBox();
            lblModifiedValue = new TextBox();
            SuspendLayout();
            // 
            // labelOriginalValue
            // 
            labelOriginalValue.AutoSize = true;
            labelOriginalValue.Location = new Point(58, 115);
            labelOriginalValue.Margin = new Padding(4, 0, 4, 0);
            labelOriginalValue.Name = "labelOriginalValue";
            labelOriginalValue.Size = new Size(200, 46);
            labelOriginalValue.TabIndex = 0;
            labelOriginalValue.Text = "原本的值：";
            // 
            // textBoxOriginalValue
            // 
            textBoxOriginalValue.Location = new Point(362, 115);
            textBoxOriginalValue.Margin = new Padding(4, 8, 4, 8);
            textBoxOriginalValue.Name = "textBoxOriginalValue";
            textBoxOriginalValue.Size = new Size(291, 53);
            textBoxOriginalValue.TabIndex = 1;
            // 
            // labelModifyingValue
            // 
            labelModifyingValue.AutoSize = true;
            labelModifyingValue.Location = new Point(58, 268);
            labelModifyingValue.Margin = new Padding(4, 0, 4, 0);
            labelModifyingValue.Name = "labelModifyingValue";
            labelModifyingValue.Size = new Size(236, 46);
            labelModifyingValue.TabIndex = 2;
            labelModifyingValue.Text = "修改中的值：";
            // 
            // labelModifyingValueContent
            // 
            labelModifyingValueContent.AutoSize = true;
            labelModifyingValueContent.Location = new Point(372, 268);
            labelModifyingValueContent.Margin = new Padding(4, 0, 4, 0);
            labelModifyingValueContent.Name = "labelModifyingValueContent";
            labelModifyingValueContent.Size = new Size(0, 46);
            labelModifyingValueContent.TabIndex = 3;
            // 
            // lblEditingValue
            // 
            lblEditingValue.AutoSize = true;
            lblEditingValue.Location = new Point(58, 422);
            lblEditingValue.Margin = new Padding(4, 0, 4, 0);
            lblEditingValue.Name = "lblEditingValue";
            lblEditingValue.Size = new Size(272, 46);
            lblEditingValue.TabIndex = 4;
            lblEditingValue.Text = "修改過後的值：";
            // 
            // labelModifiedValueContent
            // 
            labelModifiedValueContent.AutoSize = true;
            labelModifiedValueContent.Location = new Point(362, 422);
            labelModifiedValueContent.Margin = new Padding(4, 0, 4, 0);
            labelModifiedValueContent.Name = "labelModifiedValueContent";
            labelModifiedValueContent.Size = new Size(0, 46);
            labelModifiedValueContent.TabIndex = 5;
            // 
            // buttonStart
            // 
            buttonStart.Location = new Point(362, 597);
            buttonStart.Margin = new Padding(4, 8, 4, 8);
            buttonStart.Name = "buttonStart";
            buttonStart.Size = new Size(252, 89);
            buttonStart.TabIndex = 6;
            buttonStart.Text = "開始";
            buttonStart.UseVisualStyleBackColor = true;
            buttonStart.Click += buttonStart_Click;
            // 
            // txtOriginalValue
            // 
            txtOriginalValue.Location = new Point(362, 268);
            txtOriginalValue.Margin = new Padding(4, 8, 4, 8);
            txtOriginalValue.Name = "txtOriginalValue";
            txtOriginalValue.Size = new Size(291, 53);
            txtOriginalValue.TabIndex = 7;
            // 
            // lblModifiedValue
            // 
            lblModifiedValue.Location = new Point(362, 422);
            lblModifiedValue.Margin = new Padding(4, 8, 4, 8);
            lblModifiedValue.Name = "lblModifiedValue";
            lblModifiedValue.Size = new Size(291, 53);
            lblModifiedValue.TabIndex = 8;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(21F, 46F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(751, 767);
            Controls.Add(lblModifiedValue);
            Controls.Add(txtOriginalValue);
            Controls.Add(buttonStart);
            Controls.Add(labelModifiedValueContent);
            Controls.Add(lblEditingValue);
            Controls.Add(labelModifyingValueContent);
            Controls.Add(labelModifyingValue);
            Controls.Add(textBoxOriginalValue);
            Controls.Add(labelOriginalValue);
            Font = new Font("Microsoft JhengHei UI", 18F);
            Margin = new Padding(4, 8, 4, 8);
            Name = "Form1";
            Text = "傳值示範";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private TextBox txtOriginalValue;
        private TextBox lblModifiedValue;
    }
}
