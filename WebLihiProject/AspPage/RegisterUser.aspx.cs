using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Xml.Linq;

namespace WebLihiProject.AspPage
{
    public partial class RegisterUser : System.Web.UI.Page
    {
        public string message;
        public int s;

        string fileName = General.FileName;
        protected void Page_Load(object sender, EventArgs e)
        {
            if (this.IsPostBack)
            {
                s = this.Insert();
                if (s > 0)
                {
                    message = "Register success";
                }
                else
                {
                    message = "Register failed";
                }
            }
        }

        private int Insert()
        {
            int se = -1;
            string name, pass, mail, gender;
            int bornyear;
            name = Request.Form["fname"].ToString();
            pass = Request.Form["password"].ToString();
            mail = Request.Form["mail"].ToString();
            gender = Request.Form["gender"].ToString();
            bornyear =int.Parse (Request.Form["bornyear"].ToString());
            if(name!=null && pass!= null && mail!=null) 
            {
                string sql = "INSERT INTO UserTable (UserName,Email,Password,Gender,BornYear) VALUES('" + name + "','" + mail + "','" + pass + "','" + gender + "','" + bornyear + "')";
                Helper.DoQuery(fileName, sql);
            }
            return 2;
        }
    }
}