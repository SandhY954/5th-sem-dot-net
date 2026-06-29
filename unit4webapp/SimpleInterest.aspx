<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="SimpleInterest.aspx.cs" Inherits="unit4webapp.SimpleInterest" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title>Simple Interest</title>
</head>
<body>
    <form id="form1" runat="server">
        <h2>Simple Interest Calculator</h2>
    Principal : <asp:TextBox ID="txtP" runat="server" OnTextChanged="txtP_TextChanged" /><br/>
    Rate (%)  : <asp:TextBox ID="txtR" runat="server" /><br/>
    Time (yr) : <asp:TextBox ID="txtT" runat="server" /><br/>
    <asp:Button ID="btnCalc" runat="server" Text="Calculate" OnClick="btnCalc_Click" /><br/>
      <asp:Label  ID="lblResult" runat="server" ForeColor="Green" />
    </form>
</body>
</html>
