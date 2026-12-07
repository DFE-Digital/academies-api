using Dfe.Academies.Domain.Establishment;
using Dfe.Academies.Tests.Common.Customizations;
using Dfe.Academies.Infrastructure;
using GovUK.Dfe.AcademiesApi.Client.Contracts;
using GovUK.Dfe.CoreLibs.Testing.AutoFixture.Attributes;
using GovUK.Dfe.CoreLibs.Testing.Mocks.WebApplicationFactory;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using TramsDataApi;

namespace Dfe.Academies.TramsDataApi.Tests.Integration.Controllers.V4;

public class EstablishmentsControllerTests
{

    [Theory]
    [CustomAutoData(typeof(CustomWebApplicationDbContextFactoryCustomization<Startup>))]
    public async Task SearchEstablishmentsAsync_ShouldReturnAllEstablishments_WhenClosedDateIsNull(
        CustomWebApplicationDbContextFactory<Startup> factory,
        IEstablishmentsV4Client establishmentsClient)
    {
        // Arrange
        factory.TestClaims = default;

        // Act
        var result = await establishmentsClient.SearchEstablishments2Async(null, null, null, null, null, default);

        var establishmentDtos = result.ToList();

        // Assert
        Assert.NotNull(establishmentDtos);
        Assert.Equal(5, establishmentDtos.Count);
    }

    [Theory]
    [CustomAutoData(typeof(CustomWebApplicationDbContextFactoryCustomization<Startup>))]
    public async Task SearchEstablishmentsAsync_ShouldReturnAllEstablishments_WhenClosedDateIsFalse(
    CustomWebApplicationDbContextFactory<Startup> factory,
    IEstablishmentsV4Client establishmentsClient)
    {
        // Arrange
        factory.TestClaims = default;

        // Act
        var result = await establishmentsClient.SearchEstablishments2Async(null, null, null, false, null, default);

        var establishmentDtos = result.ToList();

        // Assert
        Assert.NotNull(establishmentDtos);
        Assert.Equal(5, establishmentDtos.Count);
    }

    [Theory]
    [CustomAutoData(typeof(CustomWebApplicationDbContextFactoryCustomization<Startup>))]
    public async Task SearchEstablishmentsAsync_ShouldReturnAllEstablishments_WhenClosedDateIsTrue(
    CustomWebApplicationDbContextFactory<Startup> factory,
    IEstablishmentsV4Client establishmentsClient)
    {
        // Arrange
        factory.TestClaims = default;

        // Act
        var result = await establishmentsClient.SearchEstablishments2Async(null, null, null, true, null, default);

        var establishmentDtos = result.ToList();

        // Assert
        Assert.NotNull(establishmentDtos);
        Assert.Equal(2, establishmentDtos.Count);
    }

    [Theory]
    [CustomAutoData(typeof(CustomWebApplicationDbContextFactoryCustomization<Startup>))]
    public async Task SearchEstablishmentsAsync_ShouldReturnMatchingEstablishments_WhenMatchAnyIsNullAndOnlyNameProvided(
        CustomWebApplicationDbContextFactory<Startup> factory,
        IEstablishmentsV4Client establishmentsClient)
    {
        // Arrange
        factory.TestClaims = default;

        // Act
        var result = await establishmentsClient.SearchEstablishments2Async("Scho", null, null, null, null, default);

        var establishmentDtos = result.ToList();

        // Assert
        Assert.NotNull(establishmentDtos);
        Assert.Equal(3, establishmentDtos.Count);
    }

    [Theory]
    [CustomAutoData(typeof(CustomWebApplicationDbContextFactoryCustomization<Startup>))]
    public async Task SearchEstablishmentsAsync_ShouldReturnMatchingEstablishments_WhenMatchAnyIsFalseAndOnlyNameProvided(
    CustomWebApplicationDbContextFactory<Startup> factory,
    IEstablishmentsV4Client establishmentsClient)
    {
        // Arrange
        factory.TestClaims = default;

        // Act
        var result = await establishmentsClient.SearchEstablishments2Async("Scho",  null, null, null, false, default);

        var establishmentDtos = result.ToList();

        // Assert
        Assert.NotNull(establishmentDtos);
        Assert.Equal(3, establishmentDtos.Count);
    }

