using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace AplicacaoWebProdutos.Pages
{
    public class AddProductModel : PageModel
    {
        // Propriedades para o formulário 
        [BindProperty]
        public string Nome { get; set; } = "";

        [BindProperty]
        public decimal Preco { get; set; }

        // Flag para controlar se mostra os dados após submit
        public bool ProdutoCadastrado { get; set; } = false;

        
        public void OnGet()
        {
            
        }

        // Método chamado quando o formulário é enviado 
        public void OnPost()
        {
            
            if (string.IsNullOrWhiteSpace(Nome))
            {
                ModelState.AddModelError("Nome", "O nome é obrigatório.");
                return;
            }

            if (Preco <= 0)
            {
                ModelState.AddModelError("Preco", "O preço deve ser maior que zero.");
                return;
            }

            // Se passou na validação, marca como cadastrado
            ProdutoCadastrado = true;
            
        }
    }
}