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
    public class EquipmentService : BaseService<Equipment>
    {
        public EquipmentService() : base()
        {

        }


        public override bool Add(Equipment obj)
        {
            bool isAdded = false;
            try
            {
                objSqlCommand.Parameters.Clear();
                objSqlCommand.CommandText = "udp_InsertEquipment";
                objSqlCommand.Parameters.AddWithValue("@EquipmentId", obj.EquipmentId);
                objSqlCommand.Parameters.AddWithValue("@EquipmentName", obj.EquipmentName);
                objSqlCommand.Parameters.AddWithValue("@Status", obj.Status);
                objSqlCommand.Parameters.AddWithValue("@LastMaintenanceDate", obj.LastMaintenanceDate);
                objSqlCommand.Parameters.AddWithValue("@FacilityId", obj.FacilityId);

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

        public override bool Update(Equipment obj)
        {
            bool isUpdated = false;
            try
            {
                objSqlCommand.Parameters.Clear();
                objSqlCommand.CommandText = "udp_UpdateEquipment";
                objSqlCommand.Parameters.AddWithValue("@EquipmentId", obj.EquipmentId);
                objSqlCommand.Parameters.AddWithValue("@EquipmentName", obj.EquipmentName);
                objSqlCommand.Parameters.AddWithValue("@Status", obj.Status);
                objSqlCommand.Parameters.AddWithValue("@LastMaintenanceDate", obj.LastMaintenanceDate);
                objSqlCommand.Parameters.AddWithValue("@FacilityId", obj.FacilityId);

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
                objSqlCommand.CommandText = "udp_DeleteEquipment";
                objSqlCommand.Parameters.AddWithValue("@EquipmentId", id);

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

        public override List<Equipment> GetAll()
        {
            throw new NotImplementedException();
        }
    }
}