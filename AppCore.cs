using System;
using System.Collections.Generic;
using Npgsql;

namespace parik
{
    public static class AppCore
    {
        public static string ConnectionString { get; set; } =
            "Host=localhost;Database=parik;Username=postgres;Password=germany";

        // ---- Модели ----
        public class User
        {
            public int Id { get; set; }
            public string Login { get; set; } = string.Empty;
            public string FullName { get; set; } = string.Empty;
            public string Phone { get; set; } = string.Empty;
            public string Role { get; set; } = string.Empty;
            public bool IsActive { get; set; }
        }

        public class Service
        {
            public int Id { get; set; }
            public string Name { get; set; } = string.Empty;
            public string Category { get; set; } = string.Empty;
            public decimal Price { get; set; }
            public int DurationMin { get; set; }
            public string Description { get; set; } = string.Empty;
            public bool IsActive { get; set; }
        }

        public class Client
        {
            public int Id { get; set; }
            public string FullName { get; set; } = string.Empty;
            public string Phone { get; set; } = string.Empty;
            public string Email { get; set; } = string.Empty;
            public string Gender { get; set; } = string.Empty;
            public DateTime? Birthday { get; set; }
            public string Notes { get; set; } = string.Empty;
        }

        public class Employee
        {
            public int Id { get; set; }
            public string FullName { get; set; } = string.Empty;
            public string Phone { get; set; } = string.Empty;
            public string Position { get; set; } = string.Empty;
            public DateTime HireDate { get; set; }
            public decimal CommissionPercent { get; set; }
            public bool IsActive { get; set; }
        }

        public class CashEntry
        {
            public int Id { get; set; }
            public int ClientId { get; set; }
            public int EmployeeId { get; set; }
            public int ServiceId { get; set; }
            public DateTime VisitDate { get; set; }
            public decimal Price { get; set; }
            public decimal Discount { get; set; }
            public decimal Total { get; set; }
            public string PaymentMethod { get; set; } = string.Empty;
            public string Status { get; set; } = string.Empty;
            public string Notes { get; set; } = string.Empty;
        }

        // ---- Подключение ----
        public static NpgsqlConnection GetConnection()
        {
            var conn = new NpgsqlConnection(ConnectionString);
            conn.Open();
            return conn;
        }

        // ---- Авторизация ----
        public static class Auth
        {
            public static User Login(string login, string password)
            {
                using var conn = GetConnection();
                using var cmd = new NpgsqlCommand(
                    "SELECT id, login, password_hash, full_name, phone, role, is_active FROM users WHERE login = @login", conn);
                cmd.Parameters.AddWithValue("login", login);
                using var reader = cmd.ExecuteReader();
                if (reader.Read())
                {
                    string storedPassword = reader.GetString(2);
                    bool active = reader.GetBoolean(6);
                    if (!active) throw new Exception("Учетная запись заблокирована.");
                    if (password == storedPassword)
                        return new User
                        {
                            Id = reader.GetInt32(0),
                            Login = reader.GetString(1),
                            FullName = reader.GetString(3),
                            Phone = reader.IsDBNull(4) ? "" : reader.GetString(4),
                            Role = reader.GetString(5),
                            IsActive = active
                        };
                }
                throw new Exception("Неверный логин или пароль.");
            }
        }

        // ---- Услуги ----
        public static class Services
        {
            public static List<Service> GetAll()
            {
                var list = new List<Service>();
                using var conn = GetConnection();
                using var cmd = new NpgsqlCommand("SELECT id, name, category, price, duration_min, description, is_active FROM services ORDER BY category, name", conn);
                using var reader = cmd.ExecuteReader();
                while (reader.Read())
                    list.Add(new Service
                    {
                        Id = reader.GetInt32(0),
                        Name = reader.GetString(1),
                        Category = reader.GetString(2),
                        Price = reader.GetDecimal(3),
                        DurationMin = reader.GetInt32(4),
                        Description = reader.IsDBNull(5) ? "" : reader.GetString(5),
                        IsActive = reader.GetBoolean(6)
                    });
                return list;
            }

