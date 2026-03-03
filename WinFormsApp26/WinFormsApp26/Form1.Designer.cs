namespace WinFormsApp26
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
            btnregister = new Button();
            btnstudentlist = new Button();
            SuspendLayout();
            // 
            // btnregister
            // 
            btnregister.Location = new Point(68, 144);
            btnregister.Name = "btnregister";
            btnregister.Size = new Size(223, 64);
            btnregister.TabIndex = 0;
            btnregister.Text = "REGISTER STUDENT";
            btnregister.UseVisualStyleBackColor = true;
            // 
            // btnstudentlist
            // 
            btnstudentlist.Location = new Point(309, 144);
            btnstudentlist.Name = "btnstudentlist";
            btnstudentlist.Size = new Size(223, 64);
            btnstudentlist.TabIndex = 1;
            btnstudentlist.Text = "STUDENT LIST";
            btnstudentlist.UseVisualStyleBackColor = true;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(652, 501);
            Controls.Add(btnstudentlist);
            Controls.Add(btnregister);
            Name = "Form1";
            Text = "Form1";
            ResumeLayout(false);
        }

        #endregion

        private Button btnregister;
        private Button btnstudentlist;
    }
}
