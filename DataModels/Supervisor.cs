using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Permissions;
using System.Text;
using System.Threading.Tasks;

namespace college_events_desktop.DataModels
{
    public class Supervisor
    {

        public int userId { get; set; }
        public string firstName {  get; set; }
        public string lastName {  get; set; }
        public string surName {  get; set; }
        public string email {  get; set; }
        public string phone {  get; set; }
        public List<SVGroupSimpleView> groups { get; set; }
    }
    public class SVGroupSimpleView
    {
        public string name { get; set; }
    }
}
