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

        public void UpdateCandidate(CandidateDbModel candidateDbModel,int id)
        {
            SqlConnection con = new SqlConnection(connection);
            SqlCommand cmd = new SqlCommand("",con);
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@Id", id);
            cmd.Parameters.AddWithValue("@Name", candidateDbModel.Name);
            cmd.Parameters.AddWithValue("@Email", candidateDbModel.Email);
            con.Open();
            cmd.ExecuteNonQuery();
            con.Close();
        }
        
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

        public void AddCandidate(CandidateDbModel dbModel)
        {
            SqlConnection con=new SqlConnection(connection);
            SqlCommand cmd = new SqlCommand("AddCandidateData", con);
            cmd.CommandType=CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@Name", dbModel.Name);
            cmd.Parameters.AddWithValue("@Email", dbModel.Email);
            con.Open();
            cmd.ExecuteReader();
            con.Close();

        }
    }
}