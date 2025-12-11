using Moq;
using TesteTecnico.Application.Commands;
using TesteTecnico.Domain.Aggregates;
using TesteTecnico.Domain.Interfaces;
using Xunit;

namespace TesteTecnico.Tests.Application.Commands
{
    public class AcceptLeadCommandTests
    {
        private readonly Mock<ILeadRepository> _mockLeadRepository;
        private readonly AcceptLeadCommandHandler _handler;
        private readonly IEmailService _emailService;

        public AcceptLeadCommandTests()
        {
            _mockLeadRepository = new Mock<ILeadRepository>();
            // Assume que AcceptLeadCommandHandler aceita ILeadRepository
            _handler = new AcceptLeadCommandHandler(_mockLeadRepository.Object, _emailService);
        }

        [Fact]
        public async Task Accept_WhenLeadIsInvitedAndPriceIsOver500_ShouldApplyDiscountAndCommit()
        {
            // Arrange
            long leadId = 1;
            decimal originalPrice = 1000.00m;
            decimal expectedFinalPrice = originalPrice * 0.9m; // 10% de desconto

            var command = new AcceptLeadCommand(leadId);

            var mockUow = new Mock<IUnitOfWork>();
            mockUow.Setup(u => u.CommitAsync(It.IsAny<CancellationToken>())).ReturnsAsync(true);
            _mockLeadRepository.SetupGet(r => r.UnitOfWork).Returns(mockUow.Object);

            // Lead no Status CORRETO e Preço > 500
            var lead = new Lead(
                price: originalPrice,
                suburb: "Test", category: "Test", description: "Test",
                contactFullName: "Test", contactPhoneNumber: "Test", contactEmail: "test1@example.com"
            );

            _mockLeadRepository.Setup(r => r.GetByIdAsync(leadId)).ReturnsAsync(lead);

            // Act
            await _handler.Handle(command, CancellationToken.None);

            // Assert
            Assert.Equal(LeadStatus.Accepted, lead.Status);
            Assert.Equal(expectedFinalPrice, lead.FinalPrice); // Verifica o desconto

            _mockLeadRepository.Verify(r => r.Update(lead), Times.Once);
            _mockLeadRepository.Verify(r => r.UnitOfWork.CommitAsync(It.IsAny<CancellationToken>()), Times.Once);
        }

        [Fact]
        public async Task Accept_WhenLeadIsInvitedAndPriceIsUnder500_ShouldNotApplyDiscountAndCommit()
        {
            // Arrange
            long leadId = 2;
            decimal originalPrice = 450.00m; // Preço <= 500, sem desconto
            decimal expectedFinalPrice = originalPrice;

            var command = new AcceptLeadCommand(leadId);

            var mockUow = new Mock<IUnitOfWork>();
            mockUow.Setup(u => u.CommitAsync(It.IsAny<CancellationToken>())).ReturnsAsync(true);
            _mockLeadRepository.SetupGet(r => r.UnitOfWork).Returns(mockUow.Object);

            // Lead no Status CORRETO e Preço <= 500
            var lead = new Lead(
                price: originalPrice,
                suburb: "Test", category: "Test", description: "Test",
                contactFullName: "Test", contactPhoneNumber: "Test", contactEmail: "test2@example.com"
            );

            _mockLeadRepository.Setup(r => r.GetByIdAsync(leadId)).ReturnsAsync(lead);

            // Act
            await _handler.Handle(command, CancellationToken.None);

            // Assert
            Assert.Equal(LeadStatus.Accepted, lead.Status);
            Assert.Equal(expectedFinalPrice, lead.FinalPrice); // Verifica que o preço final é igual ao original

            _mockLeadRepository.Verify(r => r.Update(lead), Times.Once);
            _mockLeadRepository.Verify(r => r.UnitOfWork.CommitAsync(It.IsAny<CancellationToken>()), Times.Once);
        }

        [Fact]
        public async Task Accept_WhenLeadNotFound_ShouldThrowInvalidOperationException()
        {
            // Arrange
            long leadId = 99;
            var command = new AcceptLeadCommand(leadId);

            // Setup: Retorna null
            _mockLeadRepository.Setup(r => r.GetByIdAsync(leadId)).ReturnsAsync((Lead)null);

            // Act & Assert (Exceção)
            var exception = await Assert.ThrowsAsync<InvalidOperationException>(
                () => _handler.Handle(command, CancellationToken.None)
            );

            Assert.Contains($"Lead ID {leadId} not found", exception.Message);

            _mockLeadRepository.Verify(r => r.Update(It.IsAny<Lead>()), Times.Never);
            _mockLeadRepository.Verify(r => r.UnitOfWork.CommitAsync(It.IsAny<CancellationToken>()), Times.Never);
        }

        [Fact]
        public async Task Accept_WhenLeadStatusIsNotInvited_ShouldThrowInvalidOperationException()
        {
            // Arrange
            long leadId = 3;
            var command = new AcceptLeadCommand(leadId);

            // Lead no Status INCORRETO (ex: Rejected)
            var lead = new Lead(
                price: 500.00m,
                suburb: "Test", category: "Test", description: "Test",
                contactFullName: "Test", contactPhoneNumber: "Test", contactEmail: "test3@example.com"
            );

            _mockLeadRepository.Setup(r => r.GetByIdAsync(leadId)).ReturnsAsync(lead);

            // Act & Assert (Exceção)
            var exception = await Assert.ThrowsAsync<InvalidOperationException>(
                () => _handler.Handle(command, CancellationToken.None)
            );

            Assert.Contains("nao esta no status esperado", exception.Message);

            _mockLeadRepository.Verify(r => r.Update(It.IsAny<Lead>()), Times.Never);
            _mockLeadRepository.Verify(r => r.UnitOfWork.CommitAsync(It.IsAny<CancellationToken>()), Times.Never);
        }
    }
}