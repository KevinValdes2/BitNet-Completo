<%@ Page Language="C#" AutoEventWireup="true" CodeFile="TicketsMtto.aspx.cs" Inherits="TicketsMtto" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title>Tickets Facilities</title>
    
    <link href="css/bootstrap.css" rel="stylesheet" />
    <script src="js/jquery.min.js"></script>
    <script src="js/bootstrap.js"></script>
    <script src="js/all.js"></script>
    <meta name="viewport" content="width=device-width, minimum-scale=1.0, maximum-scale=1.0, user-scalable=no" />
    <script src="Aplicacion/js/all.js"></script>

    <%--<link href="//maxcdn.bootstrapcdn.com/bootstrap/3.3.0/css/bootstrap.min.css" rel="stylesheet" id="bootstrap-css"/>--%>
<script src="//maxcdn.bootstrapcdn.com/bootstrap/3.3.0/js/bootstrap.min.js"></script>
<script src="//code.jquery.com/jquery-1.11.1.min.js"></script>

    <style type="text/css">

        .btn-primary {
    color: #fff;
    background-color: #337ab7;
    border-color: #2e6da4;
}

        .btn-info {
    color: #fff;
    background-color: #5bc0de;
    border-color: #46b8da;
}

    </style>

</head>
<body>
    <form id="form1" runat="server">
        <div class="container">    
            
    <div id="signupbox" style=" margin-top:10px" class="mainbox col-md-6 col-md-offset-3 col-sm-8 col-sm-offset-2">
        <div class="panel panel-info">
            <div class="panel-heading">
                <div>  <asp:Image ID="Image1" runat="server" ImageUrl="~/images/log.png" Height="25px" Width="78px" /></div>
                <div class="panel-title">Solicitud de Servicio de Facilities</div>
                <div style="float:right; font-size: 90%; position: relative; top:-10px; font-weight: bold; text-decoration: underline;">Folio: <asp:Label ID="lblFolio" runat="server" Text="Label"></asp:Label></div>
            </div>  
            <div class="panel-body" >
                
                    <div  class="form-horizontal" >
                       
                        <div id="div_id_select" class="form-group required">
                            
                            <label class="control-label col-md-4"> Nombre </label>
                            <div class="controls col-md-8 "  style="margin-bottom: 10px">
                            <asp:TextBox ID="txtnombre" class="input-md  textinput textInput form-control" placeholder="Nombre:" runat="server"></asp:TextBox>
                               
                                <asp:RequiredFieldValidator ID="RequiredFieldValidator1" runat="server" ErrorMessage="*Campo Requerido*" Font-Size="Smaller" ControlToValidate="txtnombre" ForeColor="Red"></asp:RequiredFieldValidator>

                            </div>
                        </div> 
                        <div id="div_id_As" class="form-group required">
                            <label class="control-label col-md-4">Apellido </label>
                            <div class="controls col-md-8 "  style="margin-bottom: 10px">
                                 <asp:TextBox  ID="txtapellido" placeholder="Apellido:" class="input-md  textinput textInput form-control"  runat="server"></asp:TextBox>
                                 <asp:RequiredFieldValidator ID="RequiredFieldValidator2" runat="server" ErrorMessage="*Campo Requerido*" ControlToValidate="txtapellido" ForeColor="Red" Font-Size="Smaller"></asp:RequiredFieldValidator>

                            </div>
                        </div>
                       
                         <div id="div_id_Dep" class="form-group required">
                            <label class="control-label col-md-4">Departamento </label>
                            <div class="controls col-md-8 "  style="margin-bottom: 10px">
                                <asp:DropDownList ID="cmbDep" class="input-md  textinput textInput form-control" runat="server">
                                    <asp:ListItem>Seleccionar:</asp:ListItem>
                                    <asp:ListItem>Calidad</asp:ListItem>
                                    <asp:ListItem>Compras</asp:ListItem>
                                    <asp:ListItem>Direccion</asp:ListItem>
                                    <asp:ListItem>Extrusion</asp:ListItem>
                                    <asp:ListItem>Finanzas</asp:ListItem>
                                    <asp:ListItem>Ingenieria</asp:ListItem>
                                    <asp:ListItem>IT</asp:ListItem>
                                    <asp:ListItem>Logistica</asp:ListItem>
                                    <asp:ListItem>Mantenimiento</asp:ListItem>
                                    <asp:ListItem>Mejora Continua</asp:ListItem>
                                    <asp:ListItem>Recursos Humanos</asp:ListItem>
                                    <asp:ListItem>Seguridad</asp:ListItem>
                                    <asp:ListItem>Sistemas de Calidad</asp:ListItem>
                                    <asp:ListItem>Producción</asp:ListItem>
                                </asp:DropDownList>
                             <asp:RequiredFieldValidator ID="RequiredFieldValidator7" runat="server" ErrorMessage="*Campo Requerido*" Font-Size="Smaller" ControlToValidate="cmbDep" InitialValue="Seleccionar:" ForeColor="Red"></asp:RequiredFieldValidator>

                            </div>
                        </div>

                        <div id="div_id_email" class="form-group required">
                            <label class="control-label col-md-4">Teléfono</label>
                            <div class="controls col-md-8 ">
                                <asp:TextBox ID="txttelefono" class="input-md  textinput textInput form-control" placeholder="Teléfono" runat="server" TextMode="Phone"></asp:TextBox>                                 
                                <asp:RequiredFieldValidator ID="RequiredFieldValidator3" runat="server" ErrorMessage="*Campo Requerido*" Font-Size="Smaller" ControlToValidate="txttelefono" ForeColor="Red"></asp:RequiredFieldValidator>

                            </div>
                            </div>
                        
                        
                        <div class="form-group required">
                            <label class="control-label col-md-4">Correo</label>
                            <div class="controls col-md-8 ">
                                <asp:TextBox ID="txtcorreo" class="input-md  textinput textInput form-control text-lowercase" placeholder="Correo" runat="server" ></asp:TextBox>  
                                <asp:Label ID="lblcorreo" runat="server" Text="@voss.net"></asp:Label>
                                <asp:RequiredFieldValidator ID="RequiredFieldValidator4" runat="server" ErrorMessage="*Campo Requerido*" Font-Size="Smaller" ControlToValidate="txtcorreo" ForeColor="Red"></asp:RequiredFieldValidator>

                            </div> 

                        </div>
                       
                        <div id="div_id_password1" class="form-group required">
                            <label class="control-label col-md-4">Categoria </label>
                            <div class="controls col-md-8 ">

                                <asp:DropDownList ID="cmbCategorias"  class="input-md  textinput textInput form-control" runat="server" Font-Size="Medium">
                                    <asp:ListItem>Seleccionar:</asp:ListItem>
                                    <asp:ListItem>Bajadas Eléctricas</asp:ListItem>
                                    <asp:ListItem>Bajadas Neúmaticas</asp:ListItem>
                                    <asp:ListItem>Comedor</asp:ListItem>
                                    <asp:ListItem>Iluminación</asp:ListItem>
                                    <asp:ListItem>Oficinas</asp:ListItem>
                                    <asp:ListItem>Sanitarios</asp:ListItem>
                                    <asp:ListItem>Otro</asp:ListItem>
                                </asp:DropDownList>

                                 <asp:RequiredFieldValidator ID="RequiredFieldValidator6" runat="server" ErrorMessage="*Campo Requerido*" Font-Size="Smaller" ControlToValidate="cmbCategorias" InitialValue="Seleccionar:" ForeColor="Red"></asp:RequiredFieldValidator>

                            </div> 

                            </div>

                        <div  class="form-group required">
                             <label " class="control-label col-md-4  requiredField">Descripción</label>
                             <div class="controls col-md-8 ">
                                <asp:TextBox ID="txtdesc" class="input-md  textinput textInput form-control" placeholder="Descripción" runat="server" TextMode="MultiLine"></asp:TextBox>                            
                                <asp:RequiredFieldValidator ID="RequiredFieldValidator5" runat="server" ErrorMessage="*Campo Requerido*" Font-Size="Smaller" ControlToValidate="txtdesc" ForeColor="Red"></asp:RequiredFieldValidator>

                             </div>     
                            </div>


                         <div  class="form-group required">
                             <label " class="control-label col-md-4  requiredField">Adjuntar Archivo</label>
                             <div class="controls col-md-8 ">
                                 <asp:FileUpload ID="FileUpload1" runat="server" />
                                 <br />
                                 <asp:FileUpload ID="FileUpload2" runat="server" />
                             </div>
                            
                              
                            </div>
                        
                    <%--<div id="div_id_name" class="form-group required"> 
                            <label for="id_name" class="control-label col-md-4  requiredField"> full name<span class="asteriskField">*</span> </label> 
                            <div class="controls col-md-8 "> 
                                <input class="input-md textinput textInput form-control" id="id_name" name="name" placeholder="Your Frist name and Last name" style="margin-bottom: 10px" type="text" />
                            </div>
                        </div>
                        <div id="div_id_gender" class="form-group required">
                            <label for="id_gender"  class="control-label col-md-4  requiredField"> Gender<span class="asteriskField">*</span> </label>
                            <div class="controls col-md-8 "  style="margin-bottom: 10px">
                                 <label class="radio-inline"> <input type="radio" name="gender" id="id_gender_1" value="M"  style="margin-bottom: 10px">Male</label>
                                 <label class="radio-inline"> <input type="radio" name="gender" id="id_gender_2" value="F"  style="margin-bottom: 10px">Female </label>
                            </div>
                        </div>
                        <div id="div_id_company" class="form-group required"> 
                            <label for="id_company" class="control-label col-md-4  requiredField"> company name<span class="asteriskField">*</span> </label>
                            <div class="controls col-md-8 "> 
                                 <input class="input-md textinput textInput form-control" id="id_company" name="company" placeholder="your company name" style="margin-bottom: 10px" type="text" />
                            </div>
                        </div> 
                        <div id="div_id_catagory" class="form-group required">
                            <label for="id_catagory" class="control-label col-md-4  requiredField"> catagory<span class="asteriskField">*</span> </label>
                            <div class="controls col-md-8 "> 
                                 <input class="input-md textinput textInput form-control" id="id_catagory" name="catagory" placeholder="skills catagory" style="margin-bottom: 10px" type="text" />
                            </div>
                        </div> 
                        <div id="div_id_number" class="form-group required">
                             <label for="id_number" class="control-label col-md-4  requiredField"> contact number<span class="asteriskField">*</span> </label>
                             <div class="controls col-md-8 ">
                                 <input class="input-md textinput textInput form-control" id="id_number" name="number" placeholder="provide your number" style="margin-bottom: 10px" type="text" />
                            </div> 
                        </div> 
                        <div id="div_id_location" class="form-group required">
                            <label for="id_location" class="control-label col-md-4  requiredField"> Your Location<span class="asteriskField">*</span> </label>
                            <div class="controls col-md-8 ">
                                <input class="input-md textinput textInput form-control" id="id_location" name="location" placeholder="Your Pincode and City" style="margin-bottom: 10px" type="text" />
                            </div> 
                        </div>
               --%><%-- <div class="form-group">
                            <div class="controls col-md-offset-4 col-md-8 ">
                                <div id="div_id_terms" class="checkbox required">
                                    <label for="id_terms" class=" requiredField">
                                         <input class="input-ms checkboxinput" id="id_terms" name="terms" style="margin-bottom: 10px" type="checkbox" />
                                         Agree with the terms and conditions
                                    </label>
                                </div> 
                                    
                            </div>
                        </div> --%>
                        <div class="form-group"> 
                            <div class="aab controls col-md-4 "></div>
                            <div class="controls col-md-8 ">
                                <asp:Button ID="btnenviar" Font-Size="Medium" Height="40px" class="btn btn-primary btn btn-info" runat="server" Text="Enviar Solicitud" OnClick="btnenviar_Click" />
                                <%--<input type="button" name="Signup" value="Enviar Solicitud" class="btn btn btn-primary" id="button-id-signup" />--%>
                            </div>
                        </div>                    
                    
</div>
                
            </div>
        </div>
    </div> 
</div>
    
    </form>
</body>
</html>
