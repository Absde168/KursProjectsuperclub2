using KursProjectsuperclub.Services;
using KursProjectsuperclub.Model;
using Microsoft.Data.SqlClient;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace KursProjectsuperclub.Services
{
    public class ClientService : BaseService<Client>
    {
        public ClientService() : base()
        {

        }

        public override bool Add(Client obj)
        {
            bool isAdded = false;
            try
            {
                objSqlCommand.Parameters.Clear();
                objSqlCommand.CommandText = "udp_InsertClient";
                objSqlCommand.Parameters.AddWithValue("@SubscriptionId", obj.SubscriptionId);
                objSqlCommand.Parameters.AddWithValue("@FullName", obj.FullName);
                objSqlCommand.Parameters.AddWithValue("@DateOfBirth", obj.DateOfBirth);
                objSqlCommand.Parameters.AddWithValue("@Gender", obj.Gender);
                objSqlCommand.Parameters.AddWithValue("@ContactInformation", obj.ContactInformation);
                objSqlCommand.Parameters.AddWithValue("@HealthGroup", obj.HealthGroup);
                objSqlCommand.Parameters.AddWithValue("@GroupNumber", obj.GroupNumber);

                objSqlconnection.Open();
                int addRows = objSqlCommand.ExecuteNonQuery();
                isAdded = addRows > 0;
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

        public override bool Update(Client obj)
        {
            bool isUpdated = false;
            try
            {
                objSqlCommand.Parameters.Clear();
                objSqlCommand.CommandText = "udp_UpdateClient";
                objSqlCommand.Parameters.AddWithValue("@SubscriptionId", obj.SubscriptionId);
                objSqlCommand.Parameters.AddWithValue("@FullName", obj.FullName);
                objSqlCommand.Parameters.AddWithValue("@DateOfBirth", obj.DateOfBirth);
                objSqlCommand.Parameters.AddWithValue("@Gender", obj.Gender);
                objSqlCommand.Parameters.AddWithValue("@ContactInformation", obj.ContactInformation);
                objSqlCommand.Parameters.AddWithValue("@HealthGroup", obj.HealthGroup);
                objSqlCommand.Parameters.AddWithValue("@GroupNumber", obj.GroupNumber);

                objSqlconnection.Open();
                int updateRows = objSqlCommand.ExecuteNonQuery();
                isUpdated = updateRows > 0;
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

        public override bool Delete(int id)
        {
            bool isDeleted = false;
            try
            {
                objSqlCommand.Parameters.Clear();
                objSqlCommand.CommandText = "udp_DeleteClient";
                objSqlCommand.Parameters.AddWithValue("@SubscriptionId", id);

                objSqlconnection.Open();
                int delRows = objSqlCommand.ExecuteNonQuery();
                isDeleted = delRows > 0;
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

        public override List<Client> GetAll()
        {
            throw new NotImplementedException();
        }
    }
}