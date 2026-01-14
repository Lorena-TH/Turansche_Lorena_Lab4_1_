using System;
using System.Linq;
using System.Threading.Tasks; 
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore; 
using Turansche_Lorena_Lab4_1_.Data;
using Turansche_Lorena_Lab4_1_.Models;

namespace Turansche_Lorena_Lab4_1_.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class PredictionApiController : ControllerBase
    {
        private readonly AppDbContext _context;

        public PredictionApiController(AppDbContext context)
        {
            _context = context;
        }

        // GET: api/PredictionApi
        [HttpGet]
        public async Task<IActionResult> GetPredictions()
        {
            if (_context.PredictionHistories == null)
            {
                return NotFound("Tabelul PredictionHistory nu există.");
            }

           
            return Ok(await _context.PredictionHistories.ToListAsync());
        }

        // DELETE: api/PredictionApi/5
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeletePrediction(int id)
        {
            if (_context.PredictionHistories == null)
            {
                return NotFound();
            }

            var prediction = await _context.PredictionHistories.FindAsync(id);
            if (prediction == null)
            {
                return NotFound($"Predicția cu ID-ul {id} nu a fost găsită.");
            }

            _context.PredictionHistories.Remove(prediction);

            await _context.SaveChangesAsync();

            return Ok($"Predicția cu ID-ul {id} a fost ștearsă.");
        }
    }
}