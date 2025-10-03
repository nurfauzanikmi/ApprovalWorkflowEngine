using RequisitionWorkflowEngine.Enum;

namespace RequisitionWorkflowEngine.Models
{
    public abstract class RequisitionDetail
    {
        public long Id { get; private set; }
        public string RequisitionCode { get; set; }
        public int ApprovalLevelNeeded { get; private set; }
        public int ApprovalLevel { get; private set; } = 1;
        public RequisitionStatus RequisitionStatus { get; private set; }
        public string CreatedBy { get; private set; }
        public DateTime CreatedDate { get; private set; }
        public string EditedBy { get; private set; }
        public DateTime? EditedDate { get; private set; }
        internal void MarkComplete(int? approvalLevel = null)
        {
            if (approvalLevel.HasValue)
            {
                this.ApprovalLevel = approvalLevel.Value;
            }
            ChangeApprovalStatus(RequisitionStatus.Completed);
        }

        internal void MarkInProgress()
        {
            ChangeApprovalStatus(RequisitionStatus.InProgress);
        }

        private void ChangeApprovalStatus(RequisitionStatus newStatus)
        {
            if (this.RequisitionStatus != newStatus)
            {
                this.RequisitionStatus = newStatus;
            }
        }

        public bool IsComplete()
        {
            return this.RequisitionStatus == RequisitionStatus.Completed;
        }

        public bool IsInProgress()
        {
            return this.RequisitionStatus == RequisitionStatus.InProgress;
        }

        public bool IsNew()
        {
            return this.RequisitionStatus == RequisitionStatus.New;
        }
        internal void IncreaseApprovalLevel()
        {
            this.ApprovalLevel++;
        }
        internal void SetApprovalLevel(int approvalLevel)
        {
            this.ApprovalLevel = approvalLevel;
        }

        internal void SetApprovalLevelNeeded(int approvalLevelNeeded)
        {
            this.ApprovalLevelNeeded = approvalLevelNeeded;
        }

        public void InitialiseMetadata(string userName, int approvalLevelNeeded)
        {
            this.ApprovalLevelNeeded = approvalLevelNeeded;
            this.ApprovalLevel = 1;
            this.CreatedDate = DateTime.UtcNow;
            this.CreatedBy = userName;
            this.RequisitionStatus = RequisitionStatus.New;
        }

        public void ModifyRequisition(string userName)
        {
            this.EditedBy = userName;
            this.EditedDate = DateTime.UtcNow;
        }
    }
}
