using System.Data.SqlClient;

namespace HospitalAppointment_API.DAL
{



    public class AppointmentDAL
    {
        private readonly string _connectionString;

        public AppointmentDAL(IConfiguration configuration)
        {
            _connectionString = configuration.GetConnectionString("DefaultConnection");
        }


        public int AddAppointment(string name, string phone, string doctor, DateOnly appointdate, string appointmentTime)
        {
            int i = 0;

            using (SqlConnection con = new SqlConnection(_connectionString))
            {
                using (SqlCommand cmd = new SqlCommand("proc_AddAppointment", con))
                {
                    cmd.CommandType = System.Data.CommandType.StoredProcedure;

                    cmd.Parameters.AddWithValue("@PatientName", name);
                    cmd.Parameters.AddWithValue("@Phone", phone);
                    cmd.Parameters.AddWithValue("@DoctorName", doctor);
                    cmd.Parameters.AddWithValue("@AppointmentDate", appointdate.ToDateTime(TimeOnly.MinValue));
                    cmd.Parameters.AddWithValue("@AppointmentTime", appointmentTime);

                    con.Open();

                    i = cmd.ExecuteNonQuery();
                }
            }


            return i;
        }

    }
}
