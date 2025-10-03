using RequisitionWorkflowEngine.Models;
using RequisitionWorkflowEngine.Interface;

namespace RequisitionWorkflowEngine
{
    public class ChangeRequisitionStatus<TRequisition> where TRequisition : RequisitionDetail
    {
        public IApprovalStore<TRequisition> ApprovalStore { get; }

        public ChangeRequisitionStatus(IApprovalStore<TRequisition> approvalStore)
        {
            ApprovalStore = approvalStore;
        }

        public async Task<TRequisition> MarkCompleteAsync(TRequisition requisition)
        {
            requisition.MarkComplete();
            await this.ApprovalStore.SaveRequisitionDetailsAsync();
            return requisition;
        }

        public async Task<TRequisition> MarkInProgressAsync(TRequisition requisition)
        {
            requisition.MarkInProgress();
            await this.ApprovalStore.SaveRequisitionDetailsAsync();
            return requisition;
        }



    }
}
