using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace WebLihiProject.AspPage
{
    public partial class UpdateUser : System.Web.UI.Page
    {
        public string message;
        public int s;
        string fileName = General.FileName;
        protected void Page_Load(object sender, EventArgs e)
        {
            if (Session["admin"].ToString() == "1")
            {



                if (this.IsPostBack)
                {
                    s = this.Update1();
                }
                if (s > 0)
                {
                    message = "Update success";
                }
                else
                {
                    message = "Update failed";
                }
            }
            else
            {
                message = " ***sorry, you are not admin*** ";
            }
        }

        private int Update1()
        {
            int success = -1;
            string fname = Request.Form["fname"].ToString();
            string pass = Request.Form["pass"].ToString();
            if (fname != null && pass != null)
            {
                string sql = "UPDATE UserTable SET UserName = '" + fname + "' WHERE Password = '" + pass + "'";
                Helper.DoQuery(fileName, sql);
                success = 1;
            }
            return success;



        }

    }
}
