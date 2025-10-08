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
    public class SubscriptionService : BaseService<Subscription>
    {
        public SubscriptionService() : base()
        {
        }


        public override bool Add(Subscription obj)
        {
            bool isAdded = false;
            try
            {
                objSqlCommand.Parameters.Clear();
                objSqlCommand.CommandText = "udp_InsertSubscription";
                objSqlCommand.Parameters.AddWithValue("@SubscriptionId", obj.SubscriptionId);
                objSqlCommand.Parameters.AddWithValue("@Name", obj.Name);
                objSqlCommand.Parameters.AddWithValue("@Type", obj.Type);
                objSqlCommand.Parameters.AddWithValue("@Cost", obj.Cost);
                objSqlCommand.Parameters.AddWithValue("@Description", obj.Description);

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

        public override bool Update(Subscription obj)
        {
            bool isUpdated = false;
            try
            {
                objSqlCommand.Parameters.Clear();
                objSqlCommand.CommandText = "udp_UpdateSubscription";
                objSqlCommand.Parameters.AddWithValue("@SubscriptionId", obj.SubscriptionId);
                objSqlCommand.Parameters.AddWithValue("@Name", obj.Name);
                objSqlCommand.Parameters.AddWithValue("@Type", obj.Type);
                objSqlCommand.Parameters.AddWithValue("@Cost", obj.Cost);
                objSqlCommand.Parameters.AddWithValue("@Description", obj.Description);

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
                objSqlCommand.CommandText = "udp_DeleteSubscription";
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

        public override List<Subscription> GetAll()
        {
            throw new NotImplementedException();
        }
    }
}