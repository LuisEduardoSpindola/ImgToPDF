using ImgToPDF.Helpers;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace ImgToPDF.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ConversorPdfController : ControllerBase
    {
        public async Task<ActionResult> Conversor() 
        {
            var basePath = Directory.GetCurrentDirectory();
            var arquivoPath = Path.Combine(basePath, "uploads", "teste.docx");

            PdfHelper.ConvertPDF(arquivoPath, null);

            return File(arquivoPath, "application/pdf", "test.pdf");
        }
    }
}
