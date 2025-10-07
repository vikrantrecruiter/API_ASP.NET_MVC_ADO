using APIWithMVC.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Web.Http;
using System.Web.Mvc;
using System.Web.UI.WebControls;

namespace APIWithMVC.Controllers
{
    public class CandidateAPIController : ApiController
    {
        CandidateDbContext db = new CandidateDbContext();

        [System.Web.Http.HttpGet]
        public IHttpActionResult GetEmployee()
        {
            List<CandidateDbModel> list = db.GetList();
            return Ok(list);
        }

        [System.Web.Http.HttpPost]
        public  IHttpActionResult PostEmployee(CandidateDbModel candidateDb)
        {
            db.AddCandidate(candidateDb);
            return Ok();
        }

        [System.Web.Http.HttpPut]
        public IHttpActionResult PutCandidate(CandidateDbModel candidate,int ID)
        {
            db.UpdateCandidate(candidate,ID);
            return Ok();
        }


    }
}
