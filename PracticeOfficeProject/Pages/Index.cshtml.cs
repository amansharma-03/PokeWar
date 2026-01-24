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
        Pokemons = _context.Pokemons
            .Select(p => new Pokemon
            {
                Id = p.Id,
                Name = p.Name,
                Type = p.Type,
                Hp = p.Hp,
                Attack = p.Attack,
                Defense = p.Defense,
                Speed = p.Speed,
                ImageUrl =
                    $"https://raw.githubusercontent.com/PokeAPI/sprites/master/sprites/pokemon/other/official-artwork/{p.Id}.png"
            })
            .ToList();
    }
}

   