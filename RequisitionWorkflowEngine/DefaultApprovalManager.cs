using RequisitionWorkflowEngine.Configuration;
using RequisitionWorkflowEngine.Interface;
using RequisitionWorkflowEngine.Models;

namespace RequisitionWorkflowEngine
{
    public class DefaultApprovalManager<TRequisition> : ApprovalManager<TRequisition> where TRequisition : RequisitionDetail
    {
        public DefaultApprovalManager(IApprovalStore<TRequisition> approvalStore,
            IUserIdentityContext userIdentityContext,
            ApprovalConfiguration<TRequisition> configuration) : base(approvalStore, userIdentityContext, configuration)
        {
        }
    }
}
