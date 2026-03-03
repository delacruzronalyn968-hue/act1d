namespace WinFormsApp26
{
    partial class Form3
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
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
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            label1 = new Label();
            lblfirstname = new Label();
            label3 = new Label();
            label4 = new Label();
            label5 = new Label();
            label6 = new Label();
            txtfirstname = new TextBox();
            txtlastname = new TextBox();
            txtage = new TextBox();
            btnsaverecord = new Button();
            cbcourse = new ComboBox();
            cbsection = new ComboBox();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.Location = new Point(141, 78);
            label1.Name = "label1";
            label1.Size = new Size(224, 17);
            label1.TabIndex = 0;
            label1.Text = "REGISTER STUDENT INFORMATION";
            // 
            // lblfirstname
            // 
            lblfirstname.AutoSize = true;
            lblfirstname.Location = new Point(90, 120);
            lblfirstname.Name = "lblfirstname";
            lblfirstname.Size = new Size(70, 15);
            lblfirstname.TabIndex = 1;
            lblfirstname.Text = "First Name :";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(90, 152);
            label3.Name = "label3";
            label3.Size = new Size(69, 15);
            label3.TabIndex = 2;
            label3.Text = "Last Name :";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(92, 179);
            label4.Name = "label4";
            label4.Size = new Size(50, 15);
            label4.TabIndex = 3;
            label4.Text = "Course :";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(92, 208);
            label5.Name = "label5";
            label5.Size = new Size(52, 15);
            label5.TabIndex = 4;
            label5.Text = "Section :";
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Location = new Point(108, 234);
            label6.Name = "label6";
            label6.Size = new Size(34, 15);
            label6.TabIndex = 5;
            label6.Text = "Age :";
            // 
            // txtfirstname
            // 
            txtfirstname.Location = new Point(165, 120);
            txtfirstname.Name = "txtfirstname";
            txtfirstname.Size = new Size(200, 23);
            txtfirstname.TabIndex = 6;
            // 
            // txtlastname
            // 
            txtlastname.Location = new Point(165, 149);
            txtlastname.Name = "txtlastname";
            txtlastname.Size = new Size(200, 23);
            txtlastname.TabIndex = 7;
            // 
            // txtage
            // 
            txtage.Location = new Point(165, 237);
            txtage.Name = "txtage";
            txtage.Size = new Size(200, 23);
            txtage.TabIndex = 10;
            // 
            // btnsaverecord
            // 
            btnsaverecord.Location = new Point(165, 266);
            btnsaverecord.Name = "btnsaverecord";
            btnsaverecord.Size = new Size(200, 33);
            btnsaverecord.TabIndex = 11;
            btnsaverecord.Text = "SAVE RECORD";
            btnsaverecord.UseVisualStyleBackColor = true;
            // 
            // cbcourse
            // 
            cbcourse.FormattingEnabled = true;
            cbcourse.Location = new Point(165, 179);
            cbcourse.Name = "cbcourse";
            cbcourse.Size = new Size(200, 23);
            cbcourse.TabIndex = 12;
            // 
            // cbsection
            // 
            cbsection.FormattingEnabled = true;
            cbsection.Location = new Point(165, 208);
            cbsection.Name = "cbsection";
            cbsection.Size = new Size(200, 23);
            cbsection.TabIndex = 13;
            // 
            // Form3
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(cbsection);
            Controls.Add(cbcourse);
            Controls.Add(btnsaverecord);
            Controls.Add(txtage);
            Controls.Add(txtlastname);
            Controls.Add(txtfirstname);
            Controls.Add(label6);
            Controls.Add(label5);
            Controls.Add(label4);
            Controls.Add(label3);
            Controls.Add(lblfirstname);
            Controls.Add(label1);
            Name = "Form3";
            Text = "Form3";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private Label lblfirstname;
        private Label label3;
        private Label label4;
        private Label label5;
        private Label label6;
        private TextBox txtfirstname;
        private TextBox txtlastname;
        private TextBox txtage;
        private Button btnsaverecord;
        private ComboBox cbcourse;
        private ComboBox cbsection;
    }
}