using AutoFixture;
using Dfe.Academies.Application.Establishment;
using Dfe.Academies.Domain.Establishment;
using Dfe.Academies.Domain.Interfaces.Repositories;
using GovUK.Dfe.CoreLibs.Contracts.Academies.V4.Establishments;
using FluentAssertions;
using Moq;
using System.Globalization; 

namespace Dfe.Academies.Application.Tests.Queries.Establishment
{
    public class EstablishmentQueriesTests
    { 
        private static readonly int[] ExpectedUrns = [101];
        private static readonly long[] ExpectedPreviousEstablishmentIds = [1001L, 1002L];

        private Fixture _fixture;
        private MisEstablishment _misEstablishment; 
        private EducationEstablishmentLink _educationEstablishmentLink;
        private readonly string _trustName;

        public EstablishmentQueriesTests()
        {
            _fixture = new Fixture();

            _fixture.Behaviors
                .OfType<ThrowingRecursionBehavior>()
                .ToList()
                .ForEach(b => _fixture.Behaviors.Remove(b));

            _fixture.Behaviors.Add(new OmitOnRecursionBehavior());
            _fixture.Customize<EducationEstablishmentTrust>(composer => composer
                .With(x => x.DateJoinedTrust, "2020-06-15"));
            _misEstablishment = _fixture.Create<MisEstablishment>();
            _educationEstablishmentLink = _fixture.Create<EducationEstablishmentLink>();
            _trustName = _fixture.Create<string>();
        }


        [Fact]
        public async Task GetByUkprn_WhenEstablishmentReturnedFromRepo_EstablishmentDtoIsReturned()
        {
            // Arrange
            var establishment = _fixture.Create<Domain.Establishment.Establishment?>();
            var mockRepo = new Mock<IEstablishmentRepository>();
            var mockTrustRepo = new Mock<ITrustRepository>();
            var mockCensusRepo = new Mock<ICensusDataRepository>();

            string ukprn = "1010101";
            mockRepo.Setup(x => x.GetEstablishmentByUkprn(It.Is<string>(v => v == ukprn), It.IsAny<CancellationToken>())).Returns(Task.FromResult(establishment));
            mockRepo.Setup(x => x.GetMisEstablishmentByURN(establishment!.URN)).Returns(_misEstablishment);
            mockRepo.Setup(x => x.GetEducationEstablishmentLinksByURN(establishment!.SK)).Returns(_educationEstablishmentLink);
            mockRepo.Setup(x => x.GetTrustNameByEstablishmentUrn(establishment!.URN)).ReturnsAsync(_trustName);
            var establishmentQueries = new EstablishmentQueries(
                mockRepo.Object, mockTrustRepo.Object, mockCensusRepo.Object);

            CancellationToken cancellationToken = default(global::System.Threading.CancellationToken);

            // Act
            var result = await establishmentQueries.GetByUkprn(
                ukprn,
                cancellationToken);

            // Assert
            result.Should().BeOfType(typeof(EstablishmentDto));
            Assert.True(HasMappedCorrectly(result!, establishment!, _misEstablishment, _educationEstablishmentLink, _trustName));
        }

        [Fact]
        public async Task GetByUrn_WhenEstablishmentReturnedFromRepo_EstablishmentDtoIsReturned()
        {
            // Arrange
            var establishment = _fixture.Create<Domain.Establishment.Establishment?>();
            var mockRepo = new Mock<IEstablishmentRepository>();
            var mockTrustRepo = new Mock<ITrustRepository>();
            var mockCensusRepo = new Mock<ICensusDataRepository>();
            string urn = "1010101";
            mockRepo.Setup(x => x.GetEstablishmentByUrn(It.Is<string>(v => v == urn), It.IsAny<CancellationToken>())).Returns(Task.FromResult(establishment));
            mockRepo.Setup(x => x.GetMisEstablishmentByURN(establishment!.URN)).Returns(_misEstablishment);
            mockRepo.Setup(x => x.GetEducationEstablishmentLinksByURN(establishment!.SK)).Returns(_educationEstablishmentLink);
            mockRepo.Setup(x => x.GetTrustNameByEstablishmentUrn(establishment!.URN)).ReturnsAsync(_trustName);
            var establishmentQueries = new EstablishmentQueries(
                mockRepo.Object, mockTrustRepo.Object, mockCensusRepo.Object);

            CancellationToken cancellationToken = default(global::System.Threading.CancellationToken);

            // Act
            var result = await establishmentQueries.GetByUrn(
                urn,
                cancellationToken);

            // Assert
            result.Should().BeOfType(typeof(EstablishmentDto));
            Assert.True(HasMappedCorrectly(result!, establishment!, _misEstablishment, _educationEstablishmentLink, _trustName));
        }

