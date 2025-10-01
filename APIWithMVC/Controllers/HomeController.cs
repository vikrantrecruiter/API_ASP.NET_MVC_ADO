using APIWithMVC.Models;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http;
using System.Threading.Tasks;
using System.Web;
using System.Web.Mvc;

namespace APIWithMVC.Controllers
{
    public class HomeController : Controller
    {


        //public HomeController()
        //{
        //    client = new HttpClient();
        //    client.BaseAddress = new Uri("https://localhost:44382/api/");
        //}
        //public async Task<ActionResult> Index()
        //{
        //    List<CandidateDbModel> candidates = new List<CandidateDbModel>();

        //    HttpResponseMessage response = await client.GetAsync("CandidateAPI");

        //    if (response.IsSuccessStatusCode)
        //    {
        //        var data = await response.Content.ReadAsStringAsync();
        //        candidates = JsonConvert.DeserializeObject<List<CandidateDbModel>>(data);
        //    }

        //    return View(candidates);
        //}
        HttpClient client;

        public HomeController()
        {
            client = new HttpClient();
            client.BaseAddress = new Uri("https://localhost:44382/api/");
        }
        public ActionResult Index()
        {
            List<CandidateDbModel> candidates = new List<CandidateDbModel>();

            HttpResponseMessage responseMessage=client.GetAsync("CandidateAPI").Result;
            if(responseMessage.IsSuccessStatusCode)
            {
                string data=responseMessage.Content.ReadAsStringAsync().Result;
                candidates=JsonConvert.DeserializeObject<List<CandidateDbModel>>(data);
            }
            return View(candidates);

        }

        public ActionResult Create()
        {
            return View();
        }

        [HttpPost]
        public ActionResult Create(CandidateDbModel emp)
        {
            client.BaseAddress = new Uri("https://localhost:44382/api/");
            var response =client.PostAsJsonAsync<CandidateDbModel>("CandidateAPI",emp);
            var test=response.Result;
            if (test.IsSuccessStatusCode)
            {
                return RedirectToAction("Index");
            }
            return View("Create");
        }

    }
}