            public static void Add(string name, string category, decimal price, int durationMin, string description)
            {
                using var conn = GetConnection();
                using var cmd = new NpgsqlCommand(
                    "INSERT INTO services (name, category, price, duration_min, description) VALUES (@n, @c, @p, @d, @ds)", conn);
                cmd.Parameters.AddWithValue("n", name);
                cmd.Parameters.AddWithValue("c", category);
                cmd.Parameters.AddWithValue("p", price);
                cmd.Parameters.AddWithValue("d", durationMin);
                cmd.Parameters.AddWithValue("ds", (object?)description ?? DBNull.Value);
                cmd.ExecuteNonQuery();
            }

            public static void Update(int id, string name, string category, decimal price, int durationMin, string description, bool isActive)
            {
                using var conn = GetConnection();
                using var cmd = new NpgsqlCommand(
                    "UPDATE services SET name=@n, category=@c, price=@p, duration_min=@d, description=@ds, is_active=@a WHERE id=@id", conn);
                cmd.Parameters.AddWithValue("n", name);
                cmd.Parameters.AddWithValue("c", category);
                cmd.Parameters.AddWithValue("p", price);
                cmd.Parameters.AddWithValue("d", durationMin);
                cmd.Parameters.AddWithValue("ds", (object?)description ?? DBNull.Value);
                cmd.Parameters.AddWithValue("a", isActive);
                cmd.Parameters.AddWithValue("id", id);
                cmd.ExecuteNonQuery();
            }

            public static void Delete(int id)
            {
                using var conn = GetConnection();
                using var checkCmd = new NpgsqlCommand("SELECT COUNT(*) FROM cash_journal WHERE service_id = @id", conn);
                checkCmd.Parameters.AddWithValue("id", id);
                var count = (long)checkCmd.ExecuteScalar()!;
                if (count > 0)
                    throw new Exception($"Невозможно удалить услугу: она использовалась {count} раз(а) в кассовом журнале.");
                using var cmd = new NpgsqlCommand("DELETE FROM services WHERE id = @id", conn);
                cmd.Parameters.AddWithValue("id", id);
                cmd.ExecuteNonQuery();
            }
        }

        // ---- Клиенты ----
        public static class Clients
        {
            public static List<Client> GetAll()
            {
                var list = new List<Client>();
                using var conn = GetConnection();
                using var cmd = new NpgsqlCommand("SELECT id, full_name, phone, email, gender, birthday, notes FROM clients ORDER BY full_name", conn);
                using var reader = cmd.ExecuteReader();
                while (reader.Read())
                    list.Add(new Client
                    {
                        Id = reader.GetInt32(0),
                        FullName = reader.GetString(1),
                        Phone = reader.GetString(2),
                        Email = reader.IsDBNull(3) ? "" : reader.GetString(3),
                        Gender = reader.IsDBNull(4) ? "" : reader.GetString(4),
                        Birthday = reader.IsDBNull(5) ? null : reader.GetDateTime(5),
                        Notes = reader.IsDBNull(6) ? "" : reader.GetString(6)
                    });
                return list;
            }

            public static void Add(string fullName, string phone, string email, string gender, DateTime? birthday, string notes)
            {
                using var conn = GetConnection();
                using var cmd = new NpgsqlCommand(
                    "INSERT INTO clients (full_name, phone, email, gender, birthday, notes) VALUES (@f, @p, @e, @g, @b, @n)", conn);
                cmd.Parameters.AddWithValue("f", fullName);
                cmd.Parameters.AddWithValue("p", phone);
                cmd.Parameters.AddWithValue("e", (object?)email ?? DBNull.Value);
                cmd.Parameters.AddWithValue("g", (object?)gender ?? DBNull.Value);
                cmd.Parameters.AddWithValue("b", (object?)birthday ?? DBNull.Value);
                cmd.Parameters.AddWithValue("n", (object?)notes ?? DBNull.Value);
                cmd.ExecuteNonQuery();
            }

            public static void Update(int id, string fullName, string phone, string email, string gender, DateTime? birthday, string notes)
            {
                using var conn = GetConnection();
                using var cmd = new NpgsqlCommand(
                    "UPDATE clients SET full_name=@f, phone=@p, email=@e, gender=@g, birthday=@b, notes=@n WHERE id=@id", conn);
                cmd.Parameters.AddWithValue("f", fullName);
                cmd.Parameters.AddWithValue("p", phone);
                cmd.Parameters.AddWithValue("e", (object?)email ?? DBNull.Value);
                cmd.Parameters.AddWithValue("g", (object?)gender ?? DBNull.Value);
                cmd.Parameters.AddWithValue("b", (object?)birthday ?? DBNull.Value);
                cmd.Parameters.AddWithValue("n", (object?)notes ?? DBNull.Value);
                cmd.Parameters.AddWithValue("id", id);
                cmd.ExecuteNonQuery();
            }