    [Theory]
    [CustomAutoData(typeof(CustomWebApplicationDbContextFactoryCustomization<Startup>))]
    public async Task SearchEstablishmentsAsync_ShouldReturnNoEstablishments_WhenMatchAnyIsNullAndAllParamsProvided(
    CustomWebApplicationDbContextFactory<Startup> factory,
    IEstablishmentsV4Client establishmentsClient)
    {
        // Arrange
        factory.TestClaims = default;

        // Act
        var result = await establishmentsClient.SearchEstablishments2Async("Scho", "Scho", "Scho", null, null, default);

        var establishmentDtos = result.ToList();

        // Assert
        Assert.NotNull(establishmentDtos);
        Assert.Empty(establishmentDtos);
    }

    [Theory]
    [CustomAutoData(typeof(CustomWebApplicationDbContextFactoryCustomization<Startup>))]
    public async Task SearchEstablishmentsAsync_ShouldReturnNoEstablishments_WhenMatchAnyIsFalseAndAllParamsProvided(
    CustomWebApplicationDbContextFactory<Startup> factory,
    IEstablishmentsV4Client establishmentsClient)
    {
        // Arrange
        factory.TestClaims = default;

        // Act
        var result = await establishmentsClient.SearchEstablishments2Async("Scho", "Scho", "Scho", null, false, default);

        var establishmentDtos = result.ToList();

        // Assert
        Assert.NotNull(establishmentDtos);
        Assert.Empty(establishmentDtos);
    }

    [Theory]
    [CustomAutoData(typeof(CustomWebApplicationDbContextFactoryCustomization<Startup>))]
    public async Task SearchEstablishmentsAsync_ShouldReturnMatchingEstablishments_WhenMatchAnyIsTrue(
    CustomWebApplicationDbContextFactory<Startup> factory,
    IEstablishmentsV4Client establishmentsClient)
    {
        // Arrange
        factory.TestClaims = default;

        // Act
        var result = await establishmentsClient.SearchEstablishments2Async("Scho", "Scho", "Scho", null, true, default);

        var establishmentDtos = result.ToList();

        // Assert
        Assert.NotNull(establishmentDtos);
        Assert.Equal(3, establishmentDtos.Count);
    }

    [Theory]
    [CustomAutoData(typeof(CustomWebApplicationDbContextFactoryCustomization<Startup>))]
    public async Task EstablishmentsByUrnsAsync_ShouldReturnAllEstablishments_By_UKPRN(
    CustomWebApplicationDbContextFactory<Startup> factory,
    IEstablishmentsV4Client establishmentsClient)
    {
        // Arrange
        factory.TestClaims = default;

        var request = new UrnRequestModel
        {
            Urns = [22, 33]
        };

        // Act
        var result = await establishmentsClient.GetEstablishmentsByUrnsAsync(request);

        // Assert
        Assert.NotNull(result);
        Assert.Equal(2, result.Count);

        var establishment = result.SingleOrDefault(x => x.Urn == request.Urns[0].ToString());
        Assert.NotNull(establishment);

        establishment = result.SingleOrDefault(x => x.Urn == request.Urns[1].ToString());
        Assert.NotNull(establishment);
    }

    [Theory]
    [CustomAutoData(typeof(CustomWebApplicationDbContextFactoryCustomization<Startup>))]
    public async Task EstablishmentsByUrnsAsync_ShouldReturnNotFound(
    CustomWebApplicationDbContextFactory<Startup> factory,
    IEstablishmentsV4Client establishmentsClient)
    {
        // Arrange
        factory.TestClaims = default;

        var request = new UrnRequestModel
        {
            Urns = [10001, 10002] // those URNs do not exist
        };

        AcademiesApiException exception = await Assert.ThrowsAsync<AcademiesApiException>(() => establishmentsClient.GetEstablishmentsByUrnsAsync(request));

        Assert.Equal(404, exception.StatusCode);
    }

    [Theory]
    [CustomAutoData(typeof(CustomWebApplicationDbContextFactoryCustomization<Startup>))]
    public async Task EstablishmentsByUkprnsAsync_ShouldReturnAllEstablishments_By_UKPRNs(
    CustomWebApplicationDbContextFactory<Startup> factory,
    IEstablishmentsV4Client establishmentsClient)
    {
        // Arrange
        factory.TestClaims = default;

        var request = new UkprnRequestModel
        {
            Ukprns = ["10060367", "10067112"]
        };

        // Act
        var result = await establishmentsClient.GetEstablishmentsByUkprnsAsync(request);

        // Assert
        Assert.NotNull(result);
        Assert.Equal(2, result.Count);

        var establishment = result.SingleOrDefault(x => x.Ukprn == request.Ukprns[0]);
        Assert.NotNull(establishment);

        establishment = result.SingleOrDefault(x => x.Ukprn == request.Ukprns[1]);
        Assert.NotNull(establishment);
    }

