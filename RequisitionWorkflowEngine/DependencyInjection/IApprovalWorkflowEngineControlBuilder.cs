using Microsoft.Extensions.DependencyInjection;

namespace RequisitionWorkflowEngine.DependencyInjection
{
    public interface IApprovalWorkflowEngineControlBuilder
    {
        IServiceCollection Services { get; }
    }
}
