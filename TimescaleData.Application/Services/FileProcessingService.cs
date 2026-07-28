using TimescaleData.Application.Common.Interfaces;
using TimescaleData.Application.DTOs;
using TimescaleData.Domain.Models;
using TimescaleData.Domain.Repositories;

namespace TimescaleData.Application.Services
{
    public class FileProcessingService : IFileProcessingService
    {
        private readonly ICsvParserService _csvParserService;
        private readonly IMetricsCalculatorService _metricsCalculatorService;
        private readonly IFileResultRepository _fileResultRepository;
        private readonly IProcessedValueRepository _processedValueRepository;
        private readonly IUnitOfWork _unitOfWork;

        public FileProcessingService(
            ICsvParserService csvParserService,
            IMetricsCalculatorService metricsCalculatorService,
            IFileResultRepository fileResultRepository,
            IProcessedValueRepository processedValueRepository,
            IUnitOfWork unitOfWork)
        {
            _csvParserService = csvParserService;
            _metricsCalculatorService = metricsCalculatorService;
            _fileResultRepository = fileResultRepository;
            _processedValueRepository = processedValueRepository;
            _unitOfWork = unitOfWork;
        }

        public async Task<FileResultDto> ProcessAndSaveCsvAsync(string fileName, Stream fileStream, CancellationToken cancellationToken = default)
        {
            var parsedValues = await _csvParserService.ParseAndValidateStreamAsync(fileStream, cancellationToken);

            var fileResult = _metricsCalculatorService.CalculateMetrics(fileName, parsedValues);

            await _unitOfWork.BeginTransactionAsync(cancellationToken);

            try
            {
                await _fileResultRepository.DeleteByFileNameAsync(fileName, cancellationToken);
                await _unitOfWork.SaveChangesAsync(cancellationToken);

                await _fileResultRepository.AddAsync(fileResult, cancellationToken);
                await _unitOfWork.SaveChangesAsync(cancellationToken);

                await _processedValueRepository.BulkInsertAsync(fileResult.Values, cancellationToken);
                await _unitOfWork.CommitAsync(cancellationToken);
            }
            catch
            {
                await _unitOfWork.RollbackAsync(cancellationToken);
                throw;
            }

            return MapToFileResultDto(fileResult);
        }

        public async Task<IReadOnlyList<FileResultDto>> GetFilteredResultsAsync(ResultFilter filter, CancellationToken cancellationToken = default)
        {
            var results = await _fileResultRepository.GetFilteredAsync(filter, cancellationToken);
            return results.Select(MapToFileResultDto).ToList();
        }

        public async Task<IReadOnlyList<ProcessedValueDto>> GetLatestValuesByFileNameAsync(string fileName, CancellationToken cancellationToken = default)
        {
            var values = await _processedValueRepository.GetLatestByFileNameAsync(fileName, 10, cancellationToken);
            return values.Select(v => new ProcessedValueDto(v.Id, v.Date, v.ExecutionTime, v.Value)).ToList();
        }

        private static FileResultDto MapToFileResultDto(Domain.Entities.FileResult entity)
        {
            return new FileResultDto(
                entity.Id,
                entity.FileName,
                entity.TimeDeltaSeconds,
                entity.FirstOperationDate,
                entity.AvgExecutionTime,
                entity.AvgValue,
                entity.MedianValue,
                entity.MaxValue,
                entity.MinValue,
                entity.ProcessedAt
            );
        }
    }
}
