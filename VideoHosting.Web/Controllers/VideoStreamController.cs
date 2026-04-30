using MediatR;
using Microsoft.AspNetCore.Mvc;
using VideoHosting.Application.Videos.Commands;
using VideoHosting.Application.Videos.Queries;
using VideoHosting.Application.Common.Exceptions;

namespace VideoHosting.Web.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class VideoStreamController : ControllerBase
    {
        private readonly IMediator _mediator;

        public VideoStreamController(IMediator mediator)
        {
            _mediator = mediator;
        }

        [HttpGet("stream/{videoId:guid}")]
        public async Task<IActionResult> StreamVideo(Guid videoId)
        {
            try
            {
                var result = await _mediator.Send(new GetVideoStreamQuery { VideoId = videoId });

                // Поддержка Range-запросов (для перемотки)
                Request.Headers.TryGetValue("Range", out var rangeHeader);
                if (!string.IsNullOrEmpty(rangeHeader))
                {
                    // Парсинг Range: bytes=start-end
                    var range = rangeHeader.ToString().Replace("bytes=", "").Split('-');
                    long start = 0;
                    long end = result.FileLength - 1;

                    if (range.Length > 0 && long.TryParse(range[0], out start))
                    {
                        if (range.Length > 1 && !string.IsNullOrEmpty(range[1]) && long.TryParse(range[1], out end))
                            end = Math.Min(end, result.FileLength - 1);
                        else
                            end = result.FileLength - 1;

                        var length = end - start + 1;
                        // Устанавливаем заголовки для частичного контента
                        Response.StatusCode = 206; // Partial Content
                        Response.Headers.Add("Content-Range", $"bytes {start}-{end}/{result.FileLength}");
                        Response.Headers.Add("Accept-Ranges", "bytes");
                        Response.ContentLength = length;
                        Response.ContentType = result.ContentType;

                        // Смещаем поток на нужную позицию
                        result.Stream.Seek(start, SeekOrigin.Begin);
                        // Копируем только запрошенный диапазон
                        await result.Stream.CopyToAsync(HttpContext.Response.Body, (int)length, HttpContext.RequestAborted);
                        return new EmptyResult();
                    }
                }

                // Полная отдача (если Range отсутствует)
                Response.ContentLength = result.FileLength;
                Response.ContentType = result.ContentType;
                Response.Headers.Add("Accept-Ranges", "bytes");
                await result.Stream.CopyToAsync(HttpContext.Response.Body, HttpContext.RequestAborted);
                return new EmptyResult();
            }
            catch (NotFoundException)
            {
                return NotFound();
            }
            catch (Exception)
            {
                return StatusCode(500);
            }
        }
    }
}
