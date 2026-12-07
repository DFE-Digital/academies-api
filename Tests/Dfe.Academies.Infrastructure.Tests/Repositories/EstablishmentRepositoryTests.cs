using Dfe.Academies.Domain.Establishment;
using Dfe.Academies.Infrastructure;
using Dfe.Academies.Infrastructure.Repositories;
using FluentAssertions;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;

namespace Dfe.Academies.Infrastructure.Tests.Repositories
{
    public class EstablishmentRepositoryTests : IDisposable
    {
        private readonly SqliteConnection _mstrConnection;
        private readonly SqliteConnection _misMstrConnection;
        private readonly MstrContext _context;
        private readonly MisMstrContext _misMstrContext;
        private readonly EstablishmentRepository _sut;

        public EstablishmentRepositoryTests()
        {
            _mstrConnection = new SqliteConnection("DataSource=:memory:");
            _mstrConnection.Open();
            _misMstrConnection = new SqliteConnection("DataSource=:memory:");
            _misMstrConnection.Open();

            var mstrOptions = new DbContextOptionsBuilder<MstrContext>()
                .UseSqlite(_mstrConnection)
                .Options;
            var misMstrOptions = new DbContextOptionsBuilder<MisMstrContext>()
                .UseSqlite(_misMstrConnection)
                .Options;

            _context = new MstrContext(mstrOptions);
            _context.Database.EnsureCreated();

            _misMstrContext = new MisMstrContext(misMstrOptions);
            _misMstrContext.Database.EnsureCreated();

            _sut = new EstablishmentRepository(_context, _misMstrContext);
        }

        public void Dispose()
        {
            _context.Dispose();
            _misMstrContext.Dispose();
            _mstrConnection.Dispose();
            _misMstrConnection.Dispose();
            GC.SuppressFinalize(this);
        }

        [Fact]
        public async Task GetByLocalAuthority_ReturnsOnlyOpenEstablishmentsWithGroupTypeCode4ForAuthority()
        {
            var requestedAuthority = new LocalAuthority { SK = 1, Code = "123", Name = "Requested Authority" };
            var otherAuthority = new LocalAuthority { SK = 2, Code = "456", Name = "Other Authority" };
            _context.EstablishmentGroupTypes.AddRange(
                new EstablishmentGroupType { SK = 1, Code = "4", Name = "Group type 4" },
                new EstablishmentGroupType { SK = 2, Code = "2", Name = "Group type 2" });
            _context.LocalAuthorities.AddRange(requestedAuthority, otherAuthority);
            _context.Establishments.AddRange(
                new Establishment
                {
                    SK = 10,
                    URN = 100001,
                    EstablishmentName = "Open school",
                    LocalAuthorityId = requestedAuthority.SK,
                    EstablishmentGroupTypeId = 1
                },
                new Establishment
                {
                    SK = 11,
                    URN = 100002,
                    EstablishmentName = "Closed school",
                    LocalAuthorityId = requestedAuthority.SK,
                    EstablishmentGroupTypeId = 1,
                    CloseDate = new DateTime(2020, 1, 1)
                },
                new Establishment
                {
                    SK = 12,
                    URN = 100003,
                    EstablishmentName = "School in another authority",
                    LocalAuthorityId = otherAuthority.SK,
                    EstablishmentGroupTypeId = 1
                },
                new Establishment
                {
                    SK = 13,
                    URN = 100004,
                    EstablishmentName = "Open school with group type code 2",
                    LocalAuthorityId = requestedAuthority.SK,
                    EstablishmentGroupTypeId = 2
                });
            await _context.SaveChangesAsync();

            var result = await _sut.GetByLocalAuthority("123", CancellationToken.None);

            result.Should().ContainSingle();
            result[0].SK.Should().Be(10);
            result[0].URN.Should().Be(100001);
            result[0].EstablishmentName.Should().Be("Open school");
            result[0].LocalAuthority.Should().NotBeNull();
            result[0].LocalAuthority!.Code.Should().Be("123");
            result[0].LocalAuthority!.Name.Should().Be("Requested Authority");
        }

        [Fact]
        public async Task GetByLocalAuthority_WhenNoOpenEstablishmentsMatch_ReturnsEmptyList()
        {
            var localAuthority = new LocalAuthority { SK = 1, Code = "123", Name = "Requested Authority" };
            _context.LocalAuthorities.Add(localAuthority);
            _context.Establishments.Add(new Establishment
            {
                SK = 10,
                URN = 100001,
                EstablishmentName = "Closed school",
                LocalAuthorityId = localAuthority.SK,
                CloseDate = new DateTime(2020, 1, 1)
            });
            await _context.SaveChangesAsync();

            var result = await _sut.GetByLocalAuthority("123", CancellationToken.None);

            result.Should().BeEmpty();
        }
    }
}
