using Microsoft.AspNetCore.Mvc.RazorPages;
using PracticeOfficeProject.Data;
using System.Collections.Generic;
using System.Linq;

public class IndexModel : PageModel
{
    private readonly AppDbContext _context;

    public IndexModel(AppDbContext context)
    {
        _context = context;
    }

    public List<Pokemon> Pokemons { get; set; }

    public void OnGet()
    {
        Pokemons = _context.Pokemons.ToList();
        HttpContext.Session.SetString("test", "hello");
        var value = HttpContext.Session.GetString("test");
    }
}

   