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
    public class GetInvitedLeadQueryTests
    {
        private readonly Mock<LeadDbContext> _mockDbContext;
        private readonly GetInvitedLeadQueryHandler _handler;

        public GetInvitedLeadQueryTests()
        {
            _mockDbContext = new Mock<LeadDbContext>();
            _handler = new GetInvitedLeadQueryHandler(_mockDbContext.Object);
        }

        [Fact]
        public async Task Handle_ShouldReturnInvitedLeadsSortedByDateDescending()
        {
            var query = new GetInvitedLeadQuery();

            var leads = new List<Lead>
            {
                new Lead("D1", "S1", "C1", 1000m, "A", "1", "a@a.com"),
                new Lead("D2", "S2", "C2", 2000m, "B", "2", "b@b.com"),
                new Lead("C", "S3", "C3", 500m, "D3", "3", "c@c.com"),
            };

            _mockDbContext.Setup(c => c.Leads).ReturnsDbSet(leads);

            var result = await _handler.Handle(query, CancellationToken.None);

            Assert.NotNull(result);
            var resultList = result.ToList();

            Assert.Equal(2, resultList.Count);

            Assert.Equal(10, resultList.First().Id); 
            Assert.Equal(20, resultList.Last().Id);  

            Assert.All(resultList, dto => Assert.IsType<LeadInvitedDTO>(dto));
        }

        [Fact]
        public async Task Handle_NoInvitedLeads_ShouldReturnEmptyList()
        {
            var query = new GetInvitedLeadQuery();
            var leads = new List<Lead>
            {
                new Lead("D1", "S1", "C1", 1000m, "A", "1", "a@a.com"),
            };

            _mockDbContext.Setup(c => c.Leads).ReturnsDbSet(leads);


            var result = await _handler.Handle(query, CancellationToken.None);

            Assert.NotNull(result);
            Assert.Empty(result);
        }
    }
}