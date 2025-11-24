using Microsoft.Extensions.DependencyInjection;
using OnTrack.Application.Interfaces.Authentication;
using OnTrack.Application.Interfaces.Financial;
using OnTrack.Application.Interfaces.Mapping;
using OnTrack.Application.Interfaces.Messaging;
using OnTrack.Application.Interfaces.Services;
using OnTrack.Application.Interfaces.UseCases.Companies;
using OnTrack.Application.Interfaces.UseCases.Contracts;
using OnTrack.Application.Interfaces.UseCases.DeliveryWindows;
using OnTrack.Application.Interfaces.UseCases.Financial;
using OnTrack.Application.Interfaces.UseCases.Orders;
using OnTrack.Application.Interfaces.UseCases.Regions;
using OnTrack.Application.Interfaces.UseCases.Shipments;
using OnTrack.Application.Interfaces.UseCases.Users;
using OnTrack.Application.Repository;
using OnTrack.Application.Services;
using OnTrack.Application.UseCases.Companies;
using OnTrack.Application.UseCases.Contracts;
using OnTrack.Application.UseCases.DeliveryWindows;
using OnTrack.Application.UseCases.Financial;
using OnTrack.Application.UseCases.Orders;
using OnTrack.Application.UseCases.Regions;
using OnTrack.Application.UseCases.Shipments;
using OnTrack.Application.UseCases.Users;
using OnTrack.Infrastructure.Exporting.PDF;
using OnTrack.Infrastructure.Integration;
using OnTrack.Infrastructure.Persistence;
using OnTrack.Infrastructure.Services;

namespace OnTrack.CrossCutting
{
    public static class ServicesConfiguration
    {
        public static IServiceCollection AddServiceInjection(this IServiceCollection services)
        {
            services.AddScoped<IUsersService, UserService>();
            services.AddScoped<IDeliveryWindowService, DeliveryWindowService>();
            services.AddScoped<IAuthService, AuthService>();
            services.AddScoped<IFinancialService, FinancialService>();
            services.AddScoped<IContractBillingService, ContractBillingService>();
            services.AddScoped<IDataContext, DataContext>();
            services.AddScoped<IMapService, GoogleMapService>();
            services.AddScoped<IExternalRequestService, ExternalRequestService>();
            services.AddScoped<IUserEmailService, MailTrapEmailService>();
            services.AddSingleton<IInvoicePeriodCalculator, InvoicePeriodCalculator>();
            services.AddScoped<IInvoiceExporter, PdfInvoiceExporter>();

            services.AddScoped<ICreateDeliveryWindowUseCase, CreateDeliveryWindowUseCase>();
            services.AddScoped<IStartDeliveryWindowUseCase, StartDeliveryWindowUseCase>();
            services.AddScoped<IDeleteDeliveryWindowUseCase, DeleteDeliveryWindowUseCase>();
            services.AddScoped<IAssignShipmentsUseCase, AssignShipmentsUseCase>();
            services.AddScoped<IUpdateDeliveryWindowUseCase, UpdateDeliveryWindowUseCase>();
            services.AddScoped<IQueryDeliveryWindowUseCase, QueryDeliveryWindowUseCase>();
            services.AddScoped<IGetDeliveryWindowUseCase, GetDeliveryWindowUseCase>();
            services.AddScoped<IGetActiveDeliveryWindowUseCase, GetActiveDeliveryWindowUseCase>();

            services.AddScoped<IStartShipmentUseCase, StartShipmentUseCase>();
            services.AddScoped<ICompleteShipmentUseCase, CompleteShipmentUseCase>();

            services.AddScoped<ICreateOrderUseCase, CreateOrderUseCase>();
            services.AddScoped<IGetOrderUseCase, GetOrderUseCase>();
            services.AddScoped<IQueryOrdersUseCase, QueryOrdersUseCase>();
            services.AddScoped<IDeleteOrderUseCase, DeleteOrderUseCase>();
            services.AddScoped<ICancelOrderUseCase, CancelOrderUseCase>();

            services.AddScoped<IQueryFinancialEntriesUseCase, QueryFinancialEntriesUseCase>();
            services.AddScoped<IGetCompanyBalanceUseCase, GetCompanyBalanceUseCase>();
            services.AddScoped<IQueryCompanyBalanceUseCase, QueryCompanyBalanceUseCase>();
            services.AddScoped<ICreateInvoiceUseCase, CreateInvoiceUseCase>();
            services.AddScoped<ICreateInvoicePaymentUseCase, CreateInvoicePaymentUseCase>();
            services.AddScoped<ICancelInvoiceUseCase, CancelInvoiceUseCase>();
            services.AddScoped<IQueryInvoicesUseCase, QueryInvoicesUseCase>();
            services.AddScoped<IGetInvoiceDetailsUseCase, GetInvoiceDetailsUseCase>();
            services.AddScoped<IExportInvoicesToPdfUseCase, ExportInvoicesToPdfUseCase>();
            services.AddScoped<ICreateManualFinancialEntryUseCase, CreateManualFinancialEntryUseCase>();

            services.AddScoped<IGetAvailableAssigmentsUseCase, GetAvailableAssignmentsUseCase>();

            services.AddScoped<ICreateUserUseCase, CreateUserUseCase>();
            services.AddScoped<IResetPasswordUseCase, ResetPasswordUseCase>();
            services.AddScoped<IRequestPasswordResetUseCase, RequestPasswordResetUseCase>();
            services.AddScoped<IActivateUserUseCase, ActivateUserUseCase>();

            services.AddScoped<IQueryRegionsUseCase, QueryRegionsUseCase>();
            services.AddScoped<IRegionManipulationUseCase, RegionManipulationUseCase>();

            services.AddScoped<ICreateCompanyUseCase, CreateCompanyUseCase>();
            services.AddScoped<IUpdateCompanyUseCase, UpdateCompanyUseCase>();
            services.AddScoped<IGetCompanyUseCase, GetCompanyUseCase>();
            services.AddScoped<IQueryCompaniesUseCase, QueryCompaniesUseCase>();
            services.AddScoped<IDeleteCompanyUseCase, DeleteCompanyUseCase>();

            services.AddScoped<IQueryContractsUseCase, QueryContractsUseCase>();
            services.AddScoped<IGetActiveContractUseCase, GetActiveContractUseCase>();

            return services;
        }
    }
}
