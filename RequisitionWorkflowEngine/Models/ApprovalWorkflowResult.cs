using RequisitionWorkflowEngine.Enum;

namespace RequisitionWorkflowEngine.Models
{
    public sealed class ApprovalWorkflowResult
    {
        public int ApprovalLevel { get; set; }
        public ApprovalStatus ApprovalStatus { get; set; }
        public RequisitionStatus RequisitionStatus { get; set; }

        public Exception Exception { get; set; } = null;
        public string Error { get; private set; } = "";

        public ApprovalWorkflowResult(ApprovalStatus approvalStatus, RequisitionStatus requisitionStatus)
        {
            this.ApprovalStatus = approvalStatus;
            this.RequisitionStatus = requisitionStatus;
        }

        public ApprovalWorkflowResult(Exception exception)
        {
            this.Exception = exception;
            this.Error = exception.Message;
        }

        public bool IsFailure()
        {
            return Exception != null;
        }
    }
}