        [Fact]
        public async Task Search_WhenEstablishmentsReturnedFromRepo_EstablishmentDtoListAndCountIsReturned()
        {
            // Arrange
            var establishments = _fixture.Create<List<Domain.Establishment.Establishment>>();
            var mockRepo = new Mock<IEstablishmentRepository>();
            var mockTrustRepo = new Mock<ITrustRepository>();
            var mockCensusRepo = new Mock<ICensusDataRepository>();

            string urn = "1010101";
            string name = "Test name";
            string ukPrn = "Test UkPrn";
            bool? excludeClosed = null;
            bool? matchAny = null;
            mockRepo.Setup(x => x.Search(It.Is<string>(v => v == name), It.Is<string>(v => v == ukPrn), It.Is<string>(v => v == urn), It.Is<bool?>(x => x == excludeClosed), It.Is<bool?>(x => x == matchAny), It.IsAny<CancellationToken>())).Returns(Task.FromResult(establishments));
            mockRepo.Setup(x => x.GetMisEstablishmentByURN(It.IsAny<int?>())).Returns(_misEstablishment);
            mockRepo.Setup(x => x.GetEducationEstablishmentLinksByURN(It.IsAny<long?>())).Returns(_educationEstablishmentLink);
            mockRepo.Setup(x => x.GetTrustNameByEstablishmentUrn(It.IsAny<int?>())).ReturnsAsync(_trustName);

            var establishmentQueries = new EstablishmentQueries(
                mockRepo.Object, mockTrustRepo.Object, mockCensusRepo.Object);

            CancellationToken cancellationToken = default(global::System.Threading.CancellationToken);

            // Act
            var result = await establishmentQueries.Search(
                name,
                ukPrn,
                urn,
                excludeClosed,
                matchAny,
                cancellationToken);

            // Assert
            result.Should().BeOfType<(List<EstablishmentDto>, int)>();
            foreach (var establishmentDto in result.Item1)
            {
                var establishment = establishments.Single(x => x.URN.ToString() == establishmentDto.Urn);
                Assert.True(HasMappedCorrectly(establishmentDto, establishment, _misEstablishment, _educationEstablishmentLink, _trustName));
            }
        }
        
        [Fact]
        public async Task SearchByName_WhenEstablishmentsReturnedFromRepo_EstablishmentDtoListAndCountIsReturned()
        {
            // Arrange
            var establishments = _fixture.Create<List<Domain.Establishment.Establishment>>();
            var mockRepo = new Mock<IEstablishmentRepository>();
            var mockTrustRepo = new Mock<ITrustRepository>();
            var mockCensusRepo = new Mock<ICensusDataRepository>();

            string name = "Test School";
            bool? excludeClosed = null;
            mockRepo.Setup(x => x.SearchByNameStartsWith(It.Is<string>(v => v == name), It.Is<bool?>(x => x == excludeClosed),  It.IsAny<CancellationToken>())).Returns(Task.FromResult(establishments));
            mockRepo.Setup(x => x.GetMisEstablishmentByURN(It.IsAny<int?>())).Returns(_misEstablishment);
            mockRepo.Setup(x => x.GetEducationEstablishmentLinksByURN(It.IsAny<long?>())).Returns(_educationEstablishmentLink);
            mockRepo.Setup(x => x.GetTrustNameByEstablishmentUrn(It.IsAny<int?>())).ReturnsAsync(_trustName);

            var establishmentQueries = new EstablishmentQueries(
                mockRepo.Object, mockTrustRepo.Object, mockCensusRepo.Object);

            CancellationToken cancellationToken = default(global::System.Threading.CancellationToken);

            // Act
            var result = await establishmentQueries.SearchByNameStartsWith(
                name,
                excludeClosed,
                cancellationToken);

            // Assert
            result.Should().BeOfType(typeof((List<EstablishmentDto>, int)));
            foreach (var establishmentDto in result.Item1)
            {
                var establishment = establishments.Single(x => x.URN.ToString() == establishmentDto.Urn);
                Assert.True(HasMappedCorrectly(establishmentDto, establishment, _misEstablishment, _educationEstablishmentLink, _trustName));
            }
        }

