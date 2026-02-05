using Cinema1.Model;
using Cinema1.Services;
using Microsoft.Data.SqlClient;
using System;
using System.Collections.Generic;

namespace Cinema1.Services
{
    public class HallService : BaseService<Hall>
    {
        public HallService() : base() { }

        public override bool Add(Hall hall)
        {
            bool isAdded = false;

            if (string.IsNullOrWhiteSpace(hall.HallName))
                throw new ArgumentException("Имя зала не может быть пустым");

            try
            {
                objSqlCommand.Parameters.Clear();
                objSqlCommand.CommandText = "udp_InsertHall";
                objSqlCommand.Parameters.AddWithValue("@HallName", hall.HallName);
                objSqlCommand.Parameters.AddWithValue("@TotalSeats", hall.TotalSeats);

                objSqlconnection.Open();
                int rows = objSqlCommand.ExecuteNonQuery();
                isAdded = rows > 0;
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
                objSqlCommand.CommandText = "udp_DeleteHall";
                objSqlCommand.Parameters.AddWithValue("@HallID", id);

                objSqlconnection.Open();
                int rows = objSqlCommand.ExecuteNonQuery();
                isDeleted = rows > 0;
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

        public override List<Hall> GetAll()
        {
            List<Hall> halls = new List<Hall>();

            try
            {
                objSqlCommand.Parameters.Clear();
                objSqlCommand.CommandText = "udp_SelectAllHalls";

                objSqlconnection.Open();
                var reader = objSqlCommand.ExecuteReader();

                if (reader.HasRows)
                {
                    while (reader.Read())
                    {
                        halls.Add(new Hall
                        {
                            HallID = reader.GetInt32(0),
                            HallName = reader.GetString(1),
                            TotalSeats = reader.GetInt32(2)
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

            return halls;
        }

        public override bool Update(Hall hall)
        {
            bool isUpdated = false;

            try
            {
                objSqlCommand.Parameters.Clear();
                objSqlCommand.CommandText = "udp_UpdateHall";
                objSqlCommand.Parameters.AddWithValue("@HallID", hall.HallID);
                objSqlCommand.Parameters.AddWithValue("@HallName", hall.HallName);
                objSqlCommand.Parameters.AddWithValue("@TotalSeats", hall.TotalSeats);

                objSqlconnection.Open();
                int rows = objSqlCommand.ExecuteNonQuery();
                isUpdated = rows > 0;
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