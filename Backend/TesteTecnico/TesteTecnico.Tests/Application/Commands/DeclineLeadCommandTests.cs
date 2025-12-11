using Moq;
using TesteTecnico.Application.Commands;
using TesteTecnico.Domain.Aggregates;
using TesteTecnico.Domain.Interfaces;
using Xunit;

namespace TesteTecnico.Tests.Application.Commands
{
    public class DeclineLeadCommandTests
    {
        private readonly Mock<ILeadRepository> _mockLeadRepository;
        private readonly DeclineLeadCommandHandler _handler;

        public DeclineLeadCommandTests()
        {
            _mockLeadRepository = new Mock<ILeadRepository>();
            _handler = new DeclineLeadCommandHandler(_mockLeadRepository.Object);
        }

        [Fact]
        public async Task Handle_ValidCommand_ShouldDeclineLeadAndSave()
        {
            long leadId = 2;
            var command = new DeclineLeadCommand(leadId);

            var mockUow = new Mock<IUnitOfWork>();
            mockUow.Setup(u => u.CommitAsync(It.IsAny<CancellationToken>())).ReturnsAsync(true);
            _mockLeadRepository.SetupGet(r => r.UnitOfWork).Returns(mockUow.Object);

            var lead = new Lead(
                price: 500.00m,
                suburb: "Test", category: "Test", description: "Test",
                contactFullName: "Test", contactPhoneNumber: "Test", contactEmail: "test2@example.com"
            );

            _mockLeadRepository.Setup(r => r.GetByIdAsync(leadId)).ReturnsAsync(lead);

            await _handler.Handle(command, CancellationToken.None);

            Assert.Equal(LeadStatus.Declined, lead.Status);

            _mockLeadRepository.Verify(r => r.Update(lead), Times.Once);
            _mockLeadRepository.Verify(r => r.UnitOfWork.CommitAsync(It.IsAny<CancellationToken>()), Times.Once);
        }

        [Fact]
        public async Task Handle_LeadNotFound_ShouldThrowException()
        {
            long leadId = 99;
            var command = new DeclineLeadCommand(leadId);

            _mockLeadRepository.Setup(r => r.GetByIdAsync(leadId)).ReturnsAsync((Lead)null);

            var exception = await Assert.ThrowsAsync<InvalidOperationException>(
                () => _handler.Handle(command, CancellationToken.None)
            );

            Assert.Contains($"Lead ID {leadId} not found", exception.Message);

            _mockLeadRepository.Verify(r => r.Update(It.IsAny<Lead>()), Times.Never);
            _mockLeadRepository.Verify(r => r.UnitOfWork.CommitAsync(It.IsAny<CancellationToken>()), Times.Never);
        }

        [Fact]
        public async Task Handle_InvalidStatus_ShouldThrowException()
        {
            long leadId = 1;
            var command = new DeclineLeadCommand(leadId);

            var lead = new Lead(
                price: 500.00m,
                suburb: "Test", category: "Test", description: "Test",
                contactFullName: "Test", contactPhoneNumber: "Test", contactEmail: "test2@example.com"
            );

            _mockLeadRepository.Setup(r => r.GetByIdAsync(leadId)).ReturnsAsync(lead);

            var exception = await Assert.ThrowsAsync<InvalidOperationException>(
                () => _handler.Handle(command, CancellationToken.None)
            );

            Assert.Contains("nao esta no status esperado", exception.Message);

            _mockLeadRepository.Verify(r => r.Update(It.IsAny<Lead>()), Times.Never);
            _mockLeadRepository.Verify(r => r.UnitOfWork.CommitAsync(It.IsAny<CancellationToken>()), Times.Never);
        }
    }
}