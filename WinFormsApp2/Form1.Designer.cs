namespace WinFormsApp2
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
            btnCreate = new Button();
            btnGroup = new Button();
            txtTotal = new TextBox();
            txtSize = new TextBox();
            各組人數和號碼 = new ListBox();
            SuspendLayout();
            // 
            // btnCreate
            // 
            btnCreate.Location = new Point(206, 51);
            btnCreate.Name = "btnCreate";
            btnCreate.Size = new Size(75, 23);
            btnCreate.TabIndex = 0;
            btnCreate.Text = " 號碼";
            btnCreate.UseVisualStyleBackColor = true;
            btnCreate.Click += btnCreate_Click;
            // 
            // btnGroup
            // 
            btnGroup.Location = new Point(206, 97);
            btnGroup.Name = "btnGroup";
            btnGroup.Size = new Size(75, 23);
            btnGroup.TabIndex = 1;
            btnGroup.Text = "組別";
            btnGroup.UseVisualStyleBackColor = true;
            btnGroup.Click += btnGroup_Click;
            // 
            // txtTotal
            // 
            txtTotal.Location = new Point(206, 142);
            txtTotal.Name = "txtTotal";
            txtTotal.Size = new Size(100, 24);
            txtTotal.TabIndex = 2;
            // 
            // txtSize
            // 
            txtSize.Location = new Point(206, 191);
            txtSize.Name = "txtSize";
            txtSize.Size = new Size(100, 24);
            txtSize.TabIndex = 3;
            // 
            // 各組人數和號碼
            // 
            各組人數和號碼.FormattingEnabled = true;
            各組人數和號碼.Location = new Point(206, 244);
            各組人數和號碼.Name = "各組人數和號碼";
            各組人數和號碼.Size = new Size(196, 89);
            各組人數和號碼.TabIndex = 4;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(8F, 17F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(各組人數和號碼);
            Controls.Add(txtSize);
            Controls.Add(txtTotal);
            Controls.Add(btnGroup);
            Controls.Add(btnCreate);
            Name = "Form1";
            Text = "Form1";
            Load += Form1_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Button btnCreate;
        private Button btnGroup;
        private TextBox txtTotal;
        private TextBox txtSize;
        private ListBox 各組人數和號碼;
    }
}
