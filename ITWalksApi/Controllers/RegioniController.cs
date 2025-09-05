using AutoMapper;
using ITWalksApi.CustomActionFilters;
using ITWalksApi.Data;
using ITWalksApi.Modelli.Dominio;
using ITWalksApi.Modelli.DTO;
using ITWalksApi.Repositories;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Text.Json;

namespace ITWalksApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class RegioniController : ControllerBase
    {
        private readonly ITWalksDbContext dbContext;
        private readonly IRegionRepository regionRepository;
        private readonly IMapper mapper;
        private readonly ILogger<RegioniController> logger;
        public RegioniController(ITWalksDbContext dbContext, IRegionRepository regionRepository, IMapper mapper,ILogger<RegioniController> logger)
        {
            this.dbContext = dbContext;
            this.regionRepository = regionRepository;
            this.mapper = mapper;
            this.logger = logger;
        }
        // Get all regions
        // GET: http://localhost:5000/api/regione
        [HttpGet]
     //   [Authorize(Roles = "Lettura")]
        public async Task <IActionResult> GetAll()
        {
           try
           {
                //Get Data from DB - Models Domain
                var regioniDominio = await regionRepository.GetAllAsync();
                //Return DTO
                logger.LogInformation($"Finito GettAllRegioni richiesta con data: {JsonSerializer.Serialize(regioniDominio)}");
                return Ok(mapper.Map<List<Regione>, List<RegioniDTO>>(regioniDominio));
           }
           catch(Exception ex)
           {
                logger.LogError(ex, ex.Message);
                throw;
           }
        }
        //Get singola regione (Tramite id)
        // GET: http://localhost:5000/api/regione/{id}
        [HttpGet]
        [Route("{id:Guid}")]
      //  [Authorize(Roles = "Lettura")]
        public async Task <IActionResult> GetById([FromRoute]Guid id)
        {
            //var regioni = dbContext.Regiones.Find(id);
            //Get Regiioni Modello Dominio from DB
            var regioniDominio = await regionRepository.GetByIdAsync(id);
            if (regioniDominio == null)
            {
                return NotFound();
            }
            //Ritorna DTO back to client
            return Ok(mapper.Map<RegioniDTO>(regioniDominio));
        }
        //POST per creare una nuova regione
        // POST: http://localhost:5000/api/regione
        [HttpPost]
        [ValidazioneModel]
    //    [Authorize(Roles = "Scrittura")]
        public async Task <IActionResult> Create([FromBody] AddRegioneRequestDto addRegioneRequestDto)
        {
            //Map/Convert DTO to Modello Dominio
            var regioneDominioModel = mapper.Map<Regione>(addRegioneRequestDto);
            //Usa il dominio Model per creare una regione
            regioneDominioModel = await regionRepository.CreateAsync(regioneDominioModel);
            //Map/Convert Modello Dominio to DTO
            var regioneDTO = mapper.Map<RegioniDTO>(regioneDominioModel);
            return CreatedAtAction(nameof(GetById), new { id = regioneDominioModel.Id }, regioneDominioModel);
        }
        //Modificare una regione esistente
        // PUT: http://localhost:5000/api/regione/{id}
        [HttpPut]
        [Route("{id:Guid}")]
        [ValidazioneModel]
    //    [Authorize(Roles = "Scrittura")]
        public async Task <IActionResult> Update([FromRoute] Guid id, [FromBody] UpdateRegioneRequestDto updateRegioneRequestDto)
        {
            //Map DTO to Modello Dominio
            var regioneDominioModel = mapper.Map<Regione>(updateRegioneRequestDto);
            //Verifica se la regione esiste
            regioneDominioModel = await regionRepository.UpdateAsync(id, regioneDominioModel);
            if (regioneDominioModel == null)
            {
                return NotFound();
            }
            //Convert Modello Dominio to DTO
            return Ok(mapper.Map<RegioniDTO>(regioneDominioModel));
        }
        //Cancellare una regione
        // DELETE: http://localhost:5000/api/regione/{id}
        [HttpDelete]
        [Route("{id:Guid}")]
//        [Authorize(Roles = "Scrittura,Lettura")]
        public async Task <IActionResult> Delete([FromRoute] Guid id)
        {
            var regioneDominioModel = await regionRepository.DeleteAsync(id);
            //Verifica se la regione esiste
            if (regioneDominioModel == null)
            {
                return NotFound();
            }
            return Ok(mapper.Map<RegioniDTO>(regioneDominioModel));
        }
    }
}
