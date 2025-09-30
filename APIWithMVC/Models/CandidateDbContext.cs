using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Web;

namespace APIWithMVC.Models
{
    public class CandidateDbContext
    {
        string connection=ConfigurationManager.ConnectionStrings["myConnection"].ConnectionString;

        public List<CandidateDbModel> GetList()
        {
            List<CandidateDbModel> candidateDbModels = new List<CandidateDbModel>();
            SqlConnection con=new SqlConnection(connection);
            SqlCommand cmd = new SqlCommand("GetCandidateList", con);
            cmd.CommandType = CommandType.StoredProcedure;
            con.Open();
            SqlDataReader sdr=cmd.ExecuteReader();
            while (sdr.Read())
            {
                CandidateDbModel dbModel = new CandidateDbModel();
                dbModel.Id = Convert.ToInt32(sdr["Id"].ToString());
                dbModel.Name=sdr["Name"].ToString();
                dbModel.Email = sdr["Email"].ToString();
                candidateDbModels.Add(dbModel);
            }

            return candidateDbModels;
        }
    }
}