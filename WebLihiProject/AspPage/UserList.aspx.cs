using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace WebLihiProject.AspPage
{
    public partial class UserList : System.Web.UI.Page
    {

        public string msg = "";
        public  string sqlSelect;
        protected void Page_Load(object sender, EventArgs e)
        {
            if (Session["admin"].ToString() == "1")
            {
                string fileName = "LihiDataBase.mdf";
                string tableName = "UserTable";
                sqlSelect = "SELECT * FROM " + tableName;
                DataTable table = Helper.ExecuteDataTable(fileName, sqlSelect);
                int lenght = table.Rows.Count;
                if (lenght == 0) msg = "איך נרשמים";
                else
                {
                    GetAllUser(table, lenght);
                    msg = "אנשים " + lenght + " נרשמו";
                }
            }
            else
            {
                msg = " ***sorry, you are not admin*** ";
            }
        }

        private void GetAllUser(DataTable table, int lenght)
        {
            Response.Write("<table border ='2'  class = 'teble'> <tr>");
            Response.Write("<td>  UserName </td>");
            Response.Write("<td>  Email </td>");
            Response.Write("<td> password </td>");
            Response.Write("<td> Gender </td>");
            Response.Write("<td> BornYear</td>");
            Response.Write("<td>  IsAdmin </td>");

            Response.Write("</tr>");
            for(int i = 0;i<lenght; i++)
            {
                Response.Write("<tr>");
                Response.Write("<td>" + table.Rows[i]["UserName"].ToString() + "</td>");
                Response.Write("<td>" + table.Rows[i]["Email"].ToString() + "</td>");
                Response.Write("<td>" + table.Rows[i]["Password"].ToString() + "</td>"); 
                Response.Write("<td>" + table.Rows[i]["Gender"].ToString() + "</td>");
                Response.Write("<td>" + table.Rows[i]["BornYear"].ToString() + "</td>");
                Response.Write("<td>" + table.Rows[i]["IsAdmin"].ToString() + "</td>");
                Response.Write("</tr>");
            }
            Response.Write("</table>");
           
        }
    }
}