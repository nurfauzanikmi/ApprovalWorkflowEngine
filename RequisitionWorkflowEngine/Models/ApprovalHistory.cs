using RequisitionWorkflowEngine.Enum;

namespace RequisitionWorkflowEngine.Models
{
    public class ApprovalHistory<TRequisition> where TRequisition : RequisitionDetail
    {
        public long Id { get; private set; }
        public string RequisitionCode { get; private set; }
        public int ApprovalLevel { get; private set; }
        public ApprovalStatus ApprovalStatus { get; private set; }
        public DateTime CreatedDate { get; private set; }
        public string ApproveBy { get; private set; }
        public string Remarks { get; set; }
        public ApprovalHistory() { }

        internal ApprovalHistory(TRequisition requisition, ApprovalStatus status, User user)
        {
            RequisitionCode = requisition.RequisitionCode;
            ApprovalLevel = user.Level;
            ApprovalStatus = status;
            CreatedDate = DateTime.UtcNow; //if 1.4.0 = DateTime.Now
            ApproveBy = user.Username;
        }

        internal ApprovalHistory(ApprovalHistory<TRequisition> approvalHistory, int level)
        {
            RequisitionCode = approvalHistory.RequisitionCode;
            ApprovalLevel = level;
            ApprovalStatus = approvalHistory.ApprovalStatus;
            CreatedDate = approvalHistory.CreatedDate;
            ApproveBy = approvalHistory.ApproveBy;
        }
    }
}
