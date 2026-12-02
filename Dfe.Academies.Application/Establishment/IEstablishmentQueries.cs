using GovUK.Dfe.CoreLibs.Contracts.Academies.V4.Establishments;

namespace Dfe.Academies.Application.Establishment
{
    public interface IEstablishmentQueries
    {
        Task<EstablishmentDto?> GetByUkprn(string ukprn, CancellationToken cancellationToken);
        Task<EstablishmentDto?> GetByUrn(string urn, CancellationToken cancellationToken);
        Task<(List<EstablishmentDto>, int)> Search(string name, string ukPrn, string urn, bool? excludeClosed, bool? matchAny, CancellationToken cancellationToken);
        
        Task<(List<EstablishmentDto>, int)> SearchByNameStartsWith(string name, bool? excludeClosed,CancellationToken cancellationToken);
        Task<IEnumerable<int>> GetURNsByRegion(string[] regions, CancellationToken cancellationToken);
        Task<List<EstablishmentDto>> GetByUrns(int[] Urns, CancellationToken cancellationToken);
        Task<List<EstablishmentDto>> GetByUkprns(string[] Ukprns, CancellationToken cancellationToken);
        Task<List<EstablishmentDto>> GetByTrust(string trustUkprn, CancellationToken cancellationToken);
        Task<List<EstablishmentDto>> GetByTrustReferenceNumber(string trustReferenceNumber, CancellationToken cancellationToken);
        Task<List<EstablishmentDto>> GetByLocalAuthority(string laCode, CancellationToken cancellationToken);
    }
}