        [Fact]
        public async Task GetURNsByRegion_WhenEstablishmentUrnsReturnedFromRepo_IEnumebrableOfIntIsReturned()
        {
            // Arrange
            string[] regions = _fixture.Create<string[]>();
            var establishmentUrns = _fixture.Create<List<int>>().AsEnumerable();
            var mockRepo = new Mock<IEstablishmentRepository>();
            var mockTrustRepo = new Mock<ITrustRepository>();
            mockRepo.Setup(x => x.GetURNsByRegion(It.Is<string[]>(v => v == regions), It.IsAny<CancellationToken>())).Returns(Task.FromResult(establishmentUrns));
            mockRepo.Setup(x => x.GetMisEstablishmentByURN(It.IsAny<int?>())).Returns(_misEstablishment);
            var mockCensusRepo = new Mock<ICensusDataRepository>();
            var establishmentQueries = new EstablishmentQueries(
                mockRepo.Object, mockTrustRepo.Object, mockCensusRepo.Object);
            CancellationToken cancellationToken = default(global::System.Threading.CancellationToken);

            // Act
            var result = await establishmentQueries.GetURNsByRegion(
                regions,
                cancellationToken);

            // Assert
            result.Should().BeAssignableTo(typeof(IEnumerable<int>));
            result.Should().BeEquivalentTo(establishmentUrns);

        }

        [Fact]
        public async Task GetByLocalAuthority_WhenNoEstablishmentsAreReturned_ReturnsEmptyList()
        {
            // Arrange
            const string laCode = "123";
            var mockRepo = new Mock<IEstablishmentRepository>();
            var mockCensusRepo = new Mock<ICensusDataRepository>();
            mockRepo
                .Setup(x => x.GetByLocalAuthority(laCode, It.IsAny<CancellationToken>()))
                .ReturnsAsync(new List<Domain.Establishment.Establishment>());
            var establishmentQueries = new EstablishmentQueries(
                mockRepo.Object, new Mock<ITrustRepository>().Object, mockCensusRepo.Object);

            // Act
            var result = await establishmentQueries.GetByLocalAuthority(laCode, CancellationToken.None);

            // Assert
            result.Should().BeEmpty();
            mockRepo.Verify(
                x => x.GetMisEstablishmentsByUrns(It.IsAny<IReadOnlyCollection<int>>(), It.IsAny<CancellationToken>()),
                Times.Never);
            mockRepo.Verify(
                x => x.GetEducationEstablishmentLinksByIds(It.IsAny<IReadOnlyCollection<long>>(), It.IsAny<CancellationToken>()),
                Times.Never);
            mockRepo.Verify(
                x => x.GetFurtherEducationEstablishmentsByUrns(It.IsAny<IReadOnlyCollection<int>>(), It.IsAny<CancellationToken>()),
                Times.Never);
            mockRepo.Verify(
                x => x.GetTrustNamesByEstablishmentUrns(It.IsAny<IReadOnlyCollection<int>>(), It.IsAny<CancellationToken>()),
                Times.Never);
        }

