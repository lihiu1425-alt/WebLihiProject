using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace WebLihiProject.AspPage
{
    public partial class DeleteUser : System.Web.UI.Page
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
                    s = this.DelUser();
                }
                if (s > 0)
                {
                    message = "Delete success";
                }
                else
                {
                    message = "Delete failed";
                }
            }
            else
            {
                message = "***sorry, you are not admin***  ";
            }
        }

        private int DelUser()
        {
            int success = -1;
            string fname = Request.Form["fname"].ToString();
            if (fname != null)
            {
                string sql = "DELETE FROM UserTable WHERE UserName = '" + fname + "'";
                Helper.DoQuery(fileName, sql);
                success = 1;
            }
            return success;
        }
    }
}