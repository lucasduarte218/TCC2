using AutoMapper;
using OnTrack.API.Entities.Financial.Requests;
using OnTrack.API.Entities.Financial.Responses;
using OnTrack.API.Extensions;
using OnTrack.Application.Entities.Financial;
using OnTrack.Domain.Enums;

namespace OnTrack.API.Mapping.Profiles;

public class FinancialProfile : Profile
{
    public FinancialProfile()
    {
        // Financial Entries mappings
        CreateMap<QueryFinancialEntriesRequest, QueryFinancialEntriesDTO>()
            .ForMember(dest => dest.Types, opt => opt.MapFrom(src => src.Type.ParseEnumToList<EntryType>(',')))
            .ForMember(dest => dest.SubTypes, opt => opt.MapFrom(src => src.SubType.ParseEnumToList<EntrySubType>(',')))
            .ForMember(dest => dest.Statuses, opt => opt.MapFrom(src => src.Status.ParseEnumToList<FinancialEntryStatus>(',')));

        CreateMap<QueryFinancialEntriesResultDTO, QueryFinancialEntriesResponse>();

        // Company Balance mappings
        CreateMap<QueryCompanyBalanceRequest, QueryCompanyBalanceDTO>();
        CreateMap<QueryCompanyBalanceResultDTO, QueryCompanyBalanceResponse>();

        // Invoice mappings
        CreateMap<CreateInvoiceRequest, CreateInvoiceDTO>();
        CreateMap<CreateInvoiceResultDTO, CreateInvoiceResponse>();

        // Query Invoices mappings
        CreateMap<QueryInvoicesRequest, QueryInvoicesDTO>()
            .ForMember(dest => dest.Statuses, opt => opt.MapFrom(src => src.Statuses.ParseEnumToList<InvoiceStatus>(',')));

        CreateMap<QueryInvoicesResultDTO, QueryInvoicesResponse>();

        // Invoice Payment mappings
        CreateMap<CreateInvoicePaymentRequest, CreateInvoicePaymentDTO>();
        CreateMap<CreateInvoicePaymentResultDTO, CreateInvoicePaymentResponse>();

        // Invoice Details mappings
        CreateMap<GetInvoiceDetailsResultDTO, GetInvoiceDetailsResponse>();
        CreateMap<GetInvoicePaymentResultDTO, GetInvoicePaymentResponse>();

        // Invoice Cancellation mappings
        CreateMap<CancelInvoiceResultDTO, CancelInvoiceResponse>();
        
        // Manual Financial Entry mappings
        CreateMap<CreateManualFinancialEntryRequest, CreateManualFinancialEntryDTO>();
        CreateMap<CreateManualFinancialEntryResultDTO, CreateManualFinancialEntryResponse>();
    }
}