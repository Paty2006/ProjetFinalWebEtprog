using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using API.Data;

namespace API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ProduitcommandesController : ControllerBase
    {
        private readonly APIContext _context;

        public ProduitcommandesController(APIContext context)
        {
            _context = context;
        }

        // GET: api/Produitcommandes
        [HttpGet]
        public async Task<ActionResult<IEnumerable<Produitcommande>>> GetProduitcommande()
        {
            return await _context.Produitcommandes.ToListAsync();
        }

        // GET: api/Produitcommandes/5
        [HttpGet("{id}")]
        public async Task<ActionResult<Produitcommande>> GetProduitcommande(int id)
        {
            var produitcommande = await _context.Produitcommandes.FindAsync(id);

            if (produitcommande == null)
            {
                return NotFound();
            }

            return produitcommande;
        }

        // PUT: api/Produitcommandes/5
        // To protect from overposting attacks, see https://go.microsoft.com/fwlink/?linkid=2123754
        [HttpPut("{id}")]
        public async Task<IActionResult> PutProduitcommande(int id, Produitcommande produitcommande)
        {
            if (id != produitcommande.Id)
            {
                return BadRequest();
            }

            _context.Entry(produitcommande).State = EntityState.Modified;

            try
            {
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!ProduitcommandeExists(id))
                {
                    return NotFound();
                }
                else
                {
                    throw;
                }
            }

            return NoContent();
        }

        // POST: api/Produitcommandes
        // To protect from overposting attacks, see https://go.microsoft.com/fwlink/?linkid=2123754
        [HttpPost]
        public async Task<ActionResult<Produitcommande>> PostProduitcommande(Produitcommande produitcommande)
        {
            _context.Produitcommandes.Add(produitcommande);
            await _context.SaveChangesAsync();

            return CreatedAtAction("GetProduitcommande", new { id = produitcommande.Id }, produitcommande);
        }

        // DELETE: api/Produitcommandes/5
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteProduitcommande(int id)
        {
            var produitcommande = await _context.Produitcommandes.FindAsync(id);
            if (produitcommande == null)
            {
                return NotFound();
            }

            _context.Produitcommandes.Remove(produitcommande);
            await _context.SaveChangesAsync();

            return NoContent();
        }

        private bool ProduitcommandeExists(int id)
        {
            return _context.Produitcommandes.Any(e => e.Id == id);
        }
    }
}
