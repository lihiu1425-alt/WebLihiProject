<%@ Page Title="" Language="C#" MasterPageFile="~/Site1.Master" AutoEventWireup="true" CodeBehind="UpdateUser.aspx.cs" Inherits="WebLihiProject.AspPage.UpdateUser" %>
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
        <h1>Update From</h1>
            <form action="UpdateUser.aspx" runat="server" method="post" class="myform" onsubmit="return CheckFromAll()"  >


       <input type="text" id="fname" name="fname" placeholder="first name"  />

       <br />
       

       <input type="text" id="pass" name="pass" placeholder="password" />

       <br />
                <input type="submit" id="submit" name="submit" value="Update" />

      
       <br />

   </form>
     <%=message %>
</asp:Content>
