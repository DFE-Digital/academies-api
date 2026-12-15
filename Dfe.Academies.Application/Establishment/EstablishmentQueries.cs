using Dfe.Academies.Domain.Interfaces.Repositories;
using GovUK.Dfe.CoreLibs.Contracts.Academies.V4.Establishments;

namespace Dfe.Academies.Application.Establishment
{
    public class EstablishmentQueries : IEstablishmentQueries
    {
        private readonly IEstablishmentRepository _establishmentRepository;
        private readonly ITrustRepository _trustRepository;
        private readonly ICensusDataRepository _censusDataRepository;

        public EstablishmentQueries(IEstablishmentRepository establishmentRepository, ITrustRepository trustRepository, ICensusDataRepository censusDataRepository)
        {
            _establishmentRepository = establishmentRepository;
            _trustRepository = trustRepository;
            _censusDataRepository = censusDataRepository;
        }

        public async Task<EstablishmentDto?> GetByUkprn(string ukprn, CancellationToken cancellationToken)
        {
            var establishment = await _establishmentRepository.GetEstablishmentByUkprn(ukprn, cancellationToken);

            if (establishment == null)
            {
                return null;
            }

            return MapToEstablishmentDto(establishment);
        }

        public async Task<EstablishmentDto?> GetByUrn(string urn, CancellationToken cancellationToken)
        {
            var establishment = await _establishmentRepository.GetEstablishmentByUrn(urn, cancellationToken);

            if (establishment == null)
            {
                return null;
            }

            return MapToEstablishmentDto(establishment);
        }

        public async Task<(List<EstablishmentDto>, int)> Search(string name, string ukPrn, string urn, bool? excludeClosed, bool? matchAny, CancellationToken cancellationToken)
        {
            var establishments = await _establishmentRepository.Search(name, ukPrn, urn, excludeClosed, matchAny, cancellationToken);

            return (establishments.Select(x => MapToEstablishmentDto(x)).ToList(), establishments.Count);
        }

        public async Task<(List<EstablishmentDto>, int)> SearchByNameStartsWith(string name, bool? excludeClosed, CancellationToken cancellationToken)
        {
            var establishments = await _establishmentRepository.SearchByNameStartsWith(name, excludeClosed,  cancellationToken);

            return (establishments.Select(x => MapToEstablishmentDto(x)).ToList(), establishments.Count);
        }

        public async Task<IEnumerable<int>> GetURNsByRegion(string[] regions, CancellationToken cancellationToken)
        {
            var urns = await _establishmentRepository.GetURNsByRegion(regions, cancellationToken);

            return urns;
        }

        public async Task<List<EstablishmentDto>> GetByTrust(string trustUkprn, CancellationToken cancellationToken)
        {
            var trust = await _trustRepository.GetTrustByUkprn(trustUkprn, cancellationToken);

            if (trust == null)
            {
                return new List<EstablishmentDto>();
            }

            var establishments = await _establishmentRepository.GetByTrust(trust.SK, cancellationToken).ConfigureAwait(false);
            return establishments.Select(x => MapToEstablishmentDto(x)).ToList();
        }
        
        public async Task<List<EstablishmentDto>> GetByTrustReferenceNumber(string trustReferenceNumber, CancellationToken cancellationToken)
        {
            var trust = await _trustRepository.GetTrustByTrustReferenceNumber(trustReferenceNumber, cancellationToken);

            if (trust == null)
            {
                return new List<EstablishmentDto>();
            }

            var establishments = await _establishmentRepository.GetByTrust(trust.SK, cancellationToken).ConfigureAwait(false);
            return establishments.Select(x => MapToEstablishmentDto(x)).ToList();
        }
        