        [Fact]
        public async Task GetByLocalAuthority_WhenEstablishmentsAreReturned_ReturnsMappedDtosAndLoadsRelatedDataByDistinctIds()
        {
            // Arrange
            const string laCode = "123";
            var establishments = new List<Domain.Establishment.Establishment>
            {
                new() { URN = 101, SK = 1001, EstablishmentName = "First school" },
                new() { URN = 101, SK = 1002, EstablishmentName = "Second school" },
                new() { EstablishmentName = "School without identifiers" }
            };
            var mockRepo = new Mock<IEstablishmentRepository>();
            var mockCensusRepo = new Mock<ICensusDataRepository>();
            var misEstablishments = new Dictionary<int, MisEstablishment>();
            var previousEstablishments = new Dictionary<long, EducationEstablishmentLink>();
            var furtherEducationEstablishments = new Dictionary<int, FurtherEducationEstablishment>();
            var trustNames = new Dictionary<int, string?> { [101] = "Example Trust" };

            mockRepo
                .Setup(x => x.GetByLocalAuthority(laCode, It.IsAny<CancellationToken>()))
                .ReturnsAsync(establishments);
            mockRepo
                .Setup(x => x.GetMisEstablishmentsByUrns(
                    It.Is<IReadOnlyCollection<int>>(urns => urns.SequenceEqual(ExpectedUrns)),
                    It.IsAny<CancellationToken>()))
                .ReturnsAsync(misEstablishments);
            mockRepo
                .Setup(x => x.GetEducationEstablishmentLinksByIds(
                    It.Is<IReadOnlyCollection<long>>(ids => ids.SequenceEqual(ExpectedPreviousEstablishmentIds)),
                    It.IsAny<CancellationToken>()))
                .ReturnsAsync(previousEstablishments);
            mockRepo
                .Setup(x => x.GetFurtherEducationEstablishmentsByUrns(
                    It.Is<IReadOnlyCollection<int>>(urns => urns.SequenceEqual(ExpectedUrns)),
                    It.IsAny<CancellationToken>()))
                .ReturnsAsync(furtherEducationEstablishments);
            mockRepo
                .Setup(x => x.GetTrustNamesByEstablishmentUrns(
                    It.Is<IReadOnlyCollection<int>>(urns => urns.SequenceEqual(ExpectedUrns)),
                    It.IsAny<CancellationToken>()))
                .ReturnsAsync(trustNames);
            mockCensusRepo
                .Setup(x => x.GetCensusDataByURN(101))
                .Returns(new Domain.Census.CensusData { PSENELK = "4.5%" });

            var establishmentQueries = new EstablishmentQueries(
                mockRepo.Object, new Mock<ITrustRepository>().Object, mockCensusRepo.Object);

            // Act
            var result = await establishmentQueries.GetByLocalAuthority(laCode, CancellationToken.None);

            // Assert
            result.Should().HaveCount(3);
            result[0].Name.Should().Be("First school");
            result[0].Urn.Should().Be("101");
            result[0].TrustName.Should().Be("Example Trust");
            result[0].Census.PercentageSen.Should().Be("4.5%");
            result[1].Name.Should().Be("Second school");
            result[1].Urn.Should().Be("101");
            result[2].Name.Should().Be("School without identifiers");
            result[2].Urn.Should().BeEmpty();

            mockRepo.Verify(
                x => x.GetMisEstablishmentsByUrns(It.IsAny<IReadOnlyCollection<int>>(), It.IsAny<CancellationToken>()),
                Times.Once);
            mockRepo.Verify(
                x => x.GetEducationEstablishmentLinksByIds(It.IsAny<IReadOnlyCollection<long>>(), It.IsAny<CancellationToken>()),
                Times.Once);
            mockRepo.Verify(
                x => x.GetFurtherEducationEstablishmentsByUrns(It.IsAny<IReadOnlyCollection<int>>(), It.IsAny<CancellationToken>()),
                Times.Once);
            mockRepo.Verify(
                x => x.GetTrustNamesByEstablishmentUrns(It.IsAny<IReadOnlyCollection<int>>(), It.IsAny<CancellationToken>()),
                Times.Once);
            mockCensusRepo.Verify(x => x.GetCensusDataByURN(101), Times.Exactly(2));
            mockCensusRepo.Verify(x => x.GetCensusDataByURN(0), Times.Once);
        }

        [Fact]
        public async Task GetByUrns_WhenEstablishmentsReturnedFromRepo_ListOfEstablishmentDtoIsReturned()
        {
            // Arrange
            int[] Urns = _fixture.Create<int[]>();
            var establishments = _fixture.Create<List<Domain.Establishment.Establishment>>();
            var mockRepo = new Mock<IEstablishmentRepository>();
            var mockTrustRepo = new Mock<ITrustRepository>();
            var mockCensusRepo = new Mock<ICensusDataRepository>();

            mockRepo.Setup(x => x.GetByUrns(It.Is<int[]>(v => v == Urns), It.IsAny<CancellationToken>())).Returns(Task.FromResult(establishments));
            mockRepo.Setup(x => x.GetMisEstablishmentByURN(It.IsAny<int?>())).Returns(_misEstablishment);
            mockRepo.Setup(x => x.GetEducationEstablishmentLinksByURN(It.IsAny<long?>())).Returns(_educationEstablishmentLink);
            mockRepo.Setup(x => x.GetTrustNameByEstablishmentUrn(It.IsAny<int?>())).ReturnsAsync(_trustName);
            var establishmentQueries = new EstablishmentQueries(
                mockRepo.Object, mockTrustRepo.Object, mockCensusRepo.Object);
            CancellationToken cancellationToken = default(global::System.Threading.CancellationToken);
            // Act
            var result = await establishmentQueries.GetByUrns(
                Urns, cancellationToken);

            // Assert
            result.Should().BeOfType(typeof(List<EstablishmentDto>));
            foreach (var establishmentDto in result)
            {
                var establishment = establishments.Single(x => x.URN.ToString() == establishmentDto.Urn);
                Assert.True(HasMappedCorrectly(establishmentDto, establishment, _misEstablishment, _educationEstablishmentLink, _trustName));
            }
        }

