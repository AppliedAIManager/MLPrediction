using Microsoft.AspNetCore.Mvc;
using MLPrediction;

namespace MLPrediction.WebApi.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class PredictionController : ControllerBase
    {
        [HttpPost]
        public ActionResult<MLModelPrediction.ModelOutput> Predict([FromBody] MLModelPrediction.ModelInput input)
        {
            if (input == null) return BadRequest();

            try
            {
                var result = MLModelPrediction.Predict(input);
                return Ok(result);
            }
            catch (System.Exception ex)
            {
                return Problem(ex.Message);
            }
        }
    }
}
