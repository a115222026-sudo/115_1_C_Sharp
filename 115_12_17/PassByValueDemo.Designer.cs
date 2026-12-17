namespace PassbyValueDemo
{
    partial class Form1
    {
        /// <summary>
        /// 設計工具所需的變數。
        /// </summary>
        private System.ComponentModel.IContainer components = null;
        private System.Windows.Forms.Label labelOriginalValue;
        private System.Windows.Forms.TextBox textBoxOriginalValue;
        private System.Windows.Forms.Label labelModifiedValue;
        private System.Windows.Forms.Label labelModifiedValueOutput;
        private System.Windows.Forms.Button buttonStart;

        /// <summary>
        /// 清除任何使用中的資源。
        /// </summary>
        /// <param name="disposing">如果應該處置受控資源則為 true，否則為 false。</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }

            base.Dispose(disposing);
        }

        #region Windows Form 設計工具產生的程式碼

        /// <summary>
        /// 此為設計工具支援所需的方法 - 請勿使用程式碼編輯器修改
        /// 這個方法的內容。
        /// </summary>
        private void InitializeComponent()
        {
            this.labelOriginalValue = new System.Windows.Forms.Label();
            this.textBoxOriginalValue = new System.Windows.Forms.TextBox();
            this.labelModifiedValue = new System.Windows.Forms.Label();
            this.labelModifiedValueOutput = new System.Windows.Forms.Label();
            this.buttonStart = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // labelOriginalValue
            // 
            this.labelOriginalValue.AutoSize = true;
            this.labelOriginalValue.Location = new System.Drawing.Point(60, 60);
            this.labelOriginalValue.Name = "labelOriginalValue";
            this.labelOriginalValue.Size = new System.Drawing.Size(98, 18);
            this.labelOriginalValue.TabIndex = 0;
            this.labelOriginalValue.Text = "原本的值：";
            // 
            // textBoxOriginalValue
            // 
            this.textBoxOriginalValue.Location = new System.Drawing.Point(190, 57);
            this.textBoxOriginalValue.Name = "textBoxOriginalValue";
            this.textBoxOriginalValue.Size = new System.Drawing.Size(260, 29);
            this.textBoxOriginalValue.TabIndex = 1;
            // 
            // labelModifiedValue
            // 
            this.labelModifiedValue.AutoSize = true;
            this.labelModifiedValue.Location = new System.Drawing.Point(60, 115);
            this.labelModifiedValue.Name = "labelModifiedValue";
            this.labelModifiedValue.Size = new System.Drawing.Size(134, 18);
            this.labelModifiedValue.TabIndex = 2;
            this.labelModifiedValue.Text = "修改過後的值：";
            // 
            // labelModifiedValueOutput
            // 
            this.labelModifiedValueOutput.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.labelModifiedValueOutput.Location = new System.Drawing.Point(220, 110);
            this.labelModifiedValueOutput.Name = "labelModifiedValueOutput";
            this.labelModifiedValueOutput.Size = new System.Drawing.Size(230, 28);
            this.labelModifiedValueOutput.TabIndex = 3;
            // 
            // buttonStart
            // 
            this.buttonStart.Location = new System.Drawing.Point(190, 175);
            this.buttonStart.Name = "buttonStart";
            this.buttonStart.Size = new System.Drawing.Size(120, 40);
            this.buttonStart.TabIndex = 4;
            this.buttonStart.Text = "開始";
            this.buttonStart.UseVisualStyleBackColor = true;
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 18F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(540, 280);
            this.Controls.Add(this.buttonStart);
            this.Controls.Add(this.labelModifiedValueOutput);
            this.Controls.Add(this.labelModifiedValue);
            this.Controls.Add(this.textBoxOriginalValue);
            this.Controls.Add(this.labelOriginalValue);
            this.Name = "Form1";
            this.Text = "Pass by Value 示範";
            this.Load += new System.EventHandler(this.Form1_Load_1);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion
    }
}

