using Microsoft.Data.Sqlite;
using TeamWise.Models;
using System.Collections.Generic;

namespace TeamWise.Services;

public class TeamService
{
    private readonly DatabaseService _databaseService;

    public TeamService(DatabaseService databaseService)
    {
        _databaseService = databaseService;
    }

    public List<TeamMember> GetAllTeamMembers()
    {
        var teamMembers = new List<TeamMember>();

        using var connection = _databaseService.GetConnection();
        connection.Open();

        var command = new SqliteCommand(@"
            SELECT tm.Id, tm.Name, tm.Email, tm.RoleId, tm.IsActive, r.Name as RoleName
            FROM TeamMembers tm
            JOIN Roles r ON tm.RoleId = r.Id
            ORDER BY tm.Name", connection);

        using var reader = command.ExecuteReader();

        while (reader.Read())
        {
            var member = new TeamMember
            {
                Id = reader.GetInt32(0),
                Name = reader.GetString(1),
                Email = reader.GetString(2),
                RoleId = reader.GetInt32(3),
                IsActive = reader.GetBoolean(4),
                RoleName = reader.GetString(5)
            };
            teamMembers.Add(member);
        }

        return teamMembers;
    }

    public void AddTeamMember(TeamMember member)
    {
        using var connection = _databaseService.GetConnection();
        connection.Open();

        var command = new SqliteCommand(
            "INSERT INTO TeamMembers (Name, Email, RoleId, IsActive) VALUES (@Name, @Email, @RoleId, @IsActive)",
            connection);

        command.Parameters.AddWithValue("@Name", member.Name);
        command.Parameters.AddWithValue("@Email", member.Email);
        command.Parameters.AddWithValue("@RoleId", member.RoleId);
        command.Parameters.AddWithValue("@IsActive", member.IsActive);

        command.ExecuteNonQuery();
    }

    public void UpdateTeamMember(TeamMember member)
    {
        using var connection = _databaseService.GetConnection();
        connection.Open();

        var command = new SqliteCommand(
            "UPDATE TeamMembers SET Name = @Name, Email = @Email, RoleId = @RoleId, IsActive = @IsActive WHERE Id = @Id",
            connection);

        command.Parameters.AddWithValue("@Id", member.Id);
        command.Parameters.AddWithValue("@Name", member.Name);
        command.Parameters.AddWithValue("@Email", member.Email);
        command.Parameters.AddWithValue("@RoleId", member.RoleId);
        command.Parameters.AddWithValue("@IsActive", member.IsActive);

        command.ExecuteNonQuery();
    }

    public void DeleteTeamMember(int id)
    {
        using var connection = _databaseService.GetConnection();
        connection.Open();

        var command = new SqliteCommand("DELETE FROM TeamMembers WHERE Id = @Id", connection);
        command.Parameters.AddWithValue("@Id", id);
        command.ExecuteNonQuery();
    }
}