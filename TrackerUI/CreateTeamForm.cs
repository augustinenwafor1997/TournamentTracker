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
    public partial class CreateTeamForm : Form
    {
        private ITeamRequester callingForm;
        private List<PersonModel> availableTeamMembers = GlobalConfig.Connection.GetAllPersons();
        private List<PersonModel> selectedTeamMembers = new List<PersonModel>();

        private void WireUp()
        {
            SelectTeamMemberDropdown.DataSource = null;
            SelectTeamMemberDropdown.DataSource = availableTeamMembers;
            SelectTeamMemberDropdown.DisplayMember = "FullName"; // we need to figure out what kind of attribute is needed to siplay within the dropdown

            teamMembersListBox.DataSource = null;
            teamMembersListBox.DataSource = selectedTeamMembers;
            teamMembersListBox.DisplayMember = "FullName";
        }

        private void CreateSampleData()
        {
            availableTeamMembers.Add(new PersonModel { FirstName = "John", LastName = "Wang" });
            availableTeamMembers.Add(new PersonModel { FirstName = "Jessie", LastName = "Jin" });

            selectedTeamMembers.Add(new PersonModel { FirstName = "Gene", LastName = "Wang" });
            selectedTeamMembers.Add(new PersonModel { FirstName = "David", LastName = "Wang" });

        }
        public CreateTeamForm(ITeamRequester caller)
        {
            InitializeComponent();
            //  CreateSampleData();
            callingForm = caller;
            WireUp();
            
        }

        private void CreateTeamForm_Load(object sender, EventArgs e)
        {

        }

        private void addNewMemberGroupBox_Enter(object sender, EventArgs e)
        {

        }

        private void createMemberButton_Click(object sender, EventArgs e)
        {
            if (validateForm())
            {
                // create a PersonModel and fill alll the fields
                // save PersonModel back to database
                //
                PersonModel p = new PersonModel();
                p.FirstName = firstNameValue.Text;
                p.LastName = lastNameValue.Text;
                p.EmailAddress = emailValue.Text;
                p.CellphoneNumber = cellphoneValue.Text;

                p = GlobalConfig.Connection.CreatePerson(p);

                // add a new member into our listbox
                selectedTeamMembers.Add(p);

                WireUp();

                firstNameValue.Text = "";
                lastNameValue.Text = "";
                emailValue.Text = "";
                cellphoneValue.Text = "";
            }
            else
            {
                MessageBox.Show("Please fill in all the fields");
            }
        }

        private bool validateForm()
        {
            if (firstNameValue.Text.Length == 0) { return false; }
            if (lastNameValue.Text.Length == 0) { return false; }
            if (emailValue.Text.Length == 0) { return false; }
            if (cellphoneValue.Text.Length == 0) { return false; }
            return true;
        }

        private void AddMemberButton_Click(object sender, EventArgs e)
        {
            PersonModel p = (PersonModel)SelectTeamMemberDropdown.SelectedItem;

            if (p != null)
            {
                availableTeamMembers.Remove(p);
                selectedTeamMembers.Add(p);

                WireUp();
            }
        }

        private void deleteSelectedMemberButton_Click(object sender, EventArgs e)
        {
            PersonModel p = (PersonModel)teamMembersListBox.SelectedItem;

            if (p != null)
            {
                selectedTeamMembers.Remove(p);
                availableTeamMembers.Add(p);

                WireUp();
            }
        }

        private void createTeamButton_Click(object sender, EventArgs e)
        {
            // TODO - we need to fill up two tables on the database. We need to fill up Team table first,
            // then get the team id. After that, fill the team members with team id to teamMember table.
            TeamModel t = new TeamModel();

            t.TeamName = teamNameValue.Text;

            t.TeamMembers = selectedTeamMembers;

            GlobalConfig.Connection.CreateTeam(t);

            callingForm.TeamComplete(t);
            this.Close();

            // TODO - If we are not closing this form after creation, reset the form

        }
    }
}
