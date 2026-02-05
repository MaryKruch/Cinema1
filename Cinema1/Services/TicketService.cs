using Cinema1.Model;
using Cinema1.Services;
using Microsoft.Data.SqlClient;
using System;
using System.Collections.Generic;

namespace Cinema1.Services
{
    public class TicketService : BaseService<Ticket>
    {
        public TicketService() : base()
        {
        }

        public override bool Add(Ticket ticket)
        {
            bool isAdded = false;

            try
            {
                objSqlCommand.Parameters.Clear();
                objSqlCommand.CommandText = "udp_InsertTicket";
                objSqlCommand.Parameters.AddWithValue("@SessionID", ticket.SessionID);
                objSqlCommand.Parameters.AddWithValue("@SeatNumber", ticket.SeatNumber);
                objSqlCommand.Parameters.AddWithValue("@Price", ticket.Price);
                objSqlCommand.Parameters.AddWithValue("@IsSold", ticket.IsSold);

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
                objSqlCommand.CommandText = "udp_DeleteTicket";
                objSqlCommand.Parameters.AddWithValue("@TicketID", id);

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

        public override List<Ticket> GetAll()
        {
            List<Ticket> tickets = new List<Ticket>();

            try
            {
                objSqlCommand.Parameters.Clear();
                objSqlCommand.CommandText = "udp_SelectAllTickets";

                objSqlconnection.Open();
                var reader = objSqlCommand.ExecuteReader();

                if (reader.HasRows)
                {
                    while (reader.Read())
                    {
                        tickets.Add(new Ticket
                        {
                            TicketID = reader.GetInt32(0),
                            SessionID = reader.GetInt32(1),
                            SeatNumber = reader.GetInt32(2),
                            Price = reader.GetDecimal(3),
                            IsSold = reader.GetBoolean(4)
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

            return tickets;
        }

        public override bool Update(Ticket ticket)
        {
            bool isUpdated = false;

            try
            {
                objSqlCommand.Parameters.Clear();
                objSqlCommand.CommandText = "udp_UpdateTicket";
                objSqlCommand.Parameters.AddWithValue("@TicketID", ticket.TicketID);
                objSqlCommand.Parameters.AddWithValue("@SessionID", ticket.SessionID);
                objSqlCommand.Parameters.AddWithValue("@SeatNumber", ticket.SeatNumber);
                objSqlCommand.Parameters.AddWithValue("@Price", ticket.Price);
                objSqlCommand.Parameters.AddWithValue("@IsSold", ticket.IsSold);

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