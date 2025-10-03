using RequisitionWorkflowEngine.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RequisitionWorkflowEngine.Interface
{
    public interface IApprovalStore<TRequisition> where TRequisition : RequisitionDetail
    {
        Task<TRequisition> FindRequisitionByRequisitionCodeAsync(string requisitionCode);
        //Task<TRequisition> FindRequisitionBySalesRequisitionCodeAsync(string requisitionCode);
        //Task<TRequisition> FindRequisitionBySupplyRequisitionCodeAsync(string requisitionCode);
        Task<TRequisition> NewRequisitionAsync(TRequisition requisition);
        Task<TRequisition> UpdateRequisitionAsync(TRequisition requisition);
        Task SaveRequisitionDetailsAsync();

        Task<IReadOnlyList<ApprovalHistory<TRequisition>>> FindHistoryByCodeAsync(string requisitionCode);
        Task<ApprovalHistory<TRequisition>> NewApprovalHistoryAsync(ApprovalHistory<TRequisition> approvalHistory);
        Task<ApprovalHistory<TRequisition>> RemoveApprovalHistoryAsync(ApprovalHistory<TRequisition> approvalHistory);
        Task SaveHistoryAsync();

        Task<RequisitionEditHistory> NewRequisitionEditHistoryAsync(RequisitionEditHistory editHistory);
        Task<IReadOnlyList<RequisitionEditHistory>> FindRequisitionEditHistoryByCodeAsync(string requisitionCode);
        Task<RequisitionEditHistory> FindLatestRequisitionEditHistoryByCodeAsync(string requisitionCode);
        Task<RequisitionEditHistory> UpdateRequisitionEditHistoryAsync(RequisitionEditHistory editHistory);
        Task<IReadOnlyList<string>> FindRequisitionEditedByHistoryAsync(string requisitionCode);
        Task SaveRequisitionEditHistoryAsync();

    }
}
