using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

// Add the following using directive if TeamModel is defined in TrackerLibrary.Models
using TrackerLibrary.Models;

namespace TrackerLibrary
{
    public interface ITeamRequester
    {
        void TeamComplete(TeamModel model);
    }
}
