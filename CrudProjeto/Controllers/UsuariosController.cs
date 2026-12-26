using CrudProjeto.Data;
using CrudProjeto.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace CrudProjeto.Controllers;

[ApiController]
[Route("api/usuarios")]
public class UsuariosController : ControllerBase
{
    private readonly AppDbContext _context;
    private readonly PasswordHasher<Usuarios> _hasher = new();

    public UsuariosController(AppDbContext context) => _context = context;

    [HttpGet]
    public async Task<IActionResult> Listar() =>
        Ok(await _context.Usuarios.OrderBy(u => u.Name).ToListAsync());

    [HttpGet("{id}")]
    public async Task<IActionResult> PorId(int id)
    {
        var usuario = await _context.Usuarios.FindAsync(id);
        return usuario is null ? NotFound("Usuário não encontrado") : Ok(usuario);
    }

    [HttpPost]
    public async Task<IActionResult> Criar(UsuarioDTO dados)
    {
        if (string.IsNullOrWhiteSpace(dados.Senha)) return BadRequest("Senha é um campo obrigatório");
        if (await _context.Usuarios.AnyAsync(u => u.Email == dados.Email))
            return Conflict("Já existe um usuário com esse email");

        var usuario = new Usuarios { Name = dados.Name, Email = dados.Email, DataCadastro = DateTime.Now };
        usuario.Senha = _hasher.HashPassword(usuario, dados.Senha);
        _context.Usuarios.Add(usuario);
        await _context.SaveChangesAsync();
        return CreatedAtAction(nameof(PorId), new { id = usuario.Id }, usuario);
    }

    [HttpPut("{id}")]
    public async Task<IActionResult> Atualizar(int id, UsuarioDTO dados)
    {
        var usuario = await _context.Usuarios.FindAsync(id);
        if (usuario is null) return NotFound("Usuário não encontrado");
        if (await _context.Usuarios.AnyAsync(u => u.Email == dados.Email && u.Id != id))
            return Conflict("Já existe um usuário com esse email");

        usuario.Name = dados.Name;
        usuario.Email = dados.Email;
        if (!string.IsNullOrWhiteSpace(dados.Senha))
            usuario.Senha = _hasher.HashPassword(usuario, dados.Senha);
        await _context.SaveChangesAsync();
        return NoContent();
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> Excluir(int id)
    {
        var usuario = await _context.Usuarios.FindAsync(id);
        if (usuario is null) return NotFound("Usuário não encontrado");
        _context.Usuarios.Remove(usuario);
        await _context.SaveChangesAsync();
        return NoContent();
    }
}
