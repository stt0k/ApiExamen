using ApiExamen.Helpers;
using ApiExamen.Models;
using Microsoft.AspNetCore.Mvc;
using FileInfoModel = ApiExamen.Models.FileInfo;

namespace ApiExamen.Controllers
{
    [ApiController]
    [Route("api/TestingFiles")]
    public class FileController(HelperImages helperImages) : ControllerBase
    {
        [HttpPost("")]
        [Consumes("application/json")]
        public async Task<ActionResult<FileInfoModel>> Upload([FromBody] BlobModel model, CancellationToken cancellationToken)
        {
            if (model == null)
            {
                return BadRequest("Body is required.");
            }

            FileInfoModel result = await helperImages.UploadImageBase64Async(model, cancellationToken);
            return Ok(result);
        }

        [HttpGet("Images")]
        public async Task<ActionResult<IReadOnlyList<FileInfoModel>>> GetFiles(CancellationToken cancellationToken)
        {
            IReadOnlyList<FileInfoModel> files = await helperImages.GetImagesAsync(cancellationToken);
            return Ok(files);
        }
    }
}