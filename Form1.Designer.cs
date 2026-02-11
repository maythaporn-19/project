namespace jayBigApp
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
            userdataGridv = new DataGridView();
            usernameTxtb = new TextBox();
            label1 = new Label();
            label2 = new Label();
            passwordTxtb = new TextBox();
            label3 = new Label();
            lastnameTxtb = new TextBox();
            label4 = new Label();
            nameTxtb = new TextBox();
            label5 = new Label();
            emailTxtb = new TextBox();
            addUserBtn = new Button();
            updateUserBtn = new Button();
            removeUserBtn = new Button();
            searchUserBtn = new Button();
            showalluserBtn = new Button();
            ((System.ComponentModel.ISupportInitialize)userdataGridv).BeginInit();
            SuspendLayout();
            // 
            // userdataGridv
            // 
            userdataGridv.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            userdataGridv.Location = new Point(302, 48);
            userdataGridv.Name = "userdataGridv";
            userdataGridv.ReadOnly = true;
            userdataGridv.Size = new Size(438, 368);
            userdataGridv.TabIndex = 0;
            userdataGridv.CellClick += userdataGridv_CellClick;
            userdataGridv.CellContentClick += userdataGridv_CellContentClick;
            // 
            // usernameTxtb
            // 
            usernameTxtb.Location = new Point(112, 48);
            usernameTxtb.Name = "usernameTxtb";
            usernameTxtb.Size = new Size(162, 23);
            usernameTxtb.TabIndex = 1;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.ImageAlign = ContentAlignment.MiddleRight;
            label1.Location = new Point(24, 51);
            label1.Name = "label1";
            label1.Size = new Size(60, 15);
            label1.TabIndex = 2;
            label1.Text = "Username";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.ImageAlign = ContentAlignment.MiddleRight;
            label2.Location = new Point(24, 80);
            label2.Name = "label2";
            label2.Size = new Size(57, 15);
            label2.TabIndex = 4;
            label2.Text = "Password";
            // 
            // passwordTxtb
            // 
            passwordTxtb.Location = new Point(112, 77);
            passwordTxtb.Name = "passwordTxtb";
            passwordTxtb.Size = new Size(162, 23);
            passwordTxtb.TabIndex = 3;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.ImageAlign = ContentAlignment.MiddleRight;
            label3.Location = new Point(24, 161);
            label3.Name = "label3";
            label3.Size = new Size(58, 15);
            label3.TabIndex = 8;
            label3.Text = "Lastname";
            // 
            // lastnameTxtb
            // 
            lastnameTxtb.Location = new Point(112, 158);
            lastnameTxtb.Name = "lastnameTxtb";
            lastnameTxtb.Size = new Size(162, 23);
            lastnameTxtb.TabIndex = 7;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.ImageAlign = ContentAlignment.MiddleRight;
            label4.Location = new Point(24, 132);
            label4.Name = "label4";
            label4.Size = new Size(39, 15);
            label4.TabIndex = 6;
            label4.Text = "Name";
            // 
            // nameTxtb
            // 
            nameTxtb.Location = new Point(112, 129);
            nameTxtb.Name = "nameTxtb";
            nameTxtb.Size = new Size(162, 23);
            nameTxtb.TabIndex = 5;
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.ImageAlign = ContentAlignment.MiddleRight;
            label5.Location = new Point(24, 209);
            label5.Name = "label5";
            label5.Size = new Size(36, 15);
            label5.TabIndex = 10;
            label5.Text = "Email";
            // 
            // emailTxtb
            // 
            emailTxtb.Location = new Point(112, 206);
            emailTxtb.Name = "emailTxtb";
            emailTxtb.Size = new Size(162, 23);
            emailTxtb.TabIndex = 9;
            // 
            // addUserBtn
            // 
            addUserBtn.Location = new Point(24, 269);
            addUserBtn.Name = "addUserBtn";
            addUserBtn.Size = new Size(95, 23);
            addUserBtn.TabIndex = 11;
            addUserBtn.Text = "Add user";
            addUserBtn.UseVisualStyleBackColor = true;
            addUserBtn.Click += addUserBtn_Click;
            // 
            // updateUserBtn
            // 
            updateUserBtn.Location = new Point(125, 269);
            updateUserBtn.Name = "updateUserBtn";
            updateUserBtn.Size = new Size(95, 23);
            updateUserBtn.TabIndex = 12;
            updateUserBtn.Text = "Update user";
            updateUserBtn.UseVisualStyleBackColor = true;
            updateUserBtn.Click += updateUserBtn_Click;
            // 
            // removeUserBtn
            // 
            removeUserBtn.Location = new Point(24, 310);
            removeUserBtn.Name = "removeUserBtn";
            removeUserBtn.Size = new Size(95, 23);
            removeUserBtn.TabIndex = 13;
            removeUserBtn.Text = "Remove user";
            removeUserBtn.UseVisualStyleBackColor = true;
            removeUserBtn.Click += removeUserBtn_Click;
            // 
            // searchUserBtn
            // 
            searchUserBtn.Location = new Point(24, 363);
            searchUserBtn.Name = "searchUserBtn";
            searchUserBtn.Size = new Size(95, 23);
            searchUserBtn.TabIndex = 14;
            searchUserBtn.Text = "Search user";
            searchUserBtn.UseVisualStyleBackColor = true;
            searchUserBtn.Click += searchUserBtn_Click;
            // 
            // showalluserBtn
            // 
            showalluserBtn.Location = new Point(125, 363);
            showalluserBtn.Name = "showalluserBtn";
            showalluserBtn.Size = new Size(95, 23);
            showalluserBtn.TabIndex = 15;
            showalluserBtn.Text = "Show all user";
            showalluserBtn.UseVisualStyleBackColor = true;
            showalluserBtn.Click += showalluserBtn_Click;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(762, 450);
            Controls.Add(showalluserBtn);
            Controls.Add(searchUserBtn);
            Controls.Add(removeUserBtn);
            Controls.Add(updateUserBtn);
            Controls.Add(addUserBtn);
            Controls.Add(label5);
            Controls.Add(emailTxtb);
            Controls.Add(label3);
            Controls.Add(lastnameTxtb);
            Controls.Add(label4);
            Controls.Add(nameTxtb);
            Controls.Add(label2);
            Controls.Add(passwordTxtb);
            Controls.Add(label1);
            Controls.Add(usernameTxtb);
            Controls.Add(userdataGridv);
            Name = "Form1";
            Text = "Form1";
            Load += Form1_Load;
            ((System.ComponentModel.ISupportInitialize)userdataGridv).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private DataGridView userdataGridv;
        private TextBox usernameTxtb;
        private Label label1;
        private Label label2;
        private TextBox passwordTxtb;
        private Label label3;
        private TextBox lastnameTxtb;
        private Label label4;
        private TextBox nameTxtb;
        private Label label5;
        private TextBox emailTxtb;
        private Button addUserBtn;
        private Button updateUserBtn;
        private Button removeUserBtn;
        private Button searchUserBtn;
        private Button showalluserBtn;
    }
}
