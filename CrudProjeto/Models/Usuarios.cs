using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text.Json.Serialization;

namespace CrudProjeto.Models;

[Table("Usuarios")]
public class Usuarios
{
    public int Id { get; set; }
    [Required, MaxLength(50)]
    public string Name { get; set; } = "";
    [Required, MaxLength(100)]
    public string Email { get; set; } = "";
    [JsonIgnore] // a senha (hash) nunca sai na resposta da API
    [MaxLength(200)]
    public string Senha { get; set; } = "";
    public DateTime DataCadastro { get; set; }
}
