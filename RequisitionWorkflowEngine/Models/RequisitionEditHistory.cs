using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RequisitionWorkflowEngine.Models
{
    public class RequisitionEditHistory
    {
        public long Id { get; set; }
        public string RequisitionCode { get; private set; }
        public string EditedBy { get; private set; }
        public DateTime EditStartDate { get; private set; }
        public DateTime? EditEndDate { get; set; }
        public bool ChangesMade { get; set; }

        public RequisitionEditHistory()
        {

        }

        public RequisitionEditHistory(string rcCode, string editedBy)
        {
            RequisitionCode = rcCode;
            EditedBy = editedBy;
            EditStartDate = DateTime.UtcNow; //if 1.4.0 = DateTime.Now
            ChangesMade = false;
        }
    }
}
