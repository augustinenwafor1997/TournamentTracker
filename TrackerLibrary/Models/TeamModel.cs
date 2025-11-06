using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TrackerLibrary.Models
{
    public class TeamModel
    {
        // the refrence type needs to be in itialised, we two ways to do that
        // one way is through the constructors
        // the other way isnusing the syntax provided by .net >= 6.0, like we have here
        /// <summary>
        /// Represents the unique identifier of a team
        /// </summary>
        public int Id { get; set; }
        /// <summary>
        /// Used to distinguish this team from the others
        /// </summary>
        public List<PersonModel> TeamMembers { get; set; } = new List<PersonModel>();

        public string? TeamName { get; set; }
    }
}
