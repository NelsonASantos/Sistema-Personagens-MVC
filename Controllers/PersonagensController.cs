using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SistemaPersonagensMVC.Data;
using SistemaPersonagensMVC.Models;

namespace SistemaPersonagensMVC.Controllers
{
    public class PersonagensController : Controller
    {
        private readonly AppDbContext _context;

        public PersonagensController(AppDbContext context)
        {
            _context = context;
        }

        public async Task<IActionResult> Index()
        {
            var personagens = await _context.Personagens.ToListAsync();
            return View(personagens);
        }

        public IActionResult Create()
        {
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> Create(string nome, int nivel, string tipo)
        {
            Personagem personagem;

            if (tipo == "Guerreiro")
                personagem = new Guerreiro { Nome = nome, Nivel = nivel };
            else if (tipo == "Mago")
                personagem = new Mago { Nome = nome, Nivel = nivel };
            else
                return BadRequest("Tipo inválido");

            _context.Personagens.Add(personagem);
            await _context.SaveChangesAsync();

            return RedirectToAction(nameof(Index));
        }
    }
}
