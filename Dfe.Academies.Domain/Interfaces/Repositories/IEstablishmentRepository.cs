using Dfe.Academies.Domain.Establishment;

namespace Dfe.Academies.Domain.Interfaces.Repositories
{
    public interface IEstablishmentRepository
    {
        Task<Establishment.Establishment?> GetEstablishmentByUkprn(string ukprn, CancellationToken cancellationToken);
        Task<Establishment.Establishment?> GetEstablishmentByUrn(string urn, CancellationToken cancellationToken);
        Task<List<Establishment.Establishment>> Search(string name, string ukPrn,
         string urn, bool? excludeClosed, bool? matchAny, CancellationToken cancellationToken);
        Task<List<Establishment.Establishment>> SearchByNameStartsWith(string name, bool? excludeClosed, CancellationToken cancellationToken);
        
        Task<IEnumerable<int>> GetURNsByRegion(string[] regions, CancellationToken cancellationToken);
        Task<List<Establishment.Establishment>> GetByTrust(long? trustId, CancellationToken cancellationToken);
        Task<List<Establishment.Establishment>> GetByUrns(int[] Urns, CancellationToken cancellationToken);
        Task<List<Establishment.Establishment>> GetByUkprns(string[] Urns, CancellationToken cancellationToken);
        MisEstablishment? GetMisEstablishmentByURN(int? urn);
        EducationEstablishmentLink? GetEducationEstablishmentLinksByURN(long? urn);
        ReportCardFullInspection? GetOfstedReportCardsByURN(int? urn);
        Task<Diocese?> GetDioceseByCode(string code, CancellationToken cancellationToken);
        Task<(IEnumerable<Diocese> dioceses, int recordCount)> SearchDioceses(string name, string code, CancellationToken cancellationToken);
        Task<string?> GetTrustNameByEstablishmentUrn(int? urn);
        FurtherEducationEstablishment? GetFurtherEducationEstablishmentByUrn(int? urn);
        Task<Dictionary<int, MisEstablishment>> GetMisEstablishmentsByUrns(IReadOnlyCollection<int> urns, CancellationToken cancellationToken);
        Task<Dictionary<long, EducationEstablishmentLink>> GetEducationEstablishmentLinksByIds(IReadOnlyCollection<long> ids, CancellationToken cancellationToken);
        Task<Dictionary<int, FurtherEducationEstablishment>> GetFurtherEducationEstablishmentsByUrns(IReadOnlyCollection<int> urns, CancellationToken cancellationToken);
        Task<Dictionary<int, string?>> GetTrustNamesByEstablishmentUrns(IReadOnlyCollection<int> urns, CancellationToken cancellationToken);
        Task<List<Establishment.Establishment>> GetByLocalAuthority(string laCode, CancellationToken cancellationToken);
    }
}
