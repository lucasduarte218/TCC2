using OnTrack.API.Entities.Companies.Requests;
using OnTrack.API.Entities.Companies.Responses;
using OnTrack.API.Entities.Contracts;
using OnTrack.Application.Entities.Address;
using OnTrack.Application.Entities.Companies;
using OnTrack.Application.Entities.Contracts;

namespace OnTrack.API.Mappers;

public static class CompanyMapper
{
    public static GetCompanyResponse ToResponse(this GetCompanyResultDTO result)
    {
        return new GetCompanyResponse
        {
            CompanyId = result.CompanyId,
            Name = result.Name,
            Cnpj = result.Cnpj,
            Email = result.Email,
            Phone = result.Phone,
            PixKey = result.PixKey,
            SocialMedia = result.SocialMedia,
            Address = result.Address == null ? null : new AddressDTO
            {
                City = result.Address.City,
                Complement = result.Address.Complement,
                District = result.Address.District,
                Latitude = result.Address.Latitude,
                Longitude = result.Address.Longitude,
                Number = result.Address.Number,
                PostalCode = result.Address.PostalCode,
                Reference = result.Address.Reference,
                State = result.Address.State,
                Street = result.Address.Street
            },
            Contract = result.Contract == null ? null : new GetContractResponse
            {
                ContractId = result.Contract.ContractId,
                CompanyId = result.Contract.CompanyId,
                Status = result.Contract.Status,
                BillingPeriod = result.Contract.BillingPeriod,
                BillingType = result.Contract.BillingType,
                FeeAmount = result.Contract.FeeAmount,
                CreatedAt = result.Contract.CreatedAt,
                UpdatedAt = result.Contract.UpdatedAt,
            }
        };
    }
    public static CreateCompanyResponse ToResponse(this CreateCompanyResultDTO result)
    {
        return new CreateCompanyResponse
        {
            CompanyId = result.CompanyId,
            Name = result.Name,
            Cnpj = result.Cnpj,
            Email = result.Email,
            Phone = result.Phone,
            PixKey = result.PixKey,
            SocialMedia = result.SocialMedia,
            Address = result.Address == null ? null : new()
            {
                City = result.Address.City,
                Complement = result.Address.Complement,
                District = result.Address.District,
                Latitude = result.Address.Latitude,
                Longitude = result.Address.Longitude,
                Number = result.Address.Number,
                PostalCode = result.Address.PostalCode,
                Reference = result.Address.Reference,
                State = result.Address.State,
                Street = result.Address.Street
            },
            Contract = new CreateContractResponse
            {
                ContractId = result.Contract.ContractId,
                BillingPeriod = result.Contract.BillingPeriod,
                BillingType = result.Contract.BillingType,
                FeeAmount = result.Contract.FeeAmount,
                Status = result.Contract.Status,
            }
        };
    }
    public static UpdateCompanyResponse ToResponse(this UpdateCompanyResultDTO result)
    {
        return new UpdateCompanyResponse
        {
            Cnpj = result.Cnpj,
            Email = result.Email,
            Phone = result.Phone,
            PixKey = result.PixKey,
            SocialMedia = result.SocialMedia,
        };
    }

    public static QueryCompaniesDTO ToDTO(this GetCompaniesRequest request)
    {
        return new()
        {
            Limit = request.Limit,
            Offset = request.Offset,
            QueryTerm = request.QueryTerm,
            SortBy = request.SortBy,
            SortDirection = request.GetSortDirectionFromRequest(),
            StartDate = request.StartDate,
            EndDate = request.EndDate,
        };
    }

    public static CreateCompanyDTO ToDTO(this CreateCompanyRequest request)
    {
        return new()
        {
            Name = request.Name,
            Cnpj = request.Cnpj,
            Email = request.Email,
            Phone = request.Phone,
            PixKey = request.PixKey,
            SocialMedia = request.SocialMedia,
            Address = request.Address == null ? null : new AddressDTO
            {
                City = request.Address.City,
                Complement = request.Address.Complement,
                District = request.Address.District,
                Latitude = request.Address.Latitude,
                Longitude = request.Address.Longitude,
                Number = request.Address.Number,
                PostalCode = request.Address.PostalCode,
                Reference = request.Address.Reference,
                State = request.Address.State,
                Street = request.Address.Street
            },
            Contract = new CreateContractDTO
            {
                CompanyId = request.Contract.CompanyId,
                ContractId = request.Contract.ContractId,
                BillingPeriod = request.Contract.BillingPeriod,
                BillingType = request.Contract.BillingType,
                FeeAmount = request.Contract.FeeAmount,
            }
        };
    }
    public static UpdateCompanyDTO ToDTO(this UpdateCompanyRequest request)
    {
        return new()
        {
            Cnpj = request.Cnpj,
            Email = request.Email,
            Phone = request.Phone,
            PixKey = request.PixKey,
            SocialMedia = request.SocialMedia,
            Address = request.Address == null ? null : new AddressDTO
            {
                City = request.Address.City,
                Complement = request.Address.Complement,
                District = request.Address.District,
                Latitude = request.Address.Latitude,
                Longitude = request.Address.Longitude,
                Number = request.Address.Number,
                PostalCode = request.Address.PostalCode,
                Reference = request.Address.Reference,
                State = request.Address.State,
                Street = request.Address.Street

            },
            Contract = request.Contract is null ? null : new CreateContractDTO
            {
                ContractId = request.Contract.ContractId,
                CompanyId = request.Contract.CompanyId,
                BillingPeriod = request.Contract.BillingPeriod,
                BillingType = request.Contract.BillingType,
                FeeAmount = request.Contract.FeeAmount,
            }
        };
    }
}