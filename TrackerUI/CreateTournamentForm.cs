using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using TrackerLibrary;
using TrackerLibrary.Models;

namespace TrackerUI
{
    public partial class CreateTournamentForm : Form, IPrizeRequester, ITeamRequester
    {
        List<TeamModel> availableTeams = GlobalConfig.Connection.GetTeam_All();

        List<TeamModel> selectedTeams = new List<TeamModel>();

        List<PrizeModel> selectedPrizes = new List<PrizeModel>();

        private void WireUp()
        {
            SelectTeamDropdown.DataSource = null;
            SelectTeamDropdown.DataSource = availableTeams;
            SelectTeamDropdown.DisplayMember = "TeamName";

            tournamentPlayersListBox.DataSource = null;
            tournamentPlayersListBox.DataSource = selectedTeams;
            tournamentPlayersListBox.DisplayMember = "TeamName";

            prizesListBox.DataSource = null;
            prizesListBox.DataSource = selectedPrizes;
            prizesListBox.DisplayMember = "PlaceName";
        }

        public CreateTournamentForm()
        {
            InitializeComponent();
            WireUp();
        }

        private void TournamentName_Click(object sender, EventArgs e)
        {
            // Do nothing or add your logic
        }

        private void linkLabel1_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            // call the create team form
            CreateTeamForm frm = new CreateTeamForm(this);
            frm.Show();
        }

        private void label3_Click(object sender, EventArgs e)
        {
            // Do nothing or add your logic
        }

        private void CreateTournamentForm_Load(object sender, EventArgs e)
        {
            // Do nothing or add your logic
        }

        private void AddTeamButton_Click(object sender, EventArgs e)
        {
            TeamModel team = SelectTeamDropdown.SelectedItem as TeamModel;
            if (team != null)
            {
                availableTeams.Remove(team);
                selectedTeams.Add(team);
                WireUp();
            }
        }

        private void CreatePrizeButton_Click(object sender, EventArgs e)
        {
            CreatePrizeForm frm = new CreatePrizeForm(this);
            frm.Show();

            // Get back from the form a prize model
            // Take the prize model and put it into our list of selected prizes
        }

        public void PrizeComplete(PrizeModel model)
        {
            // Get back from the form a prize model
            // Take the prize model and put it into our list of selected prizes
            selectedPrizes.Add(model);
            WireUp();
        }

        public void TeamComplete(TeamModel model)
        {
            selectedTeams.Add(model);
            WireUp();

        }

        private void deleteSelectedPlayerButton_Click(object sender, EventArgs e)
        {
            TeamModel team = tournamentPlayersListBox.SelectedItem as TeamModel;
            if (team != null)
            {
                selectedTeams.Remove(team);
                availableTeams.Add(team);
                WireUp();
            }
        }

        private void deleteSelectedPrizebutton_Click(object sender, EventArgs e)
        {
            PrizeModel prize = prizesListBox.SelectedItem as PrizeModel;
            if (prize != null)
            {
                selectedPrizes.Remove(prize);
                WireUp();
            }

        }

        private void createTournamentButton_Click(object sender, EventArgs e)
        {
            // Validate data
            decimal fee = 0;
            bool feeAcceptable = decimal.TryParse(entryFeeValue.Text, out fee);
            if (!feeAcceptable)
            {
                MessageBox.Show("You need to enter a valid Entry Fee.", "Invalid Fee",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            // Create Tournament model
            TournamentModel tm = new TournamentModel();
            tm.TournamentName = TournamentNameValue.Text;
            tm.EntryFee = fee;
            tm.Prizes = selectedPrizes;
            tm.EnteredTeams = selectedTeams;

            // Wire up matchups
            TournamentLogic.CreateRounds(tm);

            // Create Tournament entry
            GlobalConfig.Connection.CreateTournament(tm);
        }

        private void EntryFeeValue_TextChanged(object sender, EventArgs e)
        {

        }
    }
}
