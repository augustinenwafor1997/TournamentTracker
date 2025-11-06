using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TrackerLibrary.Models
{
    public class MatchupModel
    {
        /// <summary>
        /// Represents the unique identifier for the matchup
        /// </summary>
        public int Id { get; set; }
        /// <summary>
        /// Represents the two teams that will compete each other
        /// </summary>
        public List<MatchupEntryModel> Entries { get; set; } = new List<MatchupEntryModel>();
        /// <summary>
        /// The id of the winner team or player
        /// </summary>
        public int WinnerId { get; set; }
        /// <summary>
        /// Represents the winner tam or winner player
        /// </summary>
        public TeamModel Winner { get; set; } = new TeamModel();
        /// <summary>
        /// Represents the current round
        /// </summary>
        public int MatchupRound { get; set; }
    }
}
