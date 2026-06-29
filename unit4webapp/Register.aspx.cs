using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Xml.Linq;

namespace unit4webapp
{
    public partial class Register : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
           


        }

        protected void btnRegister_Click(object sender, EventArgs e)
        {
            string name = txtname.Text;
            string email = txtemail.Text;
            txtResult.Text = "your data is <br /> Name:" + name + "<br /> Email:" + email;


        }

        protected void btnNext_Click(object sender, EventArgs e)
        {
            string name = txtname.Text;
            string email = txtemail.Text;
            Session.Add("name", name);
            Session.Add("email", email);
            Response.Redirect("Display.aspx");
        }
    }
}