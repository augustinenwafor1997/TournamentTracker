namespace TrackerUI
{
    partial class CreateTeamForm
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
            headerLabel = new Label();
            teamNameLabel = new Label();
            teamNameValue = new TextBox();
            selectTeamMemberLabel = new Label();
            AddMemberButton = new Button();
            SelectTeamMemberDropdown = new ComboBox();
            addNewMemberGroupBox = new GroupBox();
            createMemberButton = new Button();
            cellphoneValue = new TextBox();
            cellphoneLabel = new Label();
            emailValue = new TextBox();
            emailLabel = new Label();
            lastNameValue = new TextBox();
            lastNameLabel = new Label();
            firstNameValue = new TextBox();
            firstNameLabel = new Label();
            teamMembersListBox = new ListBox();
            deleteSelectedMemberButton = new Button();
            createTeamButton = new Button();
            addNewMemberGroupBox.SuspendLayout();
            SuspendLayout();
            // 
            // headerLabel
            // 
            headerLabel.AutoSize = true;
            headerLabel.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            headerLabel.ForeColor = Color.FromArgb(51, 153, 255);
            headerLabel.Location = new Point(34, 35);
            headerLabel.Name = "headerLabel";
            headerLabel.Size = new Size(118, 28);
            headerLabel.TabIndex = 1;
            headerLabel.Text = "Create Team";
            // 
            // teamNameLabel
            // 
            teamNameLabel.AutoSize = true;
            teamNameLabel.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            teamNameLabel.ForeColor = Color.FromArgb(51, 153, 255);
            teamNameLabel.Location = new Point(34, 74);
            teamNameLabel.Name = "teamNameLabel";
            teamNameLabel.Size = new Size(114, 28);
            teamNameLabel.TabIndex = 2;
            teamNameLabel.Text = "Team Name";
            // 
            // teamNameValue
            // 
            teamNameValue.Location = new Point(34, 105);
            teamNameValue.Name = "teamNameValue";
            teamNameValue.Size = new Size(161, 34);
            teamNameValue.TabIndex = 3;
            // 
            // selectTeamMemberLabel
            // 
            selectTeamMemberLabel.AutoSize = true;
            selectTeamMemberLabel.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            selectTeamMemberLabel.ForeColor = Color.FromArgb(51, 153, 255);
            selectTeamMemberLabel.Location = new Point(34, 154);
            selectTeamMemberLabel.Name = "selectTeamMemberLabel";
            selectTeamMemberLabel.Size = new Size(193, 28);
            selectTeamMemberLabel.TabIndex = 4;
            selectTeamMemberLabel.Text = "Select Team Member";
            // 
            // AddMemberButton
            // 
            AddMemberButton.Font = new Font("Segoe UI Semibold", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            AddMemberButton.ForeColor = Color.FromArgb(51, 153, 255);
            AddMemberButton.Location = new Point(50, 234);
            AddMemberButton.Name = "AddMemberButton";
            AddMemberButton.Size = new Size(157, 35);
            AddMemberButton.TabIndex = 9;
            AddMemberButton.Text = "Add Member";
            AddMemberButton.UseVisualStyleBackColor = true;
            AddMemberButton.Click += AddMemberButton_Click;
            // 
            // SelectTeamMemberDropdown
            // 
            SelectTeamMemberDropdown.FormattingEnabled = true;
            SelectTeamMemberDropdown.Location = new Point(37, 184);
            SelectTeamMemberDropdown.Name = "SelectTeamMemberDropdown";
            SelectTeamMemberDropdown.Size = new Size(209, 36);
            SelectTeamMemberDropdown.TabIndex = 10;
            // 
            // addNewMemberGroupBox
            // 
            addNewMemberGroupBox.Controls.Add(createMemberButton);
            addNewMemberGroupBox.Controls.Add(cellphoneValue);
            addNewMemberGroupBox.Controls.Add(cellphoneLabel);
            addNewMemberGroupBox.Controls.Add(emailValue);
            addNewMemberGroupBox.Controls.Add(emailLabel);
            addNewMemberGroupBox.Controls.Add(lastNameValue);
            addNewMemberGroupBox.Controls.Add(lastNameLabel);
            addNewMemberGroupBox.Controls.Add(firstNameValue);
            addNewMemberGroupBox.Controls.Add(firstNameLabel);
            addNewMemberGroupBox.ForeColor = Color.FromArgb(51, 153, 255);
            addNewMemberGroupBox.Location = new Point(34, 306);
            addNewMemberGroupBox.Name = "addNewMemberGroupBox";
            addNewMemberGroupBox.Size = new Size(251, 244);
            addNewMemberGroupBox.TabIndex = 11;
            addNewMemberGroupBox.TabStop = false;
            addNewMemberGroupBox.Text = "Add New Member";
            addNewMemberGroupBox.Enter += addNewMemberGroupBox_Enter;
            // 
            // createMemberButton
            // 
            createMemberButton.FlatAppearance.BorderColor = Color.Silver;
            createMemberButton.Location = new Point(41, 177);
            createMemberButton.Name = "createMemberButton";
            createMemberButton.Size = new Size(171, 41);
            createMemberButton.TabIndex = 12;
            createMemberButton.Text = "Create Member";
            createMemberButton.UseVisualStyleBackColor = true;
            createMemberButton.Click += createMemberButton_Click;
            // 
            // cellphoneValue
            // 
            cellphoneValue.Location = new Point(125, 137);
            cellphoneValue.Name = "cellphoneValue";
            cellphoneValue.Size = new Size(107, 34);
            cellphoneValue.TabIndex = 18;
            // 
            // cellphoneLabel
            // 
            cellphoneLabel.AutoSize = true;
            cellphoneLabel.Location = new Point(10, 140);
            cellphoneLabel.Name = "cellphoneLabel";
            cellphoneLabel.Size = new Size(100, 28);
            cellphoneLabel.TabIndex = 17;
            cellphoneLabel.Text = "Cellphone";
            // 
            // emailValue
            // 
            emailValue.Location = new Point(125, 102);
            emailValue.Name = "emailValue";
            emailValue.Size = new Size(107, 34);
            emailValue.TabIndex = 16;
            // 
            // emailLabel
            // 
            emailLabel.AutoSize = true;
            emailLabel.Location = new Point(10, 105);
            emailLabel.Name = "emailLabel";
            emailLabel.Size = new Size(59, 28);
            emailLabel.TabIndex = 15;
            emailLabel.Text = "Email";
            // 
            // lastNameValue
            // 
            lastNameValue.Location = new Point(125, 67);
            lastNameValue.Name = "lastNameValue";
            lastNameValue.Size = new Size(107, 34);
            lastNameValue.TabIndex = 14;
            // 
            // lastNameLabel
            // 
            lastNameLabel.AutoSize = true;
            lastNameLabel.Location = new Point(10, 70);
            lastNameLabel.Name = "lastNameLabel";
            lastNameLabel.Size = new Size(103, 28);
            lastNameLabel.TabIndex = 13;
            lastNameLabel.Text = "Last Name";
            // 
            // firstNameValue
            // 
            firstNameValue.Location = new Point(125, 31);
            firstNameValue.Name = "firstNameValue";
            firstNameValue.Size = new Size(107, 34);
            firstNameValue.TabIndex = 12;
            // 
            // firstNameLabel
            // 
            firstNameLabel.AutoSize = true;
            firstNameLabel.Location = new Point(10, 34);
            firstNameLabel.Name = "firstNameLabel";
            firstNameLabel.Size = new Size(106, 28);
            firstNameLabel.TabIndex = 0;
            firstNameLabel.Text = "First Name";
            // 
            // teamMembersListBox
            // 
            teamMembersListBox.BorderStyle = BorderStyle.FixedSingle;
            teamMembersListBox.FormattingEnabled = true;
            teamMembersListBox.ItemHeight = 28;
            teamMembersListBox.Location = new Point(316, 70);
            teamMembersListBox.Name = "teamMembersListBox";
            teamMembersListBox.Size = new Size(215, 422);
            teamMembersListBox.TabIndex = 12;
            // 
            // deleteSelectedMemberButton
            // 
            deleteSelectedMemberButton.Font = new Font("Segoe UI Semibold", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            deleteSelectedMemberButton.ForeColor = Color.FromArgb(51, 153, 255);
            deleteSelectedMemberButton.Location = new Point(565, 262);
            deleteSelectedMemberButton.Name = "deleteSelectedMemberButton";
            deleteSelectedMemberButton.Size = new Size(203, 38);
            deleteSelectedMemberButton.TabIndex = 13;
            deleteSelectedMemberButton.Text = "Remove Selected";
            deleteSelectedMemberButton.UseVisualStyleBackColor = true;
            deleteSelectedMemberButton.Click += deleteSelectedMemberButton_Click;
            // 
            // createTeamButton
            // 
            createTeamButton.Font = new Font("Segoe UI Semibold", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            createTeamButton.ForeColor = Color.FromArgb(51, 153, 255);
            createTeamButton.Location = new Point(347, 511);
            createTeamButton.Name = "createTeamButton";
            createTeamButton.Size = new Size(145, 39);
            createTeamButton.TabIndex = 14;
            createTeamButton.Text = "Create Team";
            createTeamButton.UseVisualStyleBackColor = true;
            createTeamButton.Click += createTeamButton_Click;
            // 
            // CreateTeamForm
            // 
            AutoScaleDimensions = new SizeF(11F, 28F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1029, 630);
            Controls.Add(createTeamButton);
            Controls.Add(deleteSelectedMemberButton);
            Controls.Add(teamMembersListBox);
            Controls.Add(addNewMemberGroupBox);
            Controls.Add(SelectTeamMemberDropdown);
            Controls.Add(AddMemberButton);
            Controls.Add(selectTeamMemberLabel);
            Controls.Add(teamNameValue);
            Controls.Add(teamNameLabel);
            Controls.Add(headerLabel);
            Font = new Font("Segoe UI", 12F);
            ForeColor = Color.White;
            Margin = new Padding(4);
            Name = "CreateTeamForm";
            Text = "Create Team";
            Load += CreateTeamForm_Load;
            addNewMemberGroupBox.ResumeLayout(false);
            addNewMemberGroupBox.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label headerLabel;
        private Label teamNameLabel;
        private TextBox teamNameValue;
        private Label selectTeamMemberLabel;
        private Button AddMemberButton;
        private ComboBox SelectTeamMemberDropdown;
        private GroupBox addNewMemberGroupBox;
        private TextBox emailValue;
        private Label emailLabel;
        private TextBox lastNameValue;
        private Label lastNameLabel;
        private TextBox firstNameValue;
        private Label firstNameLabel;
        private Button createMemberButton;
        private TextBox cellphoneValue;
        private Label cellphoneLabel;
        private ListBox teamMembersListBox;
        private Button deleteSelectedMemberButton;
        private Button createTeamButton;
    }
}