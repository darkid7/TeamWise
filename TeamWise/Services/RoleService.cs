using Microsoft.Data.Sqlite;
using TeamWise.Models;
using System.Collections.Generic;

namespace TeamWise.Services;

public class RoleService
{
    private readonly DatabaseService _databaseService;
    private readonly LocalizationService _localizationService;

    public RoleService(DatabaseService databaseService)
    {
        _databaseService = databaseService;
        _localizationService = LocalizationService.Instance;
    }

    public List<Role> GetAllRoles()
    {
        var roles = new List<Role>();

        using var connection = _databaseService.GetConnection();
        connection.Open();

        var command = new SqliteCommand("SELECT * FROM Roles ORDER BY Name", connection);
        using var reader = command.ExecuteReader();

        while (reader.Read())
        {
            var roleId = reader.GetInt32(0);
            var baseName = reader.GetString(1);
            var baseDescription = reader.IsDBNull(2) ? string.Empty : reader.GetString(2);

            // Get localized role name and description
            var localizedName = GetLocalizedRoleName(roleId, baseName);
            var localizedDescription = GetLocalizedRoleDescription(roleId, baseDescription);

            var role = new Role
            {
                Id = roleId,
                Name = localizedName,
                Description = localizedDescription
            };
            roles.Add(role);
        }

        return roles;
    }

    private string GetLocalizedRoleName(int roleId, string baseName)
    {
        return roleId switch
        {
            1 => _localizationService.GetString("RoleManager"),
            2 => _localizationService.GetString("RoleMember"),
            3 => _localizationService.GetString("RoleAdmin"),
            _ => baseName
        };
    }

    private string GetLocalizedRoleDescription(int roleId, string baseDescription)
    {
        return roleId switch
        {
            1 => _localizationService.GetString("RoleManagerDescription"),
            2 => _localizationService.GetString("RoleMemberDescription"),
            3 => _localizationService.GetString("RoleAdminDescription"),
            _ => baseDescription
        };
    }

    public void AddRole(Role role)
    {
        using var connection = _databaseService.GetConnection();
        connection.Open();

        var command = new SqliteCommand(
            "INSERT INTO Roles (Name, Description) VALUES (@Name, @Description)",
            connection);

        command.Parameters.AddWithValue("@Name", role.Name);
        command.Parameters.AddWithValue("@Description", role.Description);
        command.ExecuteNonQuery();
    }
}