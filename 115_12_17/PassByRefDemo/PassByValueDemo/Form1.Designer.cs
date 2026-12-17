namespace PassByValueDemo
{
    partial class Form1
    {
        private Label lblOriginal;
        private TextBox txtOriginalValue;
        private Label lblModifying;
        private Label labelModifyingValueContent;
        private Label lblModified;
        private Label labelModifiedValueContent;
        private Button btnStart;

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
            lblOriginal = new Label();
            txtOriginalValue = new TextBox();
            lblModifying = new Label();
            labelModifyingValueContent = new Label();
            lblModified = new Label();
            labelModifiedValueContent = new Label();
            btnStart = new Button();
            txtModifyingValue = new TextBox();
            txtModifiedValue = new TextBox();
            SuspendLayout();
            // 
            // lblOriginal
            // 
            lblOriginal.AutoSize = true;
            lblOriginal.Location = new Point(58, 115);
            lblOriginal.Margin = new Padding(4, 0, 4, 0);
            lblOriginal.Name = "lblOriginal";
            lblOriginal.Size = new Size(200, 46);
            lblOriginal.TabIndex = 0;
            lblOriginal.Text = "原本的值：";
            // 
            // txtOriginalValue
            // 
            txtOriginalValue.Location = new Point(362, 115);
            txtOriginalValue.Margin = new Padding(4, 8, 4, 8);
            txtOriginalValue.Name = "txtOriginalValue";
            txtOriginalValue.Size = new Size(291, 53);
            txtOriginalValue.TabIndex = 1;
            // 
            // lblModifying
            // 
            lblModifying.AutoSize = true;
            lblModifying.Location = new Point(58, 268);
            lblModifying.Margin = new Padding(4, 0, 4, 0);
            lblModifying.Name = "lblModifying";
            lblModifying.Size = new Size(236, 46);
            lblModifying.TabIndex = 2;
            lblModifying.Text = "修改中的值：";
            // 
            // labelModifyingValueContent
            // 
            labelModifyingValueContent.AutoSize = true;
            labelModifyingValueContent.Location = new Point(362, 268);
            labelModifyingValueContent.Margin = new Padding(4, 0, 4, 0);
            labelModifyingValueContent.Name = "labelModifyingValueContent";
            labelModifyingValueContent.Size = new Size(0, 46);
            labelModifyingValueContent.TabIndex = 3;
            // 
            // lblModified
            // 
            lblModified.AutoSize = true;
            lblModified.Location = new Point(58, 422);
            lblModified.Margin = new Padding(4, 0, 4, 0);
            lblModified.Name = "lblModified";
            lblModified.Size = new Size(272, 46);
            lblModified.TabIndex = 4;
            lblModified.Text = "修改過後的值：";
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
            // btnStart
            // 
            btnStart.Location = new Point(401, 592);
            btnStart.Margin = new Padding(4, 8, 4, 8);
            btnStart.Name = "btnStart";
            btnStart.Size = new Size(252, 89);
            btnStart.TabIndex = 6;
            btnStart.Text = "開始";
            btnStart.UseVisualStyleBackColor = true;
            btnStart.Click += buttonStart_Click;
            // 
            // txtModifyingValue
            // 
            txtModifyingValue.Location = new Point(362, 268);
            txtModifyingValue.Margin = new Padding(4, 8, 4, 8);
            txtModifyingValue.Name = "txtModifyingValue";
            txtModifyingValue.Size = new Size(291, 53);
            txtModifyingValue.TabIndex = 7;
            // 
            // txtModifiedValue
            // 
            txtModifiedValue.Location = new Point(362, 426);
            txtModifiedValue.Margin = new Padding(4, 8, 4, 8);
            txtModifiedValue.Name = "txtModifiedValue";
            txtModifiedValue.Size = new Size(291, 53);
            txtModifiedValue.TabIndex = 8;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(21F, 46F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(751, 767);
            Controls.Add(txtModifiedValue);
            Controls.Add(txtModifyingValue);
            Controls.Add(btnStart);
            Controls.Add(labelModifiedValueContent);
            Controls.Add(lblModified);
            Controls.Add(labelModifyingValueContent);
            Controls.Add(lblModifying);
            Controls.Add(txtOriginalValue);
            Controls.Add(lblOriginal);
            Font = new Font("Microsoft JhengHei UI", 18F);
            Margin = new Padding(4, 8, 4, 8);
            Name = "Form1";
            Text = "傳值示範";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private TextBox txtModifyingValue;
        private TextBox txtModifiedValue;
    }
}
