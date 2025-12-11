using Moq;
using Xunit;
using Moq.EntityFrameworkCore;
using TesteTecnico.Application.Queries;
using TesteTecnico.Application.DTOs;
using TesteTecnico.Domain.Aggregates;
using TesteTecnico.Infrastructure.Data;
using System;

namespace TesteTecnico.Tests.Application.Queries
{
    public class GetAcceptedLeadQueryTests
    {
        private readonly Mock<LeadDbContext> _mockDbContext;
        private readonly GetAcceptedLeadQueryHandler _handler;

        public GetAcceptedLeadQueryTests()
        {
            _mockDbContext = new Mock<LeadDbContext>();
            _handler = new GetAcceptedLeadQueryHandler(_mockDbContext.Object);
        }

        [Fact]
        public async Task Handle_ShouldReturnOnlyAcceptedLeads()
        {
            var query = new GetAcceptedLeadQuery();

            var leads = new List<Lead>
            {
                new Lead("S1", "C1", "D1", 800m, "1", "a@a.com", "A"),

                new Lead("S2", "C2", "D2", 1500m, "2", "b@b.com", "B"),

                new Lead("S3", "C3", "D3", 15, "3", "c@c.com", "C"),
            };

            _mockDbContext.Setup(c => c.Leads).ReturnsDbSet(leads);

            // Act
            var result = await _handler.Handle(query, CancellationToken.None);

            // Assert
            Assert.NotNull(result);
            var resultList = result.ToList();

            // Verifica se o filtro do LINQ (.Where(l => l.Status == LeadStatus.Accepted)) funcionou
            Assert.Equal(2, resultList.Count);

            // Verifica se o Select/Mapeamento manual para DTOs funcionou, 
            // conferindo o tipo e o valor finalPrice
            Assert.All(resultList, dto => Assert.IsType<LeadAcceptedDTO>(dto));
            Assert.Equal(800m, resultList.First().FinalPrice);
        }

        [Fact]
        public async Task Handle_NoAcceptedLeads_ShouldReturnEmptyList()
        {
            // Arrange
            var query = new GetAcceptedLeadQuery();
            var emptyLeads = new List<Lead>();

            // Setup do DbContext com uma lista vazia
            _mockDbContext.Setup(c => c.Leads).ReturnsDbSet(emptyLeads);

            // Act
            var result = await _handler.Handle(query, CancellationToken.None);

            // Assert
            Assert.NotNull(result);
            Assert.Empty(result);
        }
    }
}