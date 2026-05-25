using Microsoft.AspNetCore.Mvc.RazorPages;

namespace Cap03_20135798.Pages
{
    public class IndexModel : PageModel
    {
        public string NombreVisitante { get; set; } = string.Empty;

        public void OnGet()
        {
            NombreVisitante = "Castro";
        }
    }
}