    [Theory]
    [CustomAutoData(typeof(CustomWebApplicationDbContextFactoryCustomization<Startup>))]
    public async Task EstablishmentsByUkprnsAsync_ShouldReturnNotFound(
    CustomWebApplicationDbContextFactory<Startup> factory,
    IEstablishmentsV4Client establishmentsClient)
    {
        // Arrange
        factory.TestClaims = default;

        var request = new UkprnRequestModel
        {
            Ukprns = ["10000000", "4634523"] // those UKPRN do not exist
        };

        AcademiesApiException exception = await Assert.ThrowsAsync<AcademiesApiException>(() => establishmentsClient.GetEstablishmentsByUkprnsAsync(request));

        Assert.Equal(404, exception.StatusCode);
    }

    [Theory]
    [CustomAutoData(typeof(CustomWebApplicationDbContextFactoryCustomization<Startup>))]
    public async Task GetByLocalAuthorityAsync_ShouldReturnOpenEstablishmentsForLocalAuthority(
        CustomWebApplicationDbContextFactory<Startup> factory,
        IEstablishmentsV4Client establishmentsClient)
    {
        // Arrange
        factory.TestClaims = default;
        const string laCode = "330";
        await using (var scope = factory.Services.CreateAsyncScope())
        {
            var context = scope.ServiceProvider.GetRequiredService<MstrContext>();
            var localAuthority = await context.LocalAuthorities.SingleAsync(la => la.Code == laCode);
            var groupType = new EstablishmentGroupType { SK = 100, Code = "4", Name = "Local authority maintained schools" };
            context.EstablishmentGroupTypes.Add(groupType);
            var establishments = await context.Establishments
                .Where(establishment => establishment.URN == 22 || establishment.URN == 33)
                .ToListAsync();

            establishments.ForEach(establishment =>
            {
                establishment.LocalAuthorityId = localAuthority.SK;
                establishment.EstablishmentGroupTypeId = groupType.SK;
            });
            await context.SaveChangesAsync();
        }

        // Act
        var result = await establishmentsClient.GetByLocalAuthorityAsync(laCode, default);

        // Assert
        Assert.Equal(2, result.Count);
        Assert.All(result, establishment => Assert.Equal(laCode, establishment.LocalAuthorityCode));
        Assert.Contains(result, establishment => establishment.Urn == "22");
        Assert.Contains(result, establishment => establishment.Urn == "33");
    }

    [Theory]
    [CustomAutoData(typeof(CustomWebApplicationDbContextFactoryCustomization<Startup>))]
    public async Task GetByLocalAuthorityAsync_ShouldReturnEmptyList_WhenNoEstablishmentsMatch(
        CustomWebApplicationDbContextFactory<Startup> factory,
        IEstablishmentsV4Client establishmentsClient)
    {
        // Arrange
        factory.TestClaims = default;

        // Act
        var result = await establishmentsClient.GetByLocalAuthorityAsync("456", default);

        // Assert
        Assert.NotNull(result);
        Assert.Empty(result);
    }

    [Theory]
    [CustomAutoData(typeof(CustomWebApplicationDbContextFactoryCustomization<Startup>))]
    public async Task GetByTrustAsync_ShouldReturnAllEstablishments_By_UKPRN(
    CustomWebApplicationDbContextFactory<Startup> factory,
    IEstablishmentsV4Client establishmentsClient)
    {
        // Arrange
        factory.TestClaims = default;

        var trustUkprn = "12345678";
        var urn = 22;
         
        // Act
        var result = await establishmentsClient.GetByTrustAsync(trustUkprn);

        // Assert
        Assert.NotNull(result);
        Assert.Single(result);

        var establishment = result.SingleOrDefault(x => x.Urn == urn.ToString());
        Assert.NotNull(establishment);
    }

    [Theory]
    [CustomAutoData(typeof(CustomWebApplicationDbContextFactoryCustomization<Startup>))]
    public async Task GetByTrustAsync_ShouldReturnEmptyArray_IfTrustUkprnDoesNotMatche(
    CustomWebApplicationDbContextFactory<Startup> factory,
    IEstablishmentsV4Client establishmentsClient)
    {
        // Arrange
        factory.TestClaims = default;

        var trustUkprn = "455636";

        // Act
        var result = await establishmentsClient.GetByTrustAsync(trustUkprn);

        // Assert
        Assert.NotNull(result);
        Assert.Empty(result); 
    }
    
