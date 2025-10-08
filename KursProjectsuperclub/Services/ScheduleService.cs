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
    public class ScheduleService : BaseService<Schedule>
    {
        public ScheduleService() : base()
        {

        }
        public override bool Add(Schedule obj)
        {
            bool isAdded = false;
            try
            {
                objSqlCommand.Parameters.Clear();
                objSqlCommand.CommandText = "udp_InsertSchedule";
                objSqlCommand.Parameters.AddWithValue("@ExerciseName", obj.ExerciseName);
                objSqlCommand.Parameters.AddWithValue("@DateTime", obj.DateTime);
                objSqlCommand.Parameters.AddWithValue("@Location", obj.Location);
                objSqlCommand.Parameters.AddWithValue("@TrainerId", obj.TrainerId);
                objSqlCommand.Parameters.AddWithValue("@GroupsId", obj.GroupsId);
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

        public override bool Update(Schedule obj)
        {
            bool isUpdated = false;
            try
            {
                objSqlCommand.Parameters.Clear();
                objSqlCommand.CommandText = "udp_UpdateSchedule";
                objSqlCommand.Parameters.AddWithValue("@ScheduleId", obj.ScheduleId);
                objSqlCommand.Parameters.AddWithValue("@ExerciseName", obj.ExerciseName);
                objSqlCommand.Parameters.AddWithValue("@DateTime", obj.DateTime);
                objSqlCommand.Parameters.AddWithValue("@Location", obj.Location);
                objSqlCommand.Parameters.AddWithValue("@TrainerId", obj.TrainerId);
                objSqlCommand.Parameters.AddWithValue("@GroupsId", obj.GroupsId);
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
                objSqlCommand.CommandText = "udp_DeleteSchedule";
                objSqlCommand.Parameters.AddWithValue("@ScheduleId", id);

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

        public override List<Schedule> GetAll()
        {
            throw new NotImplementedException();
        }
    }
}