using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using PracticeOfficeProject.Data;

namespace PracticeOfficeProject.Pages
{
    public class PokemonBattleModel : PageModel
    {
        private readonly AppDbContext _context;

        public PokemonBattleModel(AppDbContext context)
        {
            _context = context;
        }

        public Pokemon UserPokemon { get; set; }
        public Pokemon ComputerPokemon { get; set; }

        public string Result { get; set; }
        public string ResultDetail { get; set; } // For the specific text message
        public int UserScore { get; set; }
        public bool IsGameOver { get; set; } // Tracks if the game has ended

        public void OnGet()
        {
            // Load state from session
            UserPokemon = HttpContext.Session.GetObject<Pokemon>("user");
            ComputerPokemon = HttpContext.Session.GetObject<Pokemon>("computer");
            UserScore = HttpContext.Session.GetInt32("userScore") ?? 0;
            Result = HttpContext.Session.GetString("result") ?? "";
            ResultDetail = HttpContext.Session.GetString("resultDetail") ?? "";
            IsGameOver = HttpContext.Session.GetString("isGameOver") == "true";
        }

        public IActionResult OnPostStart()
        {
            // Reset everything for a new game
            StartNewRound();
            UserScore = 0;
            HttpContext.Session.SetInt32("userScore", 0);

            // Clear previous results
            Result = "";
            ResultDetail = "";
            IsGameOver = false;
            HttpContext.Session.SetString("result", "");
            HttpContext.Session.SetString("resultDetail", "");
            HttpContext.Session.SetString("isGameOver", "false");

            return Page();
        }

        public IActionResult OnPostChoose(string stat)
        {
            // 1. Simulate "Thinking" Delay for the Loader
            System.Threading.Thread.Sleep(1500);

            UserPokemon = HttpContext.Session.GetObject<Pokemon>("user");
            ComputerPokemon = HttpContext.Session.GetObject<Pokemon>("computer");
            UserScore = HttpContext.Session.GetInt32("userScore") ?? 0;

            int userValue = GetStat(UserPokemon, stat);
            int computerValue = GetStat(ComputerPokemon, stat);

            if (userValue >= computerValue) // User Wins (Tie goes to user for now)
            {
                UserScore++;
                Result = "You Won!";
                // Format: User won because [Attack] 85 > [70]
                ResultDetail = $"User won because [{stat}] {userValue} > [{computerValue}]";

                // Immediately prepare NEXT round
                StartNewRound();
                IsGameOver = false;
            }
            else // Computer Wins
            {
                Result = "Game Over";
                ResultDetail = $"Computer won because [{stat}] {computerValue} > [{userValue}]";

                // Keep CURRENT Pokemon so we can reveal them
                IsGameOver = true;
            }

            // Save State
            HttpContext.Session.SetInt32("userScore", UserScore);
            HttpContext.Session.SetString("result", Result);
            HttpContext.Session.SetString("resultDetail", ResultDetail);
            HttpContext.Session.SetString("isGameOver", IsGameOver ? "true" : "false");

            return Page();
        }

        private void StartNewRound()
        {
            var pokemons = _context.Pokemons.ToList();
            Random r = new Random();

            // Pick new Pokemon
            UserPokemon = pokemons[r.Next(pokemons.Count)];
            ComputerPokemon = pokemons[r.Next(pokemons.Count)];

            // Save to Session
            HttpContext.Session.SetObject("user", UserPokemon);
            HttpContext.Session.SetObject("computer", ComputerPokemon);
        }

        private int GetStat(Pokemon p, string stat)
        {
            return stat switch
            {
                "Attack" => p.Attack,
                "Defense" => p.Defense,
                "Speed" => p.Speed,
                "Hp" => p.Hp,
                _ => 0
            };
        }
    }
}