            public static void Delete(int id)
            {
                using var conn = GetConnection();
                using var checkCmd = new NpgsqlCommand("SELECT COUNT(*) FROM cash_journal WHERE client_id = @id", conn);
                checkCmd.Parameters.AddWithValue("id", id);
                var count = (long)checkCmd.ExecuteScalar()!;
                if (count > 0)
                    throw new Exception($"Невозможно удалить клиента: у него {count} записей в кассовом журнале.");
                using var cmd = new NpgsqlCommand("DELETE FROM clients WHERE id = @id", conn);
                cmd.Parameters.AddWithValue("id", id);
                cmd.ExecuteNonQuery();
            }
        }

        // ---- Сотрудники ----
        public static class Employees
        {
            public static List<Employee> GetAll()
            {
                var list = new List<Employee>();
                using var conn = GetConnection();
                using var cmd = new NpgsqlCommand("SELECT id, full_name, phone, position, hire_date, commission_percent, is_active FROM employees ORDER BY full_name", conn);
                using var reader = cmd.ExecuteReader();
                while (reader.Read())
                    list.Add(new Employee
                    {
                        Id = reader.GetInt32(0),
                        FullName = reader.GetString(1),
                        Phone = reader.IsDBNull(2) ? "" : reader.GetString(2),
                        Position = reader.GetString(3),
                        HireDate = reader.GetDateTime(4),
                        CommissionPercent = reader.GetDecimal(5),
                        IsActive = reader.GetBoolean(6)
                    });
                return list;
            }

            public static void Add(string fullName, string phone, string position, DateTime hireDate, decimal commissionPercent)
            {
                using var conn = GetConnection();
                using var cmd = new NpgsqlCommand(
                    "INSERT INTO employees (full_name, phone, position, hire_date, commission_percent) VALUES (@f, @p, @pos, @h, @c)", conn);
                cmd.Parameters.AddWithValue("f", fullName);
                cmd.Parameters.AddWithValue("p", (object?)phone ?? DBNull.Value);
                cmd.Parameters.AddWithValue("pos", position);
                cmd.Parameters.AddWithValue("h", hireDate);
                cmd.Parameters.AddWithValue("c", commissionPercent);
                cmd.ExecuteNonQuery();
            }

            public static void Update(int id, string fullName, string phone, string position, DateTime hireDate, decimal commissionPercent, bool isActive)
            {
                using var conn = GetConnection();
                using var cmd = new NpgsqlCommand(
                    "UPDATE employees SET full_name=@f, phone=@p, position=@pos, hire_date=@h, commission_percent=@c, is_active=@a WHERE id=@id", conn);
                cmd.Parameters.AddWithValue("f", fullName);
                cmd.Parameters.AddWithValue("p", (object?)phone ?? DBNull.Value);
                cmd.Parameters.AddWithValue("pos", position);
                cmd.Parameters.AddWithValue("h", hireDate);
                cmd.Parameters.AddWithValue("c", commissionPercent);
                cmd.Parameters.AddWithValue("a", isActive);
                cmd.Parameters.AddWithValue("id", id);
                cmd.ExecuteNonQuery();
            }

            public static void Delete(int id)
            {
                using var conn = GetConnection();
                using var checkCmd = new NpgsqlCommand("SELECT COUNT(*) FROM cash_journal WHERE employee_id = @id", conn);
                checkCmd.Parameters.AddWithValue("id", id);
                var count = (long)checkCmd.ExecuteScalar()!;
                if (count > 0)
                    throw new Exception($"Невозможно удалить сотрудника: у него {count} записей в кассовом журнале.");
                using var cmd = new NpgsqlCommand("DELETE FROM employees WHERE id = @id", conn);
                cmd.Parameters.AddWithValue("id", id);
                cmd.ExecuteNonQuery();
            }
        }

