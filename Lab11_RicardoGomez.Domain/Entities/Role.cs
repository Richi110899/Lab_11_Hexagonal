namespace Lab11_RicardoGomez.Domain.Entities;

public class Role
{
    public Guid RoleId { get; set; }
    public string RoleName { get; set; } = string.Empty;
    
    // Navegación muchos a muchos
    public ICollection<UserRole> UserRoles { get; set; } = new List<UserRole>();
}