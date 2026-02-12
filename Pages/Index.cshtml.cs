using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace AplicacaoWebProdutos.Pages
{
    public class IndexModel : PageModel
    {
       
        public List<Produto> Produtos { get; set; } = new();

        public void OnGet()
        {
            
            Produtos.Add(new Produto { Nome = "Notebook Dell", Preco = 3500.00m });
            Produtos.Add(new Produto { Nome = "Mouse Logitech", Preco = 150.00m });
            Produtos.Add(new Produto { Nome = "Teclado Mecânico", Preco = 250.00m });
        }
    }

    // Classe simples para representar um produto
    public class Produto
    {
        public string Nome { get; set; } = "";
        public decimal Preco { get; set; }
    }
}