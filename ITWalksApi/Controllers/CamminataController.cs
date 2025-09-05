using AutoMapper;
using ITWalksApi.CustomActionFilters;
using ITWalksApi.Modelli.Dominio;
using ITWalksApi.Modelli.DTO;
using ITWalksApi.Repositories;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System.Net;

namespace ITWalksApi.Controllers
{
    // /api/camminata
    [Route("api/[controller]")]
    [ApiController]
    public class CamminataController : ControllerBase
    {
        private readonly IMapper mapper;
        private readonly ICamminataRepository camminataRepository;
        public CamminataController(IMapper mapper, ICamminataRepository camminataRepository)
        {
            this.mapper = mapper;
            this.camminataRepository = camminataRepository;
        }
        //Creare una camminata
        // POST api/camminata
        [HttpPost]
        [ValidazioneModel]
        public async Task<IActionResult> Creare([FromBody] AggiungiCamminataRichiestaDto aggiungiCamminataRichiestaDto)
        {
            //Map Dto to Domain Model
            var CamminatadominioModel = mapper.Map<Camminata>(aggiungiCamminataRichiestaDto);
            await camminataRepository.CreateAsync(CamminatadominioModel);
            //Map Domain Model to Dto
            return Ok(mapper.Map<CamminataDto>(CamminatadominioModel));
        }
        //GET camminata
        //Get:/api/camminata?filteron = Name&filterquery=Track&sprtBy=Name&isAscending=true&pageNumber = 1 &pageSize = 10
        [HttpGet]
        public async Task<IActionResult> GetAll([FromQuery] string? filterOn, [FromQuery] string? filterQuery, [FromQuery] string? sortBy, [FromQuery] bool? IsAscending, [FromQuery] int NumeroPagine = 1, [FromQuery] int dimensionePagina = 1000)
        {
                var CamminataDominioModel = await camminataRepository.GetAllAsync(filterOn, filterQuery, sortBy, IsAscending ?? true, NumeroPagine, dimensionePagina);
                //Creare un eccezione se non ci sono camminate
                throw new Exception("Questo è un eccezione personalizzata");
            //Map Domain Model to Dto
            return Ok(mapper.Map<List<CamminataDto>>(CamminataDominioModel));
        }
        //Get Canninata by Id
        //GET: /api/camminata/{id}
        [HttpGet("{id:Guid}")]
        public async Task<IActionResult> GetById([FromRoute] Guid id)
        {
            var camminataDominioModel = await camminataRepository.GetByIdAsync(id);
            if (camminataDominioModel == null)
            {
                return NotFound(); // Return 404 if not found
            }
            //Map Domain Model to Dto
            return Ok(mapper.Map<CamminataDto>(camminataDominioModel));

        }
        //Update camminata by Id
        //Put/api/camminata/{id}
        [HttpPut]
        [Route("{id:Guid}")]
        [ValidazioneModel]
        public async Task<IActionResult> Update([FromRoute] Guid id, UpdateCamminataRequestDto updateCamminataRequestDto)
        {
            //MAp Dto to Domain Model
            var camminataDominioModel = mapper.Map<Camminata>(updateCamminataRequestDto);
            camminataDominioModel = await camminataRepository.UpdateAsync(id, camminataDominioModel);
            if (camminataDominioModel == null)
            {
                return NotFound(); // Return 404 if not found
            }
            else
            {
                //Map Domain Model to Dto
                return Ok(mapper.Map<CamminataDto>(camminataDominioModel));
            }
        }
        //Cancellazione camminata by Id
        //DELETE: /api/camminata/{id}
        [HttpDelete]
        [Route("{id:Guid}")]
        public async Task<IActionResult> Delete([FromRoute] Guid id)
        {
            var cancellacamminataDominioModel = await camminataRepository.DeleteAsync(id);
            if (cancellacamminataDominioModel == null)
            {
                return NotFound(); // Return 404 if not found
            }
            //Map Dominio to Model to Dto
            return Ok(mapper.Map<CamminataDto>(cancellacamminataDominioModel));
        }
    }
}
