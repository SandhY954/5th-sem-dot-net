<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="Register.aspx.cs" Inherits="unit4webapp.Register" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title></title>
</head>
<body>
    <form id="form1" runat="server">
        <div>
            <asp:Label Text="Name" runat="server" />
            <asp:TextBox runat="server" ID="txtname" />
            <asp:RequiredFieldValidator ErrorMessage="please enter name" ControlToValidate="txtName" runat="server"></asp:RequiredFieldValidator>
            <br />
            <asp:Label Text="Email" runat="server" />

            <asp:TextBox runat="server" ID="txtemail" TextMode="Email"/>
            <asp:RequiredFieldValidator ErrorMessage="Enter email" ControlToValidate="txtEmail" runat="server" />
            <br />
            <asp:Label Text="Address" runat="server" />
            <asp:TextBox runat="server" ID="Address" />
            <br />
            <asp:Label Text="Course" runat="server" />
            <asp:DropDownList runat="server" ID="txtCourse">
                <asp:ListItem Text="BCA" />
                 <asp:ListItem Text="BIT" />
                 <asp:ListItem Text="BBA" />
            </asp:DropDownList>
            <br />
            <asp:Label Text ="Gender" runat="server" />
            <asp:RadioButtonList runat="server" ID="txtGender">
                <asp:ListItem Text="Male" />
                <asp:ListItem Text="Female" />
             </asp:RadioButtonList>
            <br />
            <asp:Button Text="Register" ID="btnRegister" Onclick="btnRegister_Click" runat="server" />
            <asp:Button Text="send to next page" ID="btnNext" Onclick="btnNext_Click" runat="server" />
               
                

           

        </div>
        <asp:Label  ID="txtResult" Text="your data is:" runat="server" />
    </form>
</body>
</html>