        public async Task<List<EstablishmentDto>> GetByLocalAuthority(string laCode, CancellationToken cancellationToken)
        {
            var establishments = await _establishmentRepository.GetByLocalAuthority(laCode, cancellationToken).ConfigureAwait(false);

            if (establishments.Count == 0)
            {
                return new List<EstablishmentDto>();
            }

            var urns = establishments.Where(e => e.URN.HasValue).Select(e => e.URN!.Value).Distinct().ToList();
            var ids = establishments.Where(e => e.SK.HasValue).Select(e => e.SK!.Value).Distinct().ToList();

            var misEstablishments = await _establishmentRepository.GetMisEstablishmentsByUrns(urns, cancellationToken).ConfigureAwait(false);
            var previousEstablishments = await _establishmentRepository.GetEducationEstablishmentLinksByIds(ids, cancellationToken).ConfigureAwait(false);
            var furtherEducationEstablishments = await _establishmentRepository.GetFurtherEducationEstablishmentsByUrns(urns, cancellationToken).ConfigureAwait(false);
            var trustNames = await _establishmentRepository.GetTrustNamesByEstablishmentUrns(urns, cancellationToken).ConfigureAwait(false);

            return establishments.Select(x =>
            {
                var urn = x.URN;
                return MapToEstablishmentDto(
                    x,
                    _censusDataRepository.GetCensusDataByURN(urn.GetValueOrDefault()),
                    urn.HasValue ? misEstablishments.GetValueOrDefault(urn.Value) : null,
                    x.SK.HasValue ? previousEstablishments.GetValueOrDefault(x.SK.Value) : null,
                    urn.HasValue ? trustNames.GetValueOrDefault(urn.Value) : null,
                    urn.HasValue ? furtherEducationEstablishments.GetValueOrDefault(urn.Value) : null);
            }).ToList();
        }

        public async Task<List<EstablishmentDto>> GetByUrns(int[] Urns, CancellationToken cancellationToken)
        {
            var establishments = await _establishmentRepository.GetByUrns(Urns, cancellationToken).ConfigureAwait(false);

            return establishments.Select(x => MapToEstablishmentDto(x)).ToList();
        }

        public async Task<List<EstablishmentDto>> GetByUkprns(string[] Ukprns, CancellationToken cancellationToken)
        {
            var establishments = await _establishmentRepository.GetByUkprns(Ukprns, cancellationToken).ConfigureAwait(false);

            return establishments.Select(x => MapToEstablishmentDto(x)).ToList();
        }

        private EstablishmentDto MapToEstablishmentDto(Domain.Establishment.Establishment establishment)
        {
            var censusData = _censusDataRepository.GetCensusDataByURN(establishment.URN.GetValueOrDefault());
            var misEstablishment = _establishmentRepository.GetMisEstablishmentByURN(establishment.URN);
            var previousEstablishment = _establishmentRepository.GetEducationEstablishmentLinksByURN(establishment.SK);
            var trustName = _establishmentRepository.GetTrustNameByEstablishmentUrn(establishment.URN).Result;
            var furtherEducationEstablishment =
                _establishmentRepository.GetFurtherEducationEstablishmentByUrn(establishment.URN);

            return MapToEstablishmentDto(establishment, censusData, misEstablishment, previousEstablishment, trustName, furtherEducationEstablishment);
        }

        private static EstablishmentDto MapToEstablishmentDto(
            Domain.Establishment.Establishment establishment,
            Domain.Census.CensusData? censusData,
            Domain.Establishment.MisEstablishment? misEstablishment,
            Domain.Establishment.EducationEstablishmentLink? previousEstablishment,
            string? trustName,
            Domain.Establishment.FurtherEducationEstablishment? furtherEducationEstablishment)
        {
            //add trust name
            var result = new EstablishmentDtoBuilder()
                .WithBasicDetails(establishment)
                .WithLocalAuthority(establishment)
                .WithDiocese(establishment)
                .WithEstablishmentType(establishment)
                .WithEstablishmentGroupType(establishment)
                .WithEstablishmentStatus(establishment)
                .WithGor(establishment)
                .WithPhaseOfEducation(establishment)
                .WithReligiousCharacter(establishment)
                .WithParliamentaryConstituency(establishment)
                .WithCensus(establishment, censusData)
                .WithMISEstablishment(misEstablishment)
                .WithFurtherEducationEstablishment(furtherEducationEstablishment)
                .WithAddress(establishment)
                .WithPreviousEstablishment(previousEstablishment)
                .WithTrustName(trustName)
                .Build();

            return result;
        }
    }
}
