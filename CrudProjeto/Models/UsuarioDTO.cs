using System.ComponentModel.DataAnnotations;

namespace CrudProjeto.Models;

// O que o navegador envia. Senha é obrigatória só no cadastro.
public class UsuarioDTO
{
    [Required(ErrorMessage = "Nome é um campo obrigatório"), MaxLength(50)]
    public string Name { get; set; } = "";

    [Required(ErrorMessage = "Email é um campo obrigatório"), EmailAddress(ErrorMessage = "Email inválido"), MaxLength(100)]
    public string Email { get; set; } = "";

    [MaxLength(50)]
    public string? Senha { get; set; }
}