        [Fact]
        public async Task BulkGetByUkprns_WhenEstablishmentsAreNotFound_ReturnsEmptyListOfEstablishmentDtos()
        {
            // Arrange
            var establishments = new List<Domain.Establishment.Establishment>();
            var mockRepo = new Mock<IEstablishmentRepository>();
            var mockTrustRepo = new Mock<ITrustRepository>();
            var mockCensusRepo = new Mock<ICensusDataRepository>();

            string[] ukprns = { "1010101", "111111" };

            mockRepo.Setup(x => x.GetByUkprns(It.Is<string[]>(v => v == ukprns), It.IsAny<CancellationToken>())).ReturnsAsync(establishments);
            mockRepo.Setup(x => x.GetMisEstablishmentByURN(It.IsAny<int?>())).Returns(_misEstablishment);
            mockRepo.Setup(x => x.GetEducationEstablishmentLinksByURN(It.IsAny<long?>())).Returns(_educationEstablishmentLink);
            mockRepo.Setup(x => x.GetTrustNameByEstablishmentUrn(It.IsAny<int?>())).ReturnsAsync(_trustName);
            var establishmentQueries = new EstablishmentQueries(
                mockRepo.Object, mockTrustRepo.Object, mockCensusRepo.Object);

            CancellationToken cancellationToken = default(global::System.Threading.CancellationToken);

            // Act
            var result = await establishmentQueries.GetByUkprns(
                ukprns,
                cancellationToken);

            // Assert
            result.Should().BeOfType(typeof(List<EstablishmentDto>));
            result.Should().HaveCount(0);

        }

        [Fact]
        public async Task BulkGetByUkprns_WhenEstablishmentsAreFound_ReturnsListOfEstablishmentDtos()
        {
            // Arrange
            var establishments = _fixture.Create<List<Domain.Establishment.Establishment>>();
            var mockRepo = new Mock<IEstablishmentRepository>();
            var mockTrustRepo = new Mock<ITrustRepository>();
            var mockCensusRepo = new Mock<ICensusDataRepository>();

            string[] ukprns = { "1010101", "111111" };

            mockRepo.Setup(x => x.GetByUkprns(It.Is<string[]>(v => v == ukprns), It.IsAny<CancellationToken>())).ReturnsAsync(establishments);
            mockRepo.Setup(x => x.GetMisEstablishmentByURN(It.IsAny<int?>())).Returns(_misEstablishment);
            mockRepo.Setup(x => x.GetEducationEstablishmentLinksByURN(It.IsAny<long?>())).Returns(_educationEstablishmentLink);
            mockRepo.Setup(x => x.GetTrustNameByEstablishmentUrn(It.IsAny<int?>())).ReturnsAsync(_trustName);
            var establishmentQueries = new EstablishmentQueries(
                mockRepo.Object, mockTrustRepo.Object, mockCensusRepo.Object);

            CancellationToken cancellationToken = default(global::System.Threading.CancellationToken);

            // Act
            var result = await establishmentQueries.GetByUkprns(
                ukprns,
                cancellationToken);

            // Assert
            result.Should().BeOfType(typeof(List<EstablishmentDto>));

            Assert.All(result, x =>
            {
                var establishment = establishments.Single(es => es.UKPRN == x.Ukprn);
                Assert.True(HasMappedCorrectly(x, establishment, _misEstablishment, _educationEstablishmentLink, _trustName));
            });
        }


