namespace DbTool.Winform {
    partial class LaunchForm {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing) {
            if (disposing && (components != null)) {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent() {
            LabelServer = new Label();
            textBox1 = new TextBox();
            LabelDatabase = new Label();
            LabalUsername = new Label();
            LabelPassword = new Label();
            TextboxDatabase = new TextBox();
            TextboxUsername = new TextBox();
            TextboxPassword = new TextBox();
            Launch = new Button();
            button1 = new Button();
            SuspendLayout();
            // 
            // LabelServer
            // 
            LabelServer.AutoSize = true;
            LabelServer.Location = new Point(27, 29);
            LabelServer.Name = "LabelServer";
            LabelServer.Size = new Size(54, 19);
            LabelServer.TabIndex = 0;
            LabelServer.Text = "Server";
            // 
            // textBox1
            // 
            textBox1.Location = new Point(125, 26);
            textBox1.Name = "textBox1";
            textBox1.Size = new Size(170, 27);
            textBox1.TabIndex = 1;
            // 
            // LabelDatabase
            // 
            LabelDatabase.AutoSize = true;
            LabelDatabase.Location = new Point(27, 78);
            LabelDatabase.Name = "LabelDatabase";
            LabelDatabase.Size = new Size(73, 19);
            LabelDatabase.TabIndex = 2;
            LabelDatabase.Text = "Database";
            // 
            // LabalUsername
            // 
            LabalUsername.AutoSize = true;
            LabalUsername.Location = new Point(27, 127);
            LabalUsername.Name = "LabalUsername";
            LabalUsername.Size = new Size(80, 19);
            LabalUsername.TabIndex = 3;
            LabalUsername.Text = "Username";
            // 
            // LabelPassword
            // 
            LabelPassword.AutoSize = true;
            LabelPassword.Location = new Point(27, 180);
            LabelPassword.Name = "LabelPassword";
            LabelPassword.Size = new Size(77, 19);
            LabelPassword.TabIndex = 4;
            LabelPassword.Text = "Password";
            // 
            // TextboxDatabase
            // 
            TextboxDatabase.Location = new Point(125, 75);
            TextboxDatabase.Name = "TextboxDatabase";
            TextboxDatabase.Size = new Size(170, 27);
            TextboxDatabase.TabIndex = 5;
            // 
            // TextboxUsername
            // 
            TextboxUsername.Location = new Point(125, 119);
            TextboxUsername.Name = "TextboxUsername";
            TextboxUsername.Size = new Size(170, 27);
            TextboxUsername.TabIndex = 6;
            // 
            // TextboxPassword
            // 
            TextboxPassword.Location = new Point(125, 172);
            TextboxPassword.Name = "TextboxPassword";
            TextboxPassword.Size = new Size(170, 27);
            TextboxPassword.TabIndex = 7;
            // 
            // Launch
            // 
            Launch.Location = new Point(84, 235);
            Launch.Name = "Launch";
            Launch.Size = new Size(94, 29);
            Launch.TabIndex = 8;
            Launch.Text = "Launch";
            Launch.UseVisualStyleBackColor = true;
            Launch.Click += Launch_Click;
            // 
            // button1
            // 
            button1.Location = new Point(184, 235);
            button1.Name = "button1";
            button1.Size = new Size(94, 29);
            button1.TabIndex = 9;
            button1.Text = "Skip";
            button1.UseVisualStyleBackColor = true;
            // 
            // LaunchForm
            // 
            AutoScaleDimensions = new SizeF(9F, 19F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(347, 293);
            Controls.Add(button1);
            Controls.Add(Launch);
            Controls.Add(TextboxPassword);
            Controls.Add(TextboxUsername);
            Controls.Add(TextboxDatabase);
            Controls.Add(LabelPassword);
            Controls.Add(LabalUsername);
            Controls.Add(LabelDatabase);
            Controls.Add(textBox1);
            Controls.Add(LabelServer);
            Name = "LaunchForm";
            Text = "LaunchForm";
            Load += LaunchForm_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label LabelServer;
        private TextBox textBox1;
        private Label LabelDatabase;
        private Label LabalUsername;
        private Label LabelPassword;
        private TextBox TextboxDatabase;
        private TextBox TextboxUsername;
        private TextBox TextboxPassword;
        private Button Launch;
        private Button button1;
    }
}