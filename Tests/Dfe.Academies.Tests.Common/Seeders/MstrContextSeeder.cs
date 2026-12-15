using Dfe.Academies.Domain.Establishment;
using Dfe.Academies.Domain.Trust;
using Dfe.Academies.Infrastructure;

namespace Dfe.Academies.Tests.Common.Seeders
{
    public class MstrContextSeeder
    {
        public static void Seed(MstrContext mstrContext)
        {
            if (!mstrContext.Trusts.Any() && !mstrContext.Establishments.Any() &&
             !mstrContext.EducationEstablishmentTrusts.Any() && !mstrContext.GovernanceRoleTypes.Any() &&
             !mstrContext.EducationEstablishmentGovernances.Any() && !mstrContext.LocalAuthorities.Any())
            {

                // Populate Trust
                var trust1 = new Trust
                {
                    SK = 1,
                    Name = "Trust A",
                    TrustTypeId = mstrContext.TrustTypes.FirstOrDefault()?.SK,
                    GroupUID = "G1",
                    Modified = DateTime.UtcNow,
                    ModifiedBy = "System",
                    UKPRN = "12345678",
                    GroupID = "TR00024"
                };
                var trust2 = new Trust
                {
                    SK = 2,
                    Name = "Trust B",
                    TrustTypeId = mstrContext.TrustTypes.FirstOrDefault()?.SK,
                    GroupUID = "G2",
                    Modified = DateTime.UtcNow,
                    ModifiedBy = "System",
                    UKPRN = "87654321",
                    GroupID = "TR00025"
                };
                mstrContext.Trusts.AddRange(trust1, trust2);

                // Populate EstablishmentStatus
                var openStatus = new EstablishmentStatus
                {
                    SK = 1,
                    Code = "1",
                    Name = "Open"
                };
                var closedStatus = new EstablishmentStatus
                {
                    SK = 2,
                    Code = "2",
                    Name = "Closed"
                };
                mstrContext.EstablishmentStatuses.AddRange(openStatus, closedStatus);

                // Populate Establishment
                var establishment1 = new Establishment
                {
                    SK = 1,
                    URN = 22,
                    EstablishmentName = "School A",
                    LocalAuthorityId = mstrContext.LocalAuthorities.FirstOrDefault()?.SK,
                    EstablishmentTypeId = mstrContext.EstablishmentTypes.FirstOrDefault()?.SK,
                    Latitude = 54.9784,
                    Longitude = -1.6174,
                    MainPhone = "01234567890",
                    Email = "schoolA@example.com",
                    Modified = DateTime.UtcNow,
                    ModifiedBy = "System",
                    ParliamentaryConstituency = "Test Constituency 1",
                    CloseDate = null,
                    EstablishmentStatusId = openStatus.SK,
                    Diocese = "Diocese test 0",
                    DioceseCode = "DR01"
                };

                var establishment2 = new Establishment
                {
                    SK = 2,
                    URN = 33,
                    EstablishmentName = "School B",
                    LocalAuthorityId = mstrContext.LocalAuthorities.FirstOrDefault()?.SK,
                    EstablishmentTypeId = mstrContext.EstablishmentTypes.FirstOrDefault()?.SK,
                    Latitude = 50.3763,
                    Longitude = -4.1427,
                    MainPhone = "09876543210",
                    Email = "schoolB@example.com",
                    Modified = DateTime.UtcNow,
                    ModifiedBy = "System",
                    ParliamentaryConstituency = "Test Constituency 2",
                    CloseDate = null,
                    EstablishmentStatusId = openStatus.SK,
                    Diocese = "Diocese test 1",
                    DioceseCode = "DR03"
                };

                var establishment3 = new Establishment
                {
                    SK = 3,
                    URN = 44,
                    EstablishmentName = "School C",
                    LocalAuthorityId = mstrContext.LocalAuthorities.FirstOrDefault()?.SK,
                    EstablishmentTypeId = mstrContext.EstablishmentTypes.FirstOrDefault()?.SK,
                    Latitude = 53.3763,
                    Longitude = -3.1427,
                    MainPhone = "09876542211",
                    Email = "schoolC@example.com",
                    Modified = DateTime.UtcNow,
                    ModifiedBy = "System",
                    ParliamentaryConstituency = "Test Constituency 3",
                    CloseDate = DateTime.UtcNow,
                    EstablishmentStatusId = closedStatus.SK,
                };

                var establishment4 = new Establishment
                {
                    SK = 4,
                    UKPRN = "10060367",
                    EstablishmentName = "Dan's Plymouth Trust",
                    LocalAuthorityId = mstrContext.LocalAuthorities.FirstOrDefault()?.SK,
                    EstablishmentTypeId = mstrContext.EstablishmentTypes.FirstOrDefault()?.SK,
                    Latitude = 53.3763,
                    Longitude = -3.1427,
                    MainPhone = "09876542211",
                    Email = "schoolC@example.com",
                    Modified = DateTime.UtcNow,
                    ModifiedBy = "System",
                    ParliamentaryConstituency = "Test Constituencyv 4",
                    CloseDate = DateTime.UtcNow,
                    EstablishmentStatusId = closedStatus.SK,
                    Diocese = "Diocese test 2",
                    DioceseCode = "DR05"
                };

                var establishment5 = new Establishment
                {
                    SK = 5,
                    UKPRN = "10067112",
                    EstablishmentName = "The Bishop Fraser Trust",
                    LocalAuthorityId = mstrContext.LocalAuthorities.FirstOrDefault()?.SK,
                    EstablishmentTypeId = mstrContext.EstablishmentTypes.FirstOrDefault()?.SK,
                    Latitude = 53.3763,
                    Longitude = -3.1427,
                    MainPhone = "09876542211",
                    Email = "schoolC@example.com",
                    Modified = DateTime.UtcNow,
                    ModifiedBy = "System",
                    ParliamentaryConstituency = "Test Constituencyv 5",
                    CloseDate = DateTime.UtcNow,
                    EstablishmentStatusId = closedStatus.SK,
                };

                mstrContext.Establishments.AddRange(establishment1, establishment2, establishment3, establishment4, establishment5);

                // Populate EducationEstablishmentTrust
                var educationEstablishmentTrust1 = new EducationEstablishmentTrust
                {
                    SK = 1,
                    EducationEstablishmentId = establishment1.SK!.Value,
                    TrustId = trust1.SK!.Value,
                };
                var educationEstablishmentTrust2 = new EducationEstablishmentTrust
                {
                    SK = 2,
                    EducationEstablishmentId = establishment2.SK!.Value,
                    TrustId = trust2.SK!.Value,

                };
                mstrContext.EducationEstablishmentTrusts.AddRange(educationEstablishmentTrust1, educationEstablishmentTrust2);

                // Populate GovernanceRoleType
                var governanceRoleType1 = new GovernanceRoleType
                { SK = 1, Name = "Chair of Governors", Modified = DateTime.UtcNow, ModifiedBy = "System" };
                var governanceRoleType2 = new GovernanceRoleType
                { SK = 2, Name = "Vice Chair of Governors", Modified = DateTime.UtcNow, ModifiedBy = "System" };
                var governanceRoleType3 = new GovernanceRoleType
                { SK = 3, Name = "Trustee", Modified = DateTime.UtcNow, ModifiedBy = "System" };
                mstrContext.GovernanceRoleTypes.AddRange(governanceRoleType1, governanceRoleType2, governanceRoleType3);

                // Populate EducationEstablishmentGovernance
                var governance1 = new EducationEstablishmentGovernance
                {
                    SK = 1,
                    EducationEstablishmentId = establishment1.SK,
                    GovernanceRoleTypeId = governanceRoleType1.SK,
                    GID = "GID1",
                    Title = "Mr.",
                    Forename1 = "John",
                    Surname = "Doe",
                    Email = "johndoe@example.com",
                    Modified = DateTime.UtcNow,
                    ModifiedBy = "System"
                };
                var governance3 = new EducationEstablishmentGovernance
                {
                    SK = 3,
                    EducationEstablishmentId = establishment1.SK,
                    GovernanceRoleTypeId = governanceRoleType2.SK,
                    GID = "GID2",
                    Title = "Ms.",
                    Forename1 = "Anna",
                    Surname = "Smith",
                    Email = "annasmith@example.com",
                    Modified = DateTime.UtcNow,
                    ModifiedBy = "System"
                };
                mstrContext.EducationEstablishmentGovernances.AddRange(governance1, governance3);

                // Populate TrustGovernance
                var trustGovernance1 = new TrustGovernance
                {
                    SK = 1,
                    TrustId = trust2.SK,
                    GovernanceRoleTypeId = governanceRoleType3.SK,
                    GID = "GID1",
                    Title = "Mr.",
                    Forename1 = "John",
                    Surname = "Wood",
                    Email = "johnWood@example.com",
                    Modified = DateTime.UtcNow,
                    ModifiedBy = "System"
                };
                var trustGovernance2 = new TrustGovernance
                {
                    SK = 2,
                    TrustId = trust2.SK,
                    GovernanceRoleTypeId = governanceRoleType3.SK,
                    GID = "GID1",
                    Title = "Mr.",
                    Forename1 = "Joe",
                    Surname = "Wood",
                    Email = "joeWood@example.com",
                    Modified = DateTime.UtcNow,
                    ModifiedBy = "System"
                };
                mstrContext.TrustGovernances.AddRange(trustGovernance1, trustGovernance2);


                var localAuthority1 = new LocalAuthority
                {
                    SK = 1,
                    Name = "Birmingham",
                    Code = "330"
                };

                var localAuthority2 = new LocalAuthority
                {
                    SK = 2,
                    Name = "Sheffield",
                    Code = "456"
                };

                var localAuthority3 = new LocalAuthority
                {
                    SK = 3,
                    Name = "City of London",
                    Code = "123"
                };

                mstrContext.LocalAuthorities.AddRange(localAuthority1, localAuthority2, localAuthority3);

                // Save changes
                mstrContext.SaveChanges();
            }
        }
    }
}
