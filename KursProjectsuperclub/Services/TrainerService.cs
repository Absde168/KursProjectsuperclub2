using KursProjectsuperclub.Services;
using KursProjectsuperclub.Model;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.Data.SqlClient;

namespace KursProjectsuperclub.Services
{
    public class TrainerService : BaseService<Trainer>
    {
        public TrainerService() : base()
        {
        }

        public override bool Add(Trainer obj)
        {
            bool isAdded = false;
            try
            {
                objSqlCommand.Parameters.Clear();
                objSqlCommand.CommandText = "udp_InsertTrainer";
                objSqlCommand.Parameters.AddWithValue("@FullName", obj.FullName);
                objSqlCommand.Parameters.AddWithValue("@Specialization", obj.Specialization);
                objSqlCommand.Parameters.AddWithValue("@Experience", obj.Experience);
                objSqlCommand.Parameters.AddWithValue("@ContactInformation", obj.ContactInformation);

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

        public override bool Update(Trainer obj)
        {
            bool isUpdated = false;
            try
            {
                objSqlCommand.Parameters.Clear();
                objSqlCommand.CommandText = "udp_UpdateTrainer";
                objSqlCommand.Parameters.AddWithValue("@TrainerId", obj.TrainerId);
                objSqlCommand.Parameters.AddWithValue("@FullName", obj.FullName);
                objSqlCommand.Parameters.AddWithValue("@Specialization", obj.Specialization);
                objSqlCommand.Parameters.AddWithValue("@Experience", obj.Experience);
                objSqlCommand.Parameters.AddWithValue("@ContactInformation", obj.ContactInformation);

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
                objSqlCommand.CommandText = "udp_DeleteTrainer";
                objSqlCommand.Parameters.AddWithValue("@TrainerId", id);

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

        public override List<Trainer> GetAll()
        {
            throw new NotImplementedException();
        }
    }
}