        private static bool HasMappedCorrectly(EstablishmentDto dto, Domain.Establishment.Establishment establishment, MisEstablishment misEstablishment, EducationEstablishmentLink educationEstablishmentLink, string trustName)
        {
            string? expectedDateJoinedTrust = establishment.EducationEstablishmentTrust?.DateJoinedTrust ?? string.Empty;

            return (
                dto.Name == establishment.EstablishmentName &&
                dto.Urn == establishment.URN.ToString() &&

                dto.OfstedRating == establishment.OfstedRating &&
                dto.OfstedLastInspection == establishment.OfstedLastInspection &&
                dto.StatutoryLowAge == establishment.StatutoryLowAge &&
                dto.StatutoryHighAge == establishment.StatutoryHighAge &&
                dto.SchoolCapacity == establishment.SchoolCapacity &&
                dto.Pfi == establishment.IfdPipeline?.DeliveryProcessPFI &&
                dto.EstablishmentNumber == establishment.EstablishmentNumber.ToString() &&
                dto.Pan == establishment.IfdPipeline?.DeliveryProcessPAN &&
                dto.Deficit == establishment.IfdPipeline?.ProjectTemplateInformationDeficit &&
                dto.ViabilityIssue == establishment.IfdPipeline?.ProjectTemplateInformationViabilityIssue &&
                dto.NurseryProvision == establishment.NurseryProvision &&
                dto.TrustName == trustName &&
                dto.DateJoinedTrust == expectedDateJoinedTrust &&

                dto.LocalAuthorityCode == establishment.LocalAuthority?.Code &&
                dto.LocalAuthorityName == establishment.LocalAuthority?.Name &&

                dto.Diocese.Name == establishment.Diocese &&

                dto.EstablishmentType.Name == establishment.EstablishmentType?.Name &&
                dto.EstablishmentType.Code == establishment.EstablishmentType?.Code &&

                dto.EstablishmentGroupType.Name == establishment.EstablishmentGroupType?.Name &&
                dto.EstablishmentGroupType.Code == establishment.EstablishmentGroupType?.Code &&

                dto.EstablishmentStatus!.Name == establishment.EstablishmentStatus?.Name &&
                dto.EstablishmentStatus.Code == establishment.EstablishmentStatus?.Code &&

                dto.Gor.Name == establishment.GORregion &&

                dto.PhaseOfEducation.Name == establishment.PhaseOfEducation &&

                dto.ReligiousCharacter.Name == establishment.ReligiousCharacter &&

                dto.ParliamentaryConstituency.Name == establishment.ParliamentaryConstituency &&

                dto.Census.NumberOfPupils == establishment.NumberOfPupils &&
                dto.Census.PercentageFsm == establishment.PercentageFSM &&

                dto.MISEstablishment.DateOfLatestSection8Inspection == misEstablishment.DateOfLatestSection8Inspection?.ToString(new CultureInfo("en-GB")) &&
                dto.MISEstablishment.InspectionEndDate == null &&
                dto.MISEstablishment.OverallEffectiveness == misEstablishment.OverallEffectiveness?.ToString() &&
                dto.MISEstablishment.QualityOfEducation == misEstablishment.QualityOfEducation?.ToString() &&
                dto.MISEstablishment.BehaviourAndAttitudes == misEstablishment.BehaviourAndAttitudes?.ToString() &&
                dto.MISEstablishment.PersonalDevelopment == misEstablishment.PersonalDevelopment?.ToString() &&
                dto.MISEstablishment.EffectivenessOfLeadershipAndManagement == misEstablishment.EffectivenessOfLeadershipAndManagement?.ToString() &&
                dto.MISEstablishment.EarlyYearsProvision == misEstablishment.EarlyYearsProvisionWhereApplicable?.ToString() &&
                dto.MISEstablishment.SixthFormProvision == misEstablishment.SixthFormProvisionWhereApplicable?.ToString() &&
                dto.MISEstablishment.Weblink == misEstablishment.WebLink &&

                dto.Address.Street == establishment.AddressLine1 &&
                dto.Address.Town == establishment.Town &&
                dto.Address.Postcode == establishment.Postcode &&
                dto.Address.County == establishment.County &&
                dto.Address.Additional == establishment.AddressLine2 &&
                dto.PreviousEstablishment!.Urn == educationEstablishmentLink.LinkURN.ToString()
                );
        }

    }
}
