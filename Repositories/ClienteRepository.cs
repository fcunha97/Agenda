using AgendaApi.Entities;
using Microsoft.Extensions.Configuration;
using MySql.Data.MySqlClient;
using System;
using System.Collections.Generic;

namespace AgendaApi.Repositories
{
    public class ClienteRepository
    {
        private readonly string _conn;
        public ClienteRepository(IConfiguration configuration)
        {
            _conn = configuration.GetConnectionString("MySql");
        }

        public IEnumerable<Cliente> GetAll()
        {
            var list = new List<Cliente>();
            using var conn = new MySqlConnection(_conn);
            conn.Open();
            using var cmd = new MySqlCommand("SELECT Id, Nome, Telefone, Email FROM Cliente", conn);
            using var rdr = cmd.ExecuteReader();
            while (rdr.Read())
            {
                list.Add(new Cliente
                {
                    Id = rdr.GetInt32("Id"),
                    Nome = rdr.GetString("Nome"),
                    Telefone = rdr.IsDBNull(rdr.GetOrdinal("Telefone")) ? null : rdr.GetString("Telefone"),
                    Email = rdr.IsDBNull(rdr.GetOrdinal("Email")) ? null : rdr.GetString("Email")
                });
            }
            return list;
        }

        public Cliente? GetById(int id)
        {
            using var conn = new MySqlConnection(_conn);
            conn.Open();
            using var cmd = new MySqlCommand("SELECT Id, Nome, Telefone, Email FROM Cliente WHERE Id = @id", conn);
            cmd.Parameters.AddWithValue("@id", id);
            using var rdr = cmd.ExecuteReader();
            if (rdr.Read())
            {
                return new Cliente
                {
                    Id = rdr.GetInt32("Id"),
                    Nome = rdr.GetString("Nome"),
                    Telefone = rdr.IsDBNull(rdr.GetOrdinal("Telefone")) ? null : rdr.GetString("Telefone"),
                    Email = rdr.IsDBNull(rdr.GetOrdinal("Email")) ? null : rdr.GetString("Email")
                };
            }
            return null;
        }

        public int Create(Cliente c)
        {
            using var conn = new MySqlConnection(_conn);
            conn.Open();
            using var cmd = new MySqlCommand(@"INSERT INTO Cliente (Nome, Telefone, Email) VALUES (@nome, @telefone, @email);
                                                SELECT LAST_INSERT_ID();", conn);
            cmd.Parameters.AddWithValue("@nome", c.Nome);
            cmd.Parameters.AddWithValue("@telefone", (object?)c.Telefone ?? DBNull.Value);
            cmd.Parameters.AddWithValue("@email", (object?)c.Email ?? DBNull.Value);
            var id = Convert.ToInt32(cmd.ExecuteScalar());
            return id;
        }

        public bool Update(int id, Cliente c)
        {
            using var conn = new MySqlConnection(_conn);
            conn.Open();
            using var cmd = new MySqlCommand(@"UPDATE Cliente SET Nome=@nome, Telefone=@telefone, Email=@email WHERE Id=@id", conn);
            cmd.Parameters.AddWithValue("@id", id);
            cmd.Parameters.AddWithValue("@nome", c.Nome);
            cmd.Parameters.AddWithValue("@telefone", (object?)c.Telefone ?? DBNull.Value);
            cmd.Parameters.AddWithValue("@email", (object?)c.Email ?? DBNull.Value);
            return cmd.ExecuteNonQuery() > 0;
        }

        public bool Delete(int id)
        {
            using var conn = new MySqlConnection(_conn);
            conn.Open();
            using var cmd = new MySqlCommand("DELETE FROM Cliente WHERE Id=@id", conn);
            cmd.Parameters.AddWithValue("@id", id);
            return cmd.ExecuteNonQuery() > 0;
        }
    }
}
