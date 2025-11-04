using Application.Common.Interfaces;
using Application.Features.DTOs.Usuarios;
using Microsoft.AspNetCore.Mvc;

namespace WebApi.Controllers
{ 
    [ApiController]
    [Route("api/[controller]")]
    public class UsuarioController: ControllerBase
    {
        private readonly IUsuarioService _usuarioService;

        public UsuarioController(IUsuarioService usuarioService)
        {
            _usuarioService = usuarioService;
        }

        [HttpGet]
        public async Task<IActionResult> Get()
        {
            var response = await _usuarioService.GetAllAsync();
            return response.Success ? Ok(response) : BadRequest(response);
        }

        [HttpGet("{id:int}")]
        public async Task<IActionResult> Get(int id)
        {
            var response = await _usuarioService.GetByIdAsync(id);
            return response.Success ? Ok(response) : NotFound(response);
        }

        [HttpPost]
        public async Task<IActionResult> Post(UsuarioRequest requestDto)
        {
            var response = await _usuarioService.CreateAsync(requestDto);
            return response.Success ? Ok(response) : BadRequest(response);
        }

        [HttpPut("{id:int}")]
        public async Task<IActionResult> Put(int id, UsuarioRequest requestDto)
        {
            var response = await _usuarioService.UpdateAsync(id, requestDto);
            return response.Success ? Ok(response) : BadRequest(response);
        }

        [HttpDelete("{id:int}")]
        public async Task<IActionResult> Delete(int id)
        {
            var response = await _usuarioService.DeleteAsync(id);
            return response.Success ? Ok(response) : BadRequest(response);
        }
    }
}