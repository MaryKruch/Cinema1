using Cinema1.Model;
using Cinema1.Services;
using Microsoft.Data.SqlClient;
using System;
using System.Collections.Generic;

namespace Cinema1.Services
{
    public class SessionService : BaseService<Session>
    {
        public SessionService() : base()
        {
        }

        public override bool Add(Session session)
        {
            bool isAdded = false;

            try
            {
                objSqlCommand.Parameters.Clear();
                objSqlCommand.CommandText = "udp_InsertSession";
                objSqlCommand.Parameters.AddWithValue("@FilmID", session.FilmID);
                objSqlCommand.Parameters.AddWithValue("@HallID", session.HallID);
                objSqlCommand.Parameters.AddWithValue("@SessionTime", session.SessionTime);

                objSqlconnection.Open();
                int rowsAffected = objSqlCommand.ExecuteNonQuery();
                isAdded = rowsAffected > 0;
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
                objSqlCommand.CommandText = "udp_DeleteSession";
                objSqlCommand.Parameters.AddWithValue("@SessionID", id);

                objSqlconnection.Open();
                int rowsAffected = objSqlCommand.ExecuteNonQuery();
                isDeleted = rowsAffected > 0;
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

        public override List<Session> GetAll()
        {
            List<Session> sessions = new List<Session>();

            try
            {
                objSqlCommand.Parameters.Clear();
                objSqlCommand.CommandText = "udp_SelectAllSessions";

                objSqlconnection.Open();
                var reader = objSqlCommand.ExecuteReader();

                if (reader.HasRows)
                {
                    while (reader.Read())
                    {
                        sessions.Add(new Session
                        {
                            SessionID = reader.GetInt32(0),
                            FilmID = reader.GetInt32(1),
                            HallID = reader.GetInt32(2),
                            SessionTime = reader.GetDateTime(3)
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

            return sessions;
        }

        public override bool Update(Session session)
        {
            bool isUpdated = false;

            try
            {
                objSqlCommand.Parameters.Clear();
                objSqlCommand.CommandText = "udp_UpdateSession";
                objSqlCommand.Parameters.AddWithValue("@SessionID", session.SessionID);
                objSqlCommand.Parameters.AddWithValue("@FilmID", session.FilmID);
                objSqlCommand.Parameters.AddWithValue("@HallID", session.HallID);
                objSqlCommand.Parameters.AddWithValue("@SessionTime", session.SessionTime);

                objSqlconnection.Open();
                int rowsAffected = objSqlCommand.ExecuteNonQuery();
                isUpdated = rowsAffected > 0;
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