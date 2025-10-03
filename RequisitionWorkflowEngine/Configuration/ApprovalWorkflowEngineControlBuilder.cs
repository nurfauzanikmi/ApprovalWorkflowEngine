using Microsoft.Extensions.DependencyInjection;
using RequisitionWorkflowEngine.Interface;
using RequisitionWorkflowEngine.Models;

namespace RequisitionWorkflowEngine.Configuration
{
    // If we separate the service collection from the builder - IApprovalWorkflowEngineControlBuilder.
    //public class ApprovalWorkflowEngineControlBuilder : IApprovalWorkflowEngineControlBuilder
    public class ApprovalWorkflowEngineControlBuilder
    {
        public ApprovalWorkflowEngineControlBuilder(IServiceCollection services)
        {
            Services = services ?? throw new ArgumentNullException(nameof(services));
        }

        public IServiceCollection Services { get; }

        public ApprovalWorkflowEngineControlBuilder UseApprovalStore<TRequistion, TStore>()
            where TRequistion : RequisitionDetail
            where TStore : class, IApprovalStore<TRequistion>
        {
            this.Services.AddScoped<IApprovalStore<TRequistion>, TStore>();
            return this;
        }
    }
}
