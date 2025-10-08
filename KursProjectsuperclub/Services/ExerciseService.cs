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
    public class ExerciseService : BaseService<Exercise>
    {
        public ExerciseService() : base()
        {
        }


        public override bool Add(Exercise obj)
        {
            bool isAdded = false;
            try
            {
                objSqlCommand.Parameters.Clear();
                objSqlCommand.CommandText = "udp_InsertExercise";
                objSqlCommand.Parameters.AddWithValue("@ExerciseName", obj.ExerciseName);
                objSqlCommand.Parameters.AddWithValue("@Duration", obj.Duration);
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

        public override bool Update(Exercise obj)
        {
            bool isUpdated = false;
            try
            {
                objSqlCommand.Parameters.Clear();
                objSqlCommand.CommandText = "udp_UpdateExercise";
                objSqlCommand.Parameters.AddWithValue("@ExerciseName", obj.ExerciseName);
                objSqlCommand.Parameters.AddWithValue("@Duration", obj.Duration);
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
                objSqlCommand.CommandText = "udp_DeleteExercise";
                objSqlCommand.Parameters.AddWithValue("@ExerciseName", id);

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

        public override List<Exercise> GetAll()
        {
            throw new NotImplementedException();
        }

        internal bool Delete(string exerciseName)
        {
            throw new NotImplementedException();
        }
    }
}