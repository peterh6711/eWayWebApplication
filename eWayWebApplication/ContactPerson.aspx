<%@ Page Title="Contact" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="ContactPerson.aspx.cs" Inherits="eWayWebApplication.ContactPerson" %>

<asp:Content ID="BodyContent" ContentPlaceHolderID="MainContent" runat="server">
    <p>
        <br />
        <asp:Label ID="lblEmail" runat="server" Text="Enter contact person email: " style="width: 250px;"></asp:Label>
        <input id="personEmail" runat="server" type="text" placeholder="Enter email" style="width: 250px;" onchange="txtEmail_TextChanged" visible="true" />

        <input id="inputemail" runat="server" list="emails" name="email" onchange="emails_Changed" style="width: 250px;" visible="false">

        <datalist id="emails">
          <option value="">
        </datalist>
    </p>
    <div>
        <br />
        <asp:Button ID ="btnSearch" Text="Search" style="width: 90px;" runat="server" />
    </div>
    <p>&nbsp;</p>
    <asp:FormView ID="contactDetail" runat="server" ItemType="eWayWebApplication.Models.ContactDetail" SelectMethod="GetContact" RenderOuterTable="false">
        <ItemTemplate>
            <div>
                <h2><%#:Item.FileAs %></h2>
                <!--<h3><%#:Item.TelephoneNumber1 %></h3>-->
            </div>
            <br />
            <table>
                <tr>
                    <td>
                        <!--<img src="/Catalog/Images/<%#:Item.ProfilePicture %>" style="border:solid; height:300px" alt="<%#:Item.FileAs %>"/>-->
                    </td>
                    <td>&nbsp;</td>  
                    <td style="vertical-align: top; text-align: left;">
                        <span><b>First Name:</b>&nbsp;<%#:Item.FirstName %></span><br />
                        <span><b>Middle Name:</b>&nbsp;<%#:Item.MiddleName %></span><br />
                        <span><b>Last Name:</b>&nbsp;<%#:Item.LastName %></span><br />
                        <span><b>Title:</b>&nbsp;<%#:Item.Title %></span><br />
                        <br />
                        <span><b>Home Address City:</b>&nbsp;<%#:Item.HomeAddressCity %></span><br />
                        <span><b>Home Address Street:</b>&nbsp;<%#:Item.HomeAddressStreet %></span><br />
                        <span><b>Home Address Postal Code:</b>&nbsp;<%#:Item.HomeAddressPostalCode %></span><br />
                        <span><b>Home Address State:</b>&nbsp;<%#:Item.HomeAddressState %></span><br />
                        <br />
                        <span><b>Business Address City:</b>&nbsp;<%#:Item.BusinessAddressCity %></span><br />
                        <span><b>Business Address Street:</b>&nbsp;<%#:Item.BusinessAddressStreet %></span><br />
                        <span><b>Business Address Postal Code:</b>&nbsp;<%#:Item.BusinessAddressPostalCode %></span><br />
                        <span><b>Business Address State:</b>&nbsp;<%#:Item.BusinessAddressState %></span><br />
                        <br />
                        <span><b>Telephone Number:</b>&nbsp;<%#:Item.TelephoneNumber1 %></span><br />
                        <span><b>Email:</b>&nbsp;<%#:Item.Email1Address %></span><br />
                        <br />
                        <span><b>Note:</b>&nbsp;<%#:Item.Note %></span><br />
                    </td>
                </tr>
            </table>
        </ItemTemplate>
    </asp:FormView>
</asp:Content>