    [Theory]
    [CustomAutoData(typeof(CustomWebApplicationDbContextFactoryCustomization<Startup>))]
    public async Task GetByTrustReferenceNumberAsync_ShouldReturnAllEstablishments_By_TRN(
        CustomWebApplicationDbContextFactory<Startup> factory,
        IEstablishmentsV4Client establishmentsClient)
    {
        // Arrange
        factory.TestClaims = default;

        var trustReferenceNumber = "TR00024";
        var urn = 22;
         
        // Act
        var result = await establishmentsClient.GetByTrustReferenceNumberAsync(trustReferenceNumber);

        // Assert
        Assert.NotNull(result);
        Assert.Single(result);

        var establishment = result.SingleOrDefault(x => x.Urn == urn.ToString());
        Assert.NotNull(establishment);
    }
    
    [Theory]
    [CustomAutoData(typeof(CustomWebApplicationDbContextFactoryCustomization<Startup>))]
    public async Task GetByTrustReferenceNumberAsync_ShouldReturnEmptyArray_IfTrustTRNDoesNotMatch(
        CustomWebApplicationDbContextFactory<Startup> factory,
        IEstablishmentsV4Client establishmentsClient)
    {
        // Arrange
        factory.TestClaims = default;

        var trustUkprn = "TRN45563";

        // Act
        var result = await establishmentsClient.GetByTrustReferenceNumberAsync(trustUkprn);

        // Assert
        Assert.NotNull(result);
        Assert.Empty(result); 
    }

    [Theory]
    [CustomAutoData(typeof(CustomWebApplicationDbContextFactoryCustomization<Startup>))]
    public async Task SearchEstablishmentsByNameStartsWithAsync_ShouldReturnMatchingEstablishments_WhenNameIsProvidedAndExcludeClosedIsNull(
        CustomWebApplicationDbContextFactory<Startup> factory,
        IEstablishmentsV4Client establishmentsClient)
    {
        // Arrange
        factory.TestClaims = default;

        // Act
        var result = await establishmentsClient.SearchEstablishmentsByNameStartsWithAsync("Scho", null, default);

        var establishmentDtos = result.ToList();

        // Assert
        Assert.NotNull(establishmentDtos);
        Assert.Equal(3, establishmentDtos.Count);
    }

    [Theory]
    [CustomAutoData(typeof(CustomWebApplicationDbContextFactoryCustomization<Startup>))]
    public async Task SearchEstablishmentsByNameStartsWithAsync_ShouldReturnMatchingEstablishments_WhenNameIsProvidedAndExcludeClosedIsFalse(
        CustomWebApplicationDbContextFactory<Startup> factory,
        IEstablishmentsV4Client establishmentsClient)
    {
        // Arrange
        factory.TestClaims = default;

        // Act
        var result = await establishmentsClient.SearchEstablishmentsByNameStartsWithAsync("Scho", false, default);

        var establishmentDtos = result.ToList();

        // Assert
        Assert.NotNull(establishmentDtos);
        Assert.Equal(3, establishmentDtos.Count);
    }

    [Theory]
    [CustomAutoData(typeof(CustomWebApplicationDbContextFactoryCustomization<Startup>))]
    public async Task SearchEstablishmentsByNameStartsWithAsync_ShouldReturnOnlyOpenEstablishments_WhenNameIsProvidedAndExcludeClosedIsTrue(
        CustomWebApplicationDbContextFactory<Startup> factory,
        IEstablishmentsV4Client establishmentsClient)
    {
        // Arrange
        factory.TestClaims = default;

        // Act
        var result = await establishmentsClient.SearchEstablishmentsByNameStartsWithAsync("Scho", true, default);

        var establishmentDtos = result.ToList();

        // Assert
        Assert.NotNull(establishmentDtos);
        Assert.Equal(2, establishmentDtos.Count);
    }
    
    [Theory]
    [CustomAutoData(typeof(CustomWebApplicationDbContextFactoryCustomization<Startup>))]
    public async Task SearchEstablishmentsByNameAsync_ShouldReturnEmptyList_WhenNameDoesNotMatchAnyEstablishment(
        CustomWebApplicationDbContextFactory<Startup> factory,
        IEstablishmentsV4Client establishmentsClient)
    {
        // Arrange
        factory.TestClaims = default;

        // Act
        var result = await establishmentsClient.SearchEstablishmentsByNameStartsWithAsync("NonExistentName", null, default);

        var establishmentDtos = result.ToList();

        // Assert
        Assert.NotNull(establishmentDtos);
        Assert.Empty(establishmentDtos);
    }
}