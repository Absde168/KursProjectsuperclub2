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
    public class FacilityService : BaseService<Facility>
    {
        public FacilityService() : base()
        {

        }
        public override bool Add(Facility obj)
        {
            bool isAdded = false;
            try
            {
                objSqlCommand.Parameters.Clear();
                objSqlCommand.CommandText = "udp_InsertFacility";
                objSqlCommand.Parameters.AddWithValue("@FacilityId", obj.FacilityId);
                objSqlCommand.Parameters.AddWithValue("@Name", obj.Name);
                objSqlCommand.Parameters.AddWithValue("@Type", obj.Type);
                objSqlCommand.Parameters.AddWithValue("@Status", obj.Status);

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

        public override bool Update(Facility obj)
        {
            bool isUpdated = false;
            try
            {
                objSqlCommand.Parameters.Clear();
                objSqlCommand.CommandText = "udp_UpdateFacility";
                objSqlCommand.Parameters.AddWithValue("@FacilityId", obj.FacilityId);
                objSqlCommand.Parameters.AddWithValue("@Name", obj.Name);
                objSqlCommand.Parameters.AddWithValue("@Type", obj.Type);
                objSqlCommand.Parameters.AddWithValue("@Status", obj.Status);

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
                objSqlCommand.CommandText = "udp_DeleteFacility";
                objSqlCommand.Parameters.AddWithValue("@FacilityId", id);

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

        public override List<Facility> GetAll()
        {
            throw new NotImplementedException();
        }
    }
}