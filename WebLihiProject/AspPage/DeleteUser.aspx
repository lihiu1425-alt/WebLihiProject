<%@ Page Title="" Language="C#" MasterPageFile="~/Site1.Master" AutoEventWireup="true" CodeBehind="DeleteUser.aspx.cs" Inherits="WebLihiProject.AspPage.DeleteUser" %>
<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
       <style>
        </style>
     <br /> 
 <br />
 <br />
 <br />
 <br />
 <br />
<br />
<br />
   <span style='font-size:20px;'>&#127800;</span>
  <body align ="center" style=" background-color: rgb(228, 148, 197)">>
    <h1>Delete From</h1>
            <form action="DeleteUser.aspx" runat="server" method="post" class="myform" onsubmit="return CheckFromAll()"  >



       <input type="text" id="fname" name="fname" placeholder="first name"  />

       <br />
       

       <input type="submit" id="submit" name="submit" value="Delete" />

       <br />


   </form>
      <%=message %>
</asp:Content>