        // ---- Кассовый журнал ----
        public static class Cash
        {
            public static List<CashEntry> GetAll()
            {
                var list = new List<CashEntry>();
                using var conn = GetConnection();
                using var cmd = new NpgsqlCommand(
                    "SELECT id, client_id, employee_id, service_id, visit_date, price, discount, total, payment_method, status, notes FROM cash_journal ORDER BY visit_date DESC", conn);
                using var reader = cmd.ExecuteReader();
                while (reader.Read())
                    list.Add(new CashEntry
                    {
                        Id = reader.GetInt32(0),
                        ClientId = reader.GetInt32(1),
                        EmployeeId = reader.GetInt32(2),
                        ServiceId = reader.GetInt32(3),
                        VisitDate = reader.GetDateTime(4),
                        Price = reader.GetDecimal(5),
                        Discount = reader.GetDecimal(6),
                        Total = reader.GetDecimal(7),
                        PaymentMethod = reader.GetString(8),
                        Status = reader.GetString(9),
                        Notes = reader.IsDBNull(10) ? "" : reader.GetString(10)
                    });
                return list;
            }

            public static void Add(int clientId, int employeeId, int serviceId, DateTime visitDate, decimal price, decimal discount, decimal total, string paymentMethod, string status, string notes)
            {
                using var conn = GetConnection();
                using var cmd = new NpgsqlCommand(
                    "INSERT INTO cash_journal (client_id, employee_id, service_id, visit_date, price, discount, total, payment_method, status, notes) VALUES (@cl, @e, @s, @v, @p, @d, @t, @pm, @st, @n)", conn);
                cmd.Parameters.AddWithValue("cl", clientId);
                cmd.Parameters.AddWithValue("e", employeeId);
                cmd.Parameters.AddWithValue("s", serviceId);
                cmd.Parameters.AddWithValue("v", visitDate);
                cmd.Parameters.AddWithValue("p", price);
                cmd.Parameters.AddWithValue("d", discount);
                cmd.Parameters.AddWithValue("t", total);
                cmd.Parameters.AddWithValue("pm", paymentMethod);
                cmd.Parameters.AddWithValue("st", status);
                cmd.Parameters.AddWithValue("n", (object?)notes ?? DBNull.Value);
                cmd.ExecuteNonQuery();
            }

            public static void UpdateStatus(int id, string status)
            {
                using var conn = GetConnection();
                using var cmd = new NpgsqlCommand("UPDATE cash_journal SET status=@s WHERE id=@id", conn);
                cmd.Parameters.AddWithValue("s", status);
                cmd.Parameters.AddWithValue("id", id);
                cmd.ExecuteNonQuery();
            }

            public static void Delete(int id)
            {
                using var conn = GetConnection();
                using var cmd = new NpgsqlCommand("DELETE FROM cash_journal WHERE id = @id", conn);
                cmd.Parameters.AddWithValue("id", id);
                cmd.ExecuteNonQuery();
            }
        }

        // ---- Пользователи (админка) ----
        public static class Users
        {
            public static List<User> GetAll()
            {
                var list = new List<User>();
                using var conn = GetConnection();
                using var cmd = new NpgsqlCommand("SELECT id, login, full_name, phone, role, is_active FROM users", conn);
                using var reader = cmd.ExecuteReader();
                while (reader.Read())
                    list.Add(new User
                    {
                        Id = reader.GetInt32(0),
                        Login = reader.GetString(1),
                        FullName = reader.GetString(2),
                        Phone = reader.IsDBNull(3) ? "" : reader.GetString(3),
                        Role = reader.GetString(4),
                        IsActive = reader.GetBoolean(5)
                    });
                return list;
            }

            public static void Add(string login, string password, string fullName, string phone, string role)
            {
                using var conn = GetConnection();
                using var cmd = new NpgsqlCommand(
                    "INSERT INTO users (login, password_hash, full_name, phone, role) VALUES (@l, @p, @f, @ph, @r)", conn);
                cmd.Parameters.AddWithValue("l", login);
                cmd.Parameters.AddWithValue("p", password);
                cmd.Parameters.AddWithValue("f", fullName);
                cmd.Parameters.AddWithValue("ph", (object?)phone ?? DBNull.Value);
                cmd.Parameters.AddWithValue("r", role);
                cmd.ExecuteNonQuery();
            }

            public static void Delete(int id)
            {
                using var conn = GetConnection();
                using var cmd = new NpgsqlCommand("DELETE FROM users WHERE id = @id", conn);
                cmd.Parameters.AddWithValue("id", id);
                cmd.ExecuteNonQuery();
            }
        }
    }
}