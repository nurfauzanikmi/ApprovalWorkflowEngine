namespace RequisitionWorkflowEngine.Models
{
    public sealed class RequisitionEditResult<TRequisition> where TRequisition : RequisitionDetail
    {
        public TRequisition Requisition { get; set; }
        public bool IsLocked { get; set; }
        public string LockedBy { get; set; }
        public DateTime? LockedSince { get; set; }
        public bool IsSuccess { get; set; } = true;

        public Exception Exception { get; set; } = null;
        public string Error { get; private set; } = "";

        public RequisitionEditResult(TRequisition Requisition, RequisitionEditHistory requisitionEdit)
        {
            this.Requisition = Requisition;
            SetEditDetails(requisitionEdit);
            this.IsSuccess = true;
        }

        public RequisitionEditResult(Exception exception)
        {
            this.Exception = exception;
            this.Error = exception.Message;
            this.IsSuccess = false;
        }

        public bool IsFailure()
        {
            return Exception != null;
        }

        internal void SetEditDetails(RequisitionEditHistory requisitionEdit)
        {
            if (requisitionEdit != null)
            {
                this.IsLocked = true;
                this.LockedBy = requisitionEdit.EditedBy;
                this.LockedSince = requisitionEdit.EditStartDate;
            }
            else
            {
                this.IsLocked = false;
            }
        }
    }
}
