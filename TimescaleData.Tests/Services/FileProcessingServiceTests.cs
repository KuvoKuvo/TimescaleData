using FluentAssertions;
using Moq;
using System;
using System.Collections.Generic;
using System.Text;
using TimescaleData.Application.Common.Interfaces;
using TimescaleData.Application.Services;
using TimescaleData.Domain.Entities;
using TimescaleData.Domain.Repositories;

namespace TimescaleData.Tests.Services
{
    public class FileProcessingServiceTests
    {
        private readonly Mock<ICsvParserService> _csvParserMock = new();
        private readonly Mock<IMetricsCalculatorService> _metricsCalculatorMock = new();
        private readonly Mock<IFileResultRepository> _fileResultRepoMock = new();
        private readonly Mock<IProcessedValueRepository> _processedValueRepoMock = new();
        private readonly Mock<IUnitOfWork> _unitOfWorkMock = new();

        private readonly FileProcessingService _sut;

        public FileProcessingServiceTests()
        {
            _sut = new FileProcessingService(
                _csvParserMock.Object,
                _metricsCalculatorMock.Object,
                _fileResultRepoMock.Object,
                _processedValueRepoMock.Object,
                _unitOfWorkMock.Object
            );
        }

        [Fact]
        public async Task ProcessAndSaveCsvAsync_WhenValidCsv_ShouldCommitTransactionAndReturnDto()
        {
            var fileName = "test.csv";
            using var stream = new MemoryStream();
            var parsedValues = new List<ProcessedValue>
            {
                new(DateTime.UtcNow, 1.0, 100.0)
            };
            var fileResult = new FileResult(fileName, 10.0, DateTime.UtcNow, 1.0, 100.0, 100.0, 100.0, 100.0, parsedValues);

            _csvParserMock
                .Setup(p => p.ParseAndValidateStreamAsync(stream, It.IsAny<CancellationToken>()))
                .ReturnsAsync(parsedValues);

            _metricsCalculatorMock
                .Setup(c => c.CalculateMetrics(fileName, parsedValues))
                .Returns(fileResult);

            var result = await _sut.ProcessAndSaveCsvAsync(fileName, stream, TestContext.Current.CancellationToken);

            result.Should().NotBeNull();
            result.FileName.Should().Be(fileName);
            result.AvgValue.Should().Be(100.0);

            _unitOfWorkMock.Verify(u => u.BeginTransactionAsync(It.IsAny<CancellationToken>()), Times.Once);
            _fileResultRepoMock.Verify(r => r.DeleteByFileNameAsync(fileName, It.IsAny<CancellationToken>()), Times.Once);
            _fileResultRepoMock.Verify(r => r.AddAsync(fileResult, It.IsAny<CancellationToken>()), Times.Once);
            _unitOfWorkMock.Verify(u => u.CommitAsync(It.IsAny<CancellationToken>()), Times.Once);
            _unitOfWorkMock.Verify(u => u.RollbackAsync(It.IsAny<CancellationToken>()), Times.Never);
        }

        [Fact]
        public async Task ProcessAndSaveCsvAsync_WhenDbFails_ShouldRollbackTransactionAndThrow()
        {
            var fileName = "error.csv";
            using var stream = new MemoryStream();
            var parsedValues = new List<ProcessedValue>();
            var fileResult = new FileResult(fileName, 0, DateTime.UtcNow, 0, 0, 0, 0, 0, parsedValues);

            _csvParserMock
                .Setup(p => p.ParseAndValidateStreamAsync(stream, It.IsAny<CancellationToken>()))
                .ReturnsAsync(parsedValues);

            _metricsCalculatorMock
                .Setup(c => c.CalculateMetrics(fileName, parsedValues))
                .Returns(fileResult);

            _fileResultRepoMock
                .Setup(r => r.AddAsync(fileResult, It.IsAny<CancellationToken>()))
                .ThrowsAsync(new Exception("Database connection failed"));

            Func<Task> act = async () => await _sut.ProcessAndSaveCsvAsync(fileName, stream);

            await act.Should().ThrowAsync<Exception>().WithMessage("Database connection failed");

            _unitOfWorkMock.Verify(u => u.RollbackAsync(It.IsAny<CancellationToken>()), Times.Once);
            _unitOfWorkMock.Verify(u => u.CommitAsync(It.IsAny<CancellationToken>()), Times.Never);
        }
    }
}
