using Microsoft.AspNetCore.Mvc.RazorPages;

namespace Cap03_20135798.Pages
{
    public class ClientesModel : PageModel
    {
        public string NombreVisitante { get; set; } = string.Empty;
        public string[] Clientes { get; set; } = Array.Empty<string>();

        public void OnGet()
        {
            NombreVisitante = "Castro";
            Clientes = new string[]
            {
                "Nayid Bukele",
                "Carlos Marmol",
                "Jose Aguiluz",
                "jose Jose",
                "Estiven Platero"
            };
        }
    }
}