using static Turansche_Lorena_Lab4_1_.PricePredictionModel;

namespace Turansche_Lorena_Lab4_1_.Models
{
    public class BatchPredictionViewModel
    {
        public IFormFile? File { get; set; }
        // Rezultatele (predicțiile) pentru fiecare rând din fișier
        public List<ModelOutput>? Predictions { get; set; }
        public string? ErrorMessage { get; set; }
    }
}
