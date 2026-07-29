using System.Net.Mime;
using Microsoft.AspNetCore.Mvc;
using TimescaleData.Application.Common.Interfaces;
using TimescaleData.Application.DTOs;
using TimescaleData.Domain.Models;
using TimescaleData.Domain.Repositories;

namespace TimescaleData.Api.Controllers
{
    [ApiController]
    [Route("api/v1/files")]
    [Produces(MediaTypeNames.Application.Json)]
    public class FilesController : ControllerBase
    {
        private readonly IFileProcessingService _fileProcessingService;

        public FilesController(IFileProcessingService fileProcessingService)
        {
            _fileProcessingService = fileProcessingService;
        }

        /// <summary>
        /// Загрузка и обработка CSV-файла с метриками и сохранением в БД
        /// </summary>
        /// <remarks>
        /// Принимает CSV файл в формате Date;ExecutionTime;Value
        /// Если файл с таким именем уже существовал, прошлые значения перезаписываются
        /// </remarks>
        /// <param name="file">Загружаемый CSV файл</param>
        /// <param name="cancellationToken">Токен отмены</param>
        [HttpPost("upload")]
        [Consumes("multipart/form-data")]
        [ProducesResponseType(typeof(FileResultDto), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status400BadRequest)]
        public async Task<IActionResult> UploadCsv(IFormFile? file, CancellationToken cancellationToken)
        {
            if(file == null || file.Length == 0)
            {
                return BadRequest(new ProblemDetails
                {
                    Status = StatusCodes.Status400BadRequest,
                    Title = "Файл не передан",
                    Detail = "Пожалуйста, выберите корректный файл CSV для загрузки"
                });
            }

            if(!file.FileName.EndsWith(".csv", StringComparison.OrdinalIgnoreCase))
            {
                return BadRequest(new ProblemDetails
                {
                    Status = StatusCodes.Status400BadRequest,
                    Title = "Некорректный формат файла",
                    Detail = "Файл должен иметь расширение .csv"
                });
            }

            using var stream = file.OpenReadStream();
            var result = await _fileProcessingService.ProcessAndSaveCsvAsync(file.FileName, stream, cancellationToken);

            return Ok(result);
        }

        /// <summary>
        /// Получение списка обработанных результатов по фильтрам
        /// </summary>
        /// <param name="filter">Критерии фильтрации (имя файла, диапазоны дат и показателей)</param>
        /// <param name="cancellationToken">Токен отмены</param>
        [HttpGet("results")]
        [ProducesResponseType(typeof(IReadOnlyList<FileResultDto>), StatusCodes.Status200OK)]
        public async Task<IActionResult> GetResults([FromQuery] ResultFilter filter, CancellationToken cancellationToken)
        {
            var results = await _fileProcessingService.GetFilteredResultsAsync(filter, cancellationToken);
            return Ok(results);
        }

        /// <summary>
        /// Получение последних 10 значений из таблицы Values для выбранного файла
        /// </summary>
        /// <param name="fileName">Имя файла</param>
        /// <param name="cancellationToken">Токен отмены</param>
        [HttpGet("{fileName}/latest-values")]
        [ProducesResponseType(typeof(IReadOnlyList<ProcessedValueDto>), StatusCodes.Status200OK)]
        public async Task<IActionResult> GetLatestValues(string fileName, CancellationToken cancellationToken)
        {
            var values = await _fileProcessingService.GetLatestValuesByFileNameAsync(fileName, cancellationToken);
            return Ok(values);
        }
    }
}
