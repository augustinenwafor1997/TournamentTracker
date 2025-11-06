namespace TrackerUI
{
    partial class CreateTournamentForm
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
            TournamentName = new Label();
            TournamentNameValue = new TextBox();
            entryFeeLabel = new Label();
            entryFeeValue = new TextBox();
            SelectTeamLabel = new Label();
            SelectTeamDropdown = new ComboBox();
            createNewTeamLink = new LinkLabel();
            AddTeamButton = new Button();
            CreatePrizeButton = new Button();
            TournamentPlayers = new Label();
            tournamentPlayersListBox = new ListBox();
            prizesListBox = new ListBox();
            prizeLabel = new Label();
            deleteSelectedPlayerButton = new Button();
            deleteSelectedPrizebutton = new Button();
            createTournamentButton = new Button();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label1.ForeColor = Color.FromArgb(51, 153, 255);
            label1.Location = new Point(28, 24);
            label1.Name = "label1";
            label1.Size = new Size(142, 21);
            label1.TabIndex = 0;
            label1.Text = "Create Tournament";
            // 
            // TournamentName
            // 
            TournamentName.AutoSize = true;
            TournamentName.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            TournamentName.ForeColor = Color.FromArgb(51, 153, 255);
            TournamentName.Location = new Point(31, 67);
            TournamentName.Name = "TournamentName";
            TournamentName.Size = new Size(139, 21);
            TournamentName.TabIndex = 1;
            TournamentName.Text = "Tournament Name";
            TournamentName.Click += TournamentName_Click;
            // 
            // TournamentNameValue
            // 
            TournamentNameValue.Location = new Point(31, 108);
            TournamentNameValue.Name = "TournamentNameValue";
            TournamentNameValue.Size = new Size(155, 23);
            TournamentNameValue.TabIndex = 2;
            // 
            // entryFeeLabel
            // 
            entryFeeLabel.AutoSize = true;
            entryFeeLabel.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            entryFeeLabel.ForeColor = Color.FromArgb(51, 153, 255);
            entryFeeLabel.Location = new Point(28, 150);
            entryFeeLabel.Name = "entryFeeLabel";
            entryFeeLabel.Size = new Size(74, 21);
            entryFeeLabel.TabIndex = 3;
            entryFeeLabel.Text = "Entry Fee";
            // 
            // entryFeeValue
            // 
            entryFeeValue.Location = new Point(108, 148);
            entryFeeValue.Name = "entryFeeValue";
            entryFeeValue.Size = new Size(78, 23);
            entryFeeValue.TabIndex = 4;
            entryFeeValue.Text = "0";
            entryFeeValue.TextChanged += EntryFeeValue_TextChanged;
            // 
            // SelectTeamLabel
            // 
            SelectTeamLabel.AutoSize = true;
            SelectTeamLabel.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            SelectTeamLabel.ForeColor = Color.FromArgb(51, 153, 255);
            SelectTeamLabel.Location = new Point(28, 193);
            SelectTeamLabel.Name = "SelectTeamLabel";
            SelectTeamLabel.Size = new Size(91, 21);
            SelectTeamLabel.TabIndex = 5;
            SelectTeamLabel.Text = "Select Team";
            // 
            // SelectTeamDropdown
            // 
            SelectTeamDropdown.FormattingEnabled = true;
            SelectTeamDropdown.Location = new Point(28, 226);
            SelectTeamDropdown.Name = "SelectTeamDropdown";
            SelectTeamDropdown.Size = new Size(158, 23);
            SelectTeamDropdown.TabIndex = 6;
            // 
            // createNewTeamLink
            // 
            createNewTeamLink.AutoSize = true;
            createNewTeamLink.Location = new Point(122, 196);
            createNewTeamLink.Name = "createNewTeamLink";
            createNewTeamLink.Size = new Size(64, 15);
            createNewTeamLink.TabIndex = 7;
            createNewTeamLink.TabStop = true;
            createNewTeamLink.Text = "create new";
            createNewTeamLink.LinkClicked += linkLabel1_LinkClicked;
            // 
            // AddTeamButton
            // 
            AddTeamButton.Font = new Font("Segoe UI Semibold", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            AddTeamButton.ForeColor = Color.FromArgb(51, 153, 255);
            AddTeamButton.Location = new Point(28, 272);
            AddTeamButton.Name = "AddTeamButton";
            AddTeamButton.Size = new Size(111, 29);
            AddTeamButton.TabIndex = 8;
            AddTeamButton.Text = "Add Team";
            AddTeamButton.UseVisualStyleBackColor = true;
            AddTeamButton.Click += AddTeamButton_Click;
            // 
            // CreatePrizeButton
            // 
            CreatePrizeButton.Font = new Font("Segoe UI Semibold", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            CreatePrizeButton.ForeColor = Color.FromArgb(51, 153, 255);
            CreatePrizeButton.Location = new Point(28, 319);
            CreatePrizeButton.Name = "CreatePrizeButton";
            CreatePrizeButton.Size = new Size(136, 29);
            CreatePrizeButton.TabIndex = 9;
            CreatePrizeButton.Text = "Create Prize";
            CreatePrizeButton.UseVisualStyleBackColor = true;
            CreatePrizeButton.Click += CreatePrizeButton_Click;
            // 
            // TournamentPlayers
            // 
            TournamentPlayers.AutoSize = true;
            TournamentPlayers.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            TournamentPlayers.ForeColor = Color.FromArgb(51, 153, 255);
            TournamentPlayers.Location = new Point(265, 59);
            TournamentPlayers.Name = "TournamentPlayers";
            TournamentPlayers.Size = new Size(117, 21);
            TournamentPlayers.TabIndex = 10;
            TournamentPlayers.Text = "Teams / Players";
            TournamentPlayers.Click += label3_Click;
            // 
            // tournamentPlayersListBox
            // 
            tournamentPlayersListBox.BorderStyle = BorderStyle.FixedSingle;
            tournamentPlayersListBox.FormattingEnabled = true;
            tournamentPlayersListBox.ItemHeight = 15;
            tournamentPlayersListBox.Location = new Point(265, 86);
            tournamentPlayersListBox.Name = "tournamentPlayersListBox";
            tournamentPlayersListBox.Size = new Size(224, 107);
            tournamentPlayersListBox.TabIndex = 11;
            // 
            // prizesListBox
            // 
            prizesListBox.BorderStyle = BorderStyle.FixedSingle;
            prizesListBox.FormattingEnabled = true;
            prizesListBox.ItemHeight = 15;
            prizesListBox.Location = new Point(265, 245);
            prizesListBox.Name = "prizesListBox";
            prizesListBox.Size = new Size(224, 107);
            prizesListBox.TabIndex = 13;
            // 
            // prizeLabel
            // 
            prizeLabel.AutoSize = true;
            prizeLabel.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            prizeLabel.ForeColor = Color.FromArgb(51, 153, 255);
            prizeLabel.Location = new Point(265, 218);
            prizeLabel.Name = "prizeLabel";
            prizeLabel.Size = new Size(51, 21);
            prizeLabel.TabIndex = 12;
            prizeLabel.Text = "Prizes";
            // 
            // deleteSelectedPlayerButton
            // 
            deleteSelectedPlayerButton.Font = new Font("Segoe UI Semibold", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            deleteSelectedPlayerButton.ForeColor = Color.FromArgb(51, 153, 255);
            deleteSelectedPlayerButton.Location = new Point(514, 123);
            deleteSelectedPlayerButton.Name = "deleteSelectedPlayerButton";
            deleteSelectedPlayerButton.Size = new Size(145, 29);
            deleteSelectedPlayerButton.TabIndex = 14;
            deleteSelectedPlayerButton.Text = "Delete Selected";
            deleteSelectedPlayerButton.UseVisualStyleBackColor = true;
            deleteSelectedPlayerButton.Click += deleteSelectedPlayerButton_Click;
            // 
            // deleteSelectedPrizebutton
            // 
            deleteSelectedPrizebutton.Font = new Font("Segoe UI Semibold", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            deleteSelectedPrizebutton.ForeColor = Color.FromArgb(51, 153, 255);
            deleteSelectedPrizebutton.Location = new Point(514, 282);
            deleteSelectedPrizebutton.Name = "deleteSelectedPrizebutton";
            deleteSelectedPrizebutton.Size = new Size(145, 29);
            deleteSelectedPrizebutton.TabIndex = 15;
            deleteSelectedPrizebutton.Text = "Delete Selected";
            deleteSelectedPrizebutton.UseVisualStyleBackColor = true;
            deleteSelectedPrizebutton.Click += deleteSelectedPrizebutton_Click;
            // 
            // createTournamentButton
            // 
            createTournamentButton.Font = new Font("Segoe UI Semibold", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            createTournamentButton.ForeColor = Color.FromArgb(51, 153, 255);
            createTournamentButton.Location = new Point(284, 381);
            createTournamentButton.Name = "createTournamentButton";
            createTournamentButton.Size = new Size(205, 29);
            createTournamentButton.TabIndex = 16;
            createTournamentButton.Text = "Create Tournament";
            createTournamentButton.UseVisualStyleBackColor = true;
            createTournamentButton.Click += createTournamentButton_Click;
            // 
            // CreateTournamentForm
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(createTournamentButton);
            Controls.Add(deleteSelectedPrizebutton);
            Controls.Add(deleteSelectedPlayerButton);
            Controls.Add(prizesListBox);
            Controls.Add(prizeLabel);
            Controls.Add(tournamentPlayersListBox);
            Controls.Add(TournamentPlayers);
            Controls.Add(CreatePrizeButton);
            Controls.Add(AddTeamButton);
            Controls.Add(createNewTeamLink);
            Controls.Add(SelectTeamDropdown);
            Controls.Add(SelectTeamLabel);
            Controls.Add(entryFeeValue);
            Controls.Add(entryFeeLabel);
            Controls.Add(TournamentNameValue);
            Controls.Add(TournamentName);
            Controls.Add(label1);
            Name = "CreateTournamentForm";
            Text = "Tournament Form";
            Load += CreateTournamentForm_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private Label TournamentName;
        private TextBox TournamentNameValue;
        private Label entryFeeLabel;
        private TextBox entryFeeValue;
        private Label SelectTeamLabel;
        private ComboBox SelectTeamDropdown;
        private LinkLabel createNewTeamLink;
        private Button AddTeamButton;
        private Button CreatePrizeButton;
        private Label TournamentPlayers;
        private ListBox tournamentPlayersListBox;
        private ListBox prizesListBox;
        private Label prizeLabel;
        private Button deleteSelectedPlayerButton;
        private Button deleteSelectedPrizebutton;
        private Button createTournamentButton;
    }
}