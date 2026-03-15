<%@ Page Title="" Language="C#" MasterPageFile="~/Site1.Master" AutoEventWireup="true" CodeBehind="RegisterUser.aspx.cs" Inherits="WebLihiProject.AspPage.RegisterUser" %>
<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
    <script src="../JavaScript/Validate1.js"> </script>
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
         <style>
      </style>
   
<br />
 <span style='font-size:20px;'>&#127800;</span>
<body align ="center" style=" background-color: rgb(228, 148, 197)">>
        <form action="RegisterUser.aspx" runat="server" method="post" class="myform" onsubmit="return CheckNameLength()"   >

<h1> RegisterUser form </h1>

       <input type="text" id="fname" name="fname" placeholder="first name"  />

       <br />
       

       <input type="text" id="password" name="password" placeholder="password" />

       <br />

                <input type="text" id="mail" name="mail" placeholder="mail" />

<br />


                <input type="text" id="bornyear" name="bornyear" placeholder="bornyear" />

<br />

                           <input type="text" id="gender" name="gender" placeholder="gender" />

<br />
       <input type="submit" id="submit" name="submit" value="register"  />

       <br />

 <label id="errormsg"> 

 </label>

   </form>
</asp:Content>
