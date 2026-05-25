using Microsoft.VisualBasic.Logging;
using Npgsql;
using ShoesProjectDemka.Forms;
using ShoesProjectDemka.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.WebSockets;
using System.Text;
using System.Threading.Tasks;

namespace ShoesProjectDemka.Data
{
    public class Database
    {

        private static string ConnectionString = "host=localhost; port=5432; username=postgres; database=shoes_shop_demka; password=strong_password";



        private NpgsqlConnection GetConnection()
        {
            var conn = new NpgsqlConnection(ConnectionString);
            return conn;
        }

        // Получить пользователя по логину и паролю
        public ModelUser GetUser(string login, string password)
        {
            try
            {
                using var conn = GetConnection();

                conn.Open();

                var sql = $@" SELECT u.role, r.name, u.surname, u.name, u.patronymic
	                    FROM public.users u, roles r
	                    where u.login = @login AND u.password = @password AND u.role = r.id ";

                using var cmd = new NpgsqlCommand(sql, conn);
                cmd.Parameters.AddWithValue("login", login);
                cmd.Parameters.AddWithValue("password", password);

                using var reader = cmd.ExecuteReader();

                if (reader.Read())
                {
                    var user = new ModelUser()
                    {
                        RoleId = reader.GetInt32(0),
                        Role = reader.GetString(1),
                        Surname = reader.GetString(2),
                        Name = reader.GetString(3),
                        Patronymic = reader.GetString(4)

                    };
                    return user;
                }

                var guest = new ModelUser()
                {
                    Role = "Гость",
                    Surname = "Гость"
                };
                return guest;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка: {ex}", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                var guest = new ModelUser()
                {
                    Role = "Гость",
                    Surname = "Гость"
                };
                return guest;
            }
        }



        // Получить список товаров
        public List<ModelProduct> GetProducts(string search, string sort, int filterId)
        {
            try
            {

                var items = new List<ModelProduct>();

                using var conn = GetConnection();

                conn.Open();


                var filterSql = "";
                if (filterId != 0)
                {
                    filterSql = $" AND p.supplier = {filterId} ";
                }



                var sql = $@" SELECT p.id, p.name, p.unit, p.price, 
                                p.supplier, s.name,
                                p.producer, pr.name,
                                p.category, c.name,
                                p.discount, p.in_stock, p.description, p.photo_name
	                                FROM products p, suppliers s, producers pr, categories c
	                                where p.supplier = s.id AND p.producer = pr.id AND p.category = c.id 
									
									AND (p.article ILIKE @search OR p.name ILIKE @search OR p.unit ILIKE @search OR
										 s.name ILIKE @search OR pr.name ILIKE @search OR c.name ILIKE @search OR
										p.description ILIKE @search )

                                    {filterSql}

                                    ORDER BY in_stock {sort}
                                    ";

                using var cmd = new NpgsqlCommand(sql, conn);
                cmd.Parameters.AddWithValue("search", $"%{search}%");

                using var reader = cmd.ExecuteReader();

                while (reader.Read())
                {
                    var item = new ModelProduct()
                    {
                        Id = reader.GetInt32(0),
                        Name = reader.GetString(1),
                        Unit = reader.GetString(2),
                        Price = reader.GetDecimal(3),
                        SupplierId = reader.GetInt32(4),
                        Supplier = reader.GetString(5),
                        ProducerId = reader.GetInt32(6),
                        Producer = reader.GetString(7),
                        CategoryId = reader.GetInt32(8),
                        Category = reader.GetString(9),
                        Discount = reader.GetInt32(10),
                        InStock = reader.GetInt32(11),
                        Description = reader.GetString(12),
                        PhotoName = reader.GetString(13),

                    };

                    items.Add(item);
                }

                return items;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка: {ex}", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                var items = new List<ModelProduct>();
                return items;
            }
        }



        // Получить список ссылок
        public List<ModelReference> GetReferences(string tableName)
        {
            try
            {

                var items = new List<ModelReference>();

                using var conn = GetConnection();

                conn.Open();

                var sql = $@" SELECT * FROM {tableName} ";

                using var cmd = new NpgsqlCommand(sql, conn);

                using var reader = cmd.ExecuteReader();

                while (reader.Read())
                {
                    var item = new ModelReference()
                    {
                        Id = reader.GetInt32(0),
                        Name = reader.GetString(1),

                    };

                    items.Add(item);
                }

                return items;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка: {ex}", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                var items = new List<ModelReference>();
                return items;
            }
        }




        // Добавить товар
        public int AddProduct(ModelProduct item)
        {
            try
            {

                using var conn = GetConnection();

                conn.Open();

                var sql = $@" INSERT INTO public.products(
	                        name, unit, price, supplier, producer, category, discount, in_stock, description, photo_name)
	                        VALUES (@name, @unit, @price, @supplier, @producer, @category, @discount, @in_stock, @description, @photo_name) ";

                using var cmd = new NpgsqlCommand(sql, conn);
                cmd.Parameters.AddWithValue("name", item.Name);
                cmd.Parameters.AddWithValue("unit", item.Unit);
                cmd.Parameters.AddWithValue("price", item.Price);
                cmd.Parameters.AddWithValue("supplier", item.SupplierId);
                cmd.Parameters.AddWithValue("producer", item.ProducerId);
                cmd.Parameters.AddWithValue("category", item.CategoryId);
                cmd.Parameters.AddWithValue("discount", item.Discount);
                cmd.Parameters.AddWithValue("in_stock", item.InStock);
                cmd.Parameters.AddWithValue("description", item.Description);
                cmd.Parameters.AddWithValue("photo_name", item.PhotoName);

                var result = cmd.ExecuteNonQuery();

                return result;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка: {ex}", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return -1;
            }
        }

        // Редактировать товар
        public int EditProduct(ModelProduct item)
        {
            try
            {

                using var conn = GetConnection();

                conn.Open();

                var sql = $@" UPDATE public.products
	                        SET name=@name, unit=@unit, price=@price, supplier=@supplier, producer=@producer, category=@category, 
	                        discount=@discount, in_stock=@in_stock, description=@description, photo_name=@photo_name
	                        WHERE id = @id ";

                using var cmd = new NpgsqlCommand(sql, conn);
                cmd.Parameters.AddWithValue("name", item.Name);
                cmd.Parameters.AddWithValue("unit", item.Unit);
                cmd.Parameters.AddWithValue("price", item.Price);
                cmd.Parameters.AddWithValue("supplier", item.SupplierId);
                cmd.Parameters.AddWithValue("producer", item.ProducerId);
                cmd.Parameters.AddWithValue("category", item.CategoryId);
                cmd.Parameters.AddWithValue("discount", item.Discount);
                cmd.Parameters.AddWithValue("in_stock", item.InStock);
                cmd.Parameters.AddWithValue("description", item.Description);
                cmd.Parameters.AddWithValue("photo_name", item.PhotoName);
                cmd.Parameters.AddWithValue("id", item.Id);

                var result = cmd.ExecuteNonQuery();

                return result;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка: {ex}", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return -1;
            }
        }

        // Удалить товар
        public int DeleteProduct(ModelProduct item)
        {
            try
            {

                using var conn = GetConnection();

                conn.Open();

                var sql = $@" DELETE FROM public.products
	                            WHERE id = @id ";

                using var cmd = new NpgsqlCommand(sql, conn);
                cmd.Parameters.AddWithValue("id", item.Id);

                var result = cmd.ExecuteNonQuery();

                return result;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка: {ex}", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return -1;
            }
        }
    }
}