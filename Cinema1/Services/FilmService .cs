using Cinema1.Model;
using Cinema1.Services;
using Microsoft.Data.SqlClient;
using System;
using System.Collections.Generic;
namespace Cinema1.Services
{
    public class FilmService : BaseService<Film>
    {
        public FilmService() : base()
        {
        }

        public override bool Add(Film film)
        {
            bool isAdded = false;

            if (string.IsNullOrWhiteSpace(film.Title))
                throw new ArgumentException("Название фильма не может быть пустым");

            try
            {
                objSqlCommand.Parameters.Clear();
                objSqlCommand.CommandText = "udp_InsertFilm";
                objSqlCommand.Parameters.AddWithValue("@Title", film.Title);
                objSqlCommand.Parameters.AddWithValue("@Description", film.Description ?? "");
                objSqlCommand.Parameters.AddWithValue("@Duration", film.Duration);

                objSqlconnection.Open();
                int addedRows = objSqlCommand.ExecuteNonQuery();
                isAdded = addedRows > 0;
            }
            catch (SqlException ex)
            {
                throw ex;
            }
            finally
            {
                objSqlconnection.Close();
            }

            return isAdded;
        }

        public override bool Delete(int id)
        {
            bool isDeleted = false;

            try
            {
                objSqlCommand.Parameters.Clear();
                objSqlCommand.CommandText = "udp_DeleteFilm";
                objSqlCommand.Parameters.AddWithValue("@FilmID", id);

                objSqlconnection.Open();
                int deletedRows = objSqlCommand.ExecuteNonQuery();
                isDeleted = deletedRows > 0;
            }
            catch (SqlException ex)
            {
                throw ex;
            }
            finally
            {
                objSqlconnection.Close();
            }

            return isDeleted;
        }

        public override List<Film> GetAll()
        {
            List<Film> films = new List<Film>();

            try
            {
                objSqlCommand.Parameters.Clear();
                objSqlCommand.CommandText = "udp_SelectAllFilms";

                objSqlconnection.Open();
                var reader = objSqlCommand.ExecuteReader();

                if (reader.HasRows)
                {
                    while (reader.Read())
                    {
                        films.Add(new Film
                        {
                            FilmID = reader.GetInt32(0),
                            Title = reader.GetString(1),
                            Description = reader.IsDBNull(2) ? null : reader.GetString(2),
                            Duration = reader.GetInt32(3)
                        });
                    }
                }

                reader.Close();
            }
            catch (SqlException ex)
            {
                throw ex;
            }
            finally
            {
                objSqlconnection.Close();
            }

            return films;
        }

        public override bool Update(Film film)
        {
            bool isUpdated = false;

            try
            {
                objSqlCommand.Parameters.Clear();
                objSqlCommand.CommandText = "udp_UpdateFilm";
                objSqlCommand.Parameters.AddWithValue("@FilmID", film.FilmID);
                objSqlCommand.Parameters.AddWithValue("@Title", film.Title);
                objSqlCommand.Parameters.AddWithValue("@Description", film.Description ?? "");
                objSqlCommand.Parameters.AddWithValue("@Duration", film.Duration);

                objSqlconnection.Open();
                int updatedRows = objSqlCommand.ExecuteNonQuery();
                isUpdated = updatedRows > 0;
            }
            catch (SqlException ex)
            {
                throw ex;
            }
            finally
            {
                objSqlconnection.Close();
            }

            return isUpdated;
        }
    }
}