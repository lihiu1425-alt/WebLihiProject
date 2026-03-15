using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace WebLihiProject.AspPage
{
    public partial class LoginPage : System.Web.UI.Page
    {
        public string msg;
        public int s;
        string fileName = General.FileName;
        protected void Page_Load(object sender, EventArgs e)
        {
            if (this.IsPostBack)//הסבר נוסף יבוא
            {

                string fname = Request.Form["fname"].ToString();//לשנות
                string pass = Request.Form["pass"].ToString();//לצורך זיהוי 

                if (fname != null && pass != null)

                {
                    string loginsql = "SELECT * FROM UserTable WHERE UserName = '" + fname + "' AND Password = '" + pass + "'";
                    if (Helper.IsExist(fileName, loginsql))
                    {
                        DataTable table = Helper.ExecuteDataTable(fileName, loginsql);
                        int length = table.Rows.Count;
                        if (length == 0)
                        {
                            msg = "אין נרשמים";
                            Response.Redirect("LoginUser.aspx");
                        }
                        else
                        {
                            // msg = "welcome " + fname;
                            Session["userName"] = table.Rows[0]["UserName"].ToString();///תשמור לי
                            Session["admin"] = table.Rows[0]["IsAdmin"].ToString();///תשמור לי
                            if (Session["admin"].ToString() == "1")//אם אני מנהל 
                            {
                                msg = "***welcome administrator " + Session["userName"].ToString();//תרשום לי ברוך הבא מנהל ושם שלי
                            }
                            else
                            {
                                msg = "welcome " + Session["userName"].ToString();// ברוך הבא רגיל
                            }
                            //  Response.Redirect("UpdateUser.aspx");

                        }
                    }
                }
            }



        }
    }
}