using RequisitionWorkflowEngine.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RequisitionWorkflowEngine.Configuration
{
    public class ApprovalConfiguration<TRequisition> where TRequisition : RequisitionDetail
    {
        public string Module { get; set; }
        public bool IsLocked { get; set; } = false;
        public int MaxLevelRequired { get; set; }
        public bool AllowedToBypassLowerApprovalLevel { get; set; } = true;
        public bool CanRejectSelfRequisition { get; set; } = true;
        public int EditTimeOutInMinutes { get; set; } = 10;

        //// Use to get the value not for set from startup
        //public bool MarkToSendNotification { get; set; } = false;
        //public string L1ApproverUsername { get; set; }
    }
}
