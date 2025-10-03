using Microsoft.Extensions.DependencyInjection;
using RequisitionWorkflowEngine.Configuration;
using RequisitionWorkflowEngine.Interface;
using RequisitionWorkflowEngine.Models;

namespace RequisitionWorkflowEngine.DependencyInjection
{
    public static class ApprovalWorkflowEngineExtensions
    {
        public static ApprovalWorkflowEngineControlBuilder AddDefaultApprovalManager<TRequisition>(this IServiceCollection services) where TRequisition : RequisitionDetail
        {
            services.AddScoped<ApprovalManager<TRequisition>, DefaultApprovalManager<TRequisition>>();
            return new ApprovalWorkflowEngineControlBuilder(services);
        }

        public static ApprovalWorkflowEngineControlBuilder AddCustomApprovalManager<TManager, TRequisition>(this IServiceCollection services)
            where TManager : ApprovalManager<TRequisition>
            where TRequisition : RequisitionDetail
        {
            services.AddScoped<ApprovalManager<TRequisition>, TManager>();
            return new ApprovalWorkflowEngineControlBuilder(services);
        }

        public static ApprovalWorkflowEngineControlBuilder ConfigureApprovalWorkflowEngine<TRequisition>(this ApprovalWorkflowEngineControlBuilder builder,
            Action<ApprovalConfiguration<TRequisition>> approvalConfiguration = null)
            where TRequisition : RequisitionDetail
        {
            var config = new ApprovalConfiguration<TRequisition>();
            approvalConfiguration?.Invoke(config);

            builder.Services.AddSingleton(config);

            return builder;
        }

        public static ApprovalWorkflowEngineControlBuilder AddUserIdentityContext<TIUserIdentityContextImplementation>(this ApprovalWorkflowEngineControlBuilder builder)
            where TIUserIdentityContextImplementation : class, IUserIdentityContext
        {
            builder.Services.AddScoped<IUserIdentityContext, TIUserIdentityContextImplementation>();
            return builder;
        }

        public static ApprovalWorkflowEngineControlBuilder AddApprovalStore<TRequisition, TIApprovalStoreImplementation>(this ApprovalWorkflowEngineControlBuilder builder)
            where TIApprovalStoreImplementation : class, IApprovalStore<TRequisition>
            where TRequisition : RequisitionDetail
        {
            builder.Services.AddScoped<IApprovalStore<TRequisition>, TIApprovalStoreImplementation>();
            return builder;
        }
    }
}
