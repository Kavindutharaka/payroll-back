using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;
using System.Data;
using back_end.Models;
using System.Net.Http.Headers;

namespace back_end.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class MasterController : ControllerBase
    {
        private readonly IConfiguration _configuration;
        string dbcon;
        DataTable tb;
        SqlDataReader myR;
        SqlConnection myCon;
        SqlCommand myCom;

        public MasterController(IConfiguration configuration)
        {
            _configuration = configuration;
            dbcon = _configuration.GetSection("DBCon").Value;
            myCon = new SqlConnection(dbcon);
        }

        [HttpPost("sp")]
        public ActionResult sp(Master udata)
        {
            string qu = @" " + udata.SysID + ";";

            tb = new DataTable();

            myCon.Open();
            myCom = new SqlCommand(qu, myCon);
            myR = myCom.ExecuteReader();
            tb.Load(myR);
            myR.Close();
            myCon.Close();

            return new OkObjectResult(tb);
        }
    }
}