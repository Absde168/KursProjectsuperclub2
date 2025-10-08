using KursProjectsuperclub.Model;
using KursProjectsuperclub.Services;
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
    public class GroupsService : BaseService<Groups>
    {
        public GroupsService() : base()
        {

        }


        public override bool Add(Groups obj)
        {
            bool isAdded = false;
            try
            {
                objSqlCommand.Parameters.Clear();
                objSqlCommand.CommandText = "udp_InsertGroups";
                objSqlCommand.Parameters.AddWithValue("@GroupNumber", obj.GroupNumber);
                objSqlCommand.Parameters.AddWithValue("@MaxParticipants", obj.MaxParticipants);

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

        public override bool Update(Groups obj)
        {
            bool isUpdated = false;
            try
            {
                objSqlCommand.Parameters.Clear();
                objSqlCommand.CommandText = "udp_UpdateGroups";
                objSqlCommand.Parameters.AddWithValue("@GroupNumber", obj.GroupNumber);
                objSqlCommand.Parameters.AddWithValue("@MaxParticipants", obj.MaxParticipants);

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
                objSqlCommand.CommandText = "udp_DeleteGroups";
                objSqlCommand.Parameters.AddWithValue("@GroupNumber", id);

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

        public override List<Groups> GetAll()
        {
            throw new NotImplementedException();
        }
    }
}