<%@ Page Language="C#" AutoEventWireup="true" EnableViewState="false" CodeFile="RpteTicketsMtto.aspx.cs" Inherits="RpteTicketsMtto" %>

<!DOCTYPE html>


<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">

    <!-- Basic -->
    <meta charset="utf-8" />
    <meta http-equiv="X-UA-Compatible" content="IE=edge" />

    <!-- Mobile Metas -->
    <meta name="viewport" content="width=device-width, minimum-scale=1.0, maximum-scale=1.0, user-scalable=no" />

    <!-- Site Metas -->
    <title>TICKETS</title>
   

    <!-- Site Icons -->
    <!-- Bootstrap CSS -->
    <link rel="stylesheet" href="greatseo/css/bootstrap.min.css" />
    <!-- Site CSS -->
    <link rel="stylesheet" href="greatseo/style.css" />
    <!-- ALL VERSION CSS -->
    <link rel="stylesheet" href="greatseo/css/versions.css" />
    <!-- Responsive CSS -->
    <link rel="stylesheet" href="greatseo/css/responsive.css" />
    <!-- Custom CSS -->
    <link rel="stylesheet" href="greatseo/css/custom.css" />

    <%--fontawesome--%>
    <link href="css/fontawesome.min.css" rel="stylesheet" />
     <%--DataTables jQuery--%>
    <link type="text/css" rel="stylesheet" href="https://cdn.datatables.net/1.10.21/css/dataTables.bootstrap.min.css" />
    <link type="text/css" rel="stylesheet" href="https://cdn.datatables.net/responsive/1.0.7/css/responsive.bootstrap.min.css" />
    <script type="text/javascript" src="https://code.jquery.com/jquery-1.12.4.js"></script>
    <script type="text/javascript" src="https://cdn.datatables.net/1.10.21/js/jquery.dataTables.min.js"></script>
    <script type="text/javascript" src="https://cdn.datatables.net/responsive/1.0.7/js/dataTables.responsive.min.js"></script>
    
    <script src="https://cdnjs.cloudflare.com/ajax/libs/jszip/3.1.3/jszip.min.js"></script>
    <script src="https://cdn.datatables.net/buttons/1.6.2/js/dataTables.buttons.min.js"></script> 
    <script src="https://cdn.datatables.net/buttons/1.6.2/js/buttons.html5.min.js"></script> 
    <link href="https://cdn.datatables.net/buttons/1.6.2/css/buttons.dataTables.min.css" rel="stylesheet" />


    <script>
        $(function () {
            $('[id$=GridView1]').prepend($("<thead></thead>").append($('[id$=GridView1]').find("tr:first"))).dataTable({
                "scrollY": "450px",
                "scrollX": "1050px",
                "scrollCollapse": true,
                "paging": false,
                dom: 'Bfrtip',
                buttons: [
                    {
                        extend: 'copyHtml5',
                        text: '<i class="fa fa-files-o"></i>',
                        titleAttr: 'Copy'
                    },
                    {
                        extend: 'excelHtml5',
                        text: '<i class="fa fa-file-excel-o"></i>',
                        titleAttr: 'Excel'
                    }

                ],
                "language": {
                    //"url": "//cdn.datatables.net/plug-ins/1.10.16/i18n/Spanish.json"

                    "sProcessing": "Procesando...",
                    "sLengthMenu": "Mostrar _MENU_ registros",
                    "sZeroRecords": "No se encontraron resultados",
                    "sEmptyTable": "Ningún dato disponible en esta tabla",
                    "sInfo": "Mostrando registros del _START_ al _END_ de un total de _TOTAL_ registros",
                    "sInfoEmpty": "Mostrando registros del 0 al 0 de un total de 0 registros",
                    "sInfoFiltered": "(filtrado de un total de _MAX_ registros)",
                    "sInfoPostFix": "",
                    "sSearch": "Buscar:",
                    "sUrl": "",
                    "sInfoThousands": ",",
                    "sLoadingRecords": "Cargando...",
                    "oPaginate": {
                        "sFirst": "Primero",
                        "sLast": "Último",
                        "sNext": "Siguiente",
                        "sPrevious": "Anterior"
                    },
                    "oAria": {
                        "sSortAscending": ": Activar para ordenar la columna de manera ascendente",
                        "sSortDescending": ": Activar para ordenar la columna de manera descendente"
                    }

                },


            });
        });

    </script>

    <script>
        $(document).ready(function () {
            $('#loginModal').modal('show');
            $(function () {
                $('[data-toggle="tooltip"]').tooltip()
            })
        });
    </script>

    <style type="text/css">
        .boton {
            margin-top: -145px;
            margin-left: 1000px;
            text-decoration: none;
            padding: 10px;
            /*font-weight: 600;*/
            font-size: 15px;
            color: #ffffff;
            background-color: #1b81e4;
            border-radius: 6px;
            /*border: 2px solid #0016b0;*/
        }

        .botonnuevo {
            margin-top: -97px;
            margin-left: 870px;
            text-decoration: none;
            padding: 10px;
            /*font-weight: 600;*/
            font-size: 15px;
            color: #ffffff;
            background-color: #1b81e4;
            border-radius: 6px;
            /*border: 2px solid #0016b0;*/
        }

        .buscador {
            /*margin-top: 23px;*/
            margin-left: 900px;
            margin-right: 3px;
            text-decoration: none;
            padding: 10px;
            /*font-weight: 600;*/
            /*font-size: 15px;
            color: #ffffff;
            background-color: #1b81e4;
            border-radius: 6px;*/
            /*border: 2px solid #0016b0;*/
        }

        .Bloque {
            display: inline-block;
        }

        .textboxs:focus {
            box-shadow: 0 0 5px #03f;
            border-radius: 3px;
        }

        .altura {
            height: 25px;
        }
        /*MENU*/
        nav li ul {
            position: absolute;
            display: none;
            width: 160px;
            box-shadow: 0 2px 12px 0 rgba(0,0,0,.12);
            border: none;
            border-radius: 5px;
            margin: 0px;
            z-index: 3;
            background-color: white;
        }

        nav li:hover ul {
            display: block;
            color: black;
        }

        nav li ul a {
            color: black;
        }

        nav li ul li:hover a {
            background-color: #EAE9E9;
        }


        .auto-style1 {
            width: 122px;
            height: 30px;
        }


        .auto-style2 {
            font-size: 14px;
            letter-spacing: 2px;
            text-transform: uppercase;
            display: inline-block;
            text-align: center;
            cursor: pointer;
            width: 246px;
            font-weight: 600;
            border-radius: 1px;
            position: relative;
            box-shadow: 0 2px 10px rgba(0, 0, 0, 0.16), 0 3px 6px rgba(0, 0, 0, 0.1);
            height: 35px;
            left: 0px;
            top: 0px;
            border: 3px solid #0594a9;
            margin: 0 auto;
            padding: 10px 0px;
        }
    </style>


</head>



<body class="seo_version" >
    <!-- LOADER -->
    <%--   <div id="preloader">
        <div class="loader-wrapper">
            <div class="loader-new">
                <div class="ball"></div>
                <div class="ball"></div>
                <div class="ball"></div>
            </div>
            <div class="text">LOADING...</div>
        </div>
    </div>--%>
    <form id="form1" runat="server">
        <!-- Start header -->
        <header class="top-navbar" style="z-index: -1">
            <nav class="navbar navbar-expand-lg navbar-light bg-light">
                <div class="container">
                    <a class="navbar-brand">
                        <img src="images/log.png" alt="" class="auto-style1" />
                    </a>

                    <%--	<div class="collapse navbar-collapse" id="navbars-seo">
					<ul class="navbar-nav ml-auto">
						<li class="nav-item active"><a class="nav-link" href="Index.aspx">Home</a></li>
                        <li class="nav-item dropdown"> 
                            <a class="nav-link dropdown-toggle" href="#"> Viajes </a>
                            <ul>
                                <li class="" ><a class="nav-link" style="color:black" href="Reporte_Viajes.aspx">Reporte de Viajes</a></li>
                                <li class="" ><a class="nav-link" style="color:black" href="Registro_Viajes.aspx">Nuevo Viaje</a></li>
                            </ul>
                        </li>
						<li class="nav-item"><a class="nav-link" href="#">Trafico</a></li>
						<li class="nav-item dropdown">
							<a class="nav-link dropdown-toggle" href="#" id="dropdown-a" data-toggle="dropdown">ABI </a>
							<div class="dropdown-menu" aria-labelledby="dropdown-a">
								<a class="dropdown-item" href="#">Search Engine Optimization</a>
								<a class="dropdown-item" href="#">Reporting</a>
								<a class="dropdown-item" href="#">Email Marketing</a>
								<a class="dropdown-item" href="#">Website Development</a>
								<a class="dropdown-item" href="#">Social Media Marketing</a>
								<a class="dropdown-item" href="#">Pay Per Click</a>
							</div>
						</li>
                     <li class="nav-item dropdown"> 
                            <a class="nav-link dropdown-toggle" href="#"> Facturacion </a>
                            <ul>
                                <li class="" ><a class="nav-link" style="color:black" href="DocumentoFacturacion.aspx">Doc. Proveedores</a></li>
                                <li class="" ><a class="nav-link" style="color:black" href="Viajes.aspx">Registro de Viajes</a></li>
							</ul>
                        </li>
                        <li class="nav-item"><a class="nav-link" href="#">Cuentas Por Cobrar</a></li>
                         <li class="nav-item dropdown"> 
                            <a class="nav-link dropdown-toggle" href="#"> Catalogos </a>
                            <ul>
                                <li class="" ><a class="nav-link" style="color:black" href="Usuarios.aspx">Usuarios</a></li>
                                <li class="" ><a class="nav-link" style="color:black" href="Clientes.aspx">Clientes</a></li>
                                <li class="" ><a class="nav-link" style="color:black" href="Transportes.aspx">Transportes</a></li>
                                <li class="" ><a class="nav-link" style="color:black" href="Proveedores.aspx">Proveedores</a></li>
                            </ul>
                        </li>
						<li class="nav-item"><a class="nav-link" id="btnLogout"  CausesValidation="False" runat="server">Logout</a></li>
					</ul>
				</div>--%>
                </div>
            </nav>
        </header>

        <!-- End header -->


        <div id="services" class="section lb">
            <div class="container-fluid" style="margin-top: -40px;">

                <div class="row">

                    <div class="col-sm-12 col-md-12 col-xs-12">
                        <table>

                            <tr>
                                <td>
                                    <h1>Reporte de Tickets Facilities<asp:Label ID="lblfolio" ForeColor="#0594A9" runat="server"></asp:Label></h1>
                                </td>
                                <td>
                                    <%--<asp:TextBox ID="txtparametro" runat="server" placeholder="Parametro" AutoPostBack="True" CausesValidation="True"  Font-Size="Small" class="textboxs altura"  Font-Names="Segoe UI Symbol"  Width="100%" ></asp:TextBox>--%>
                                </td>
                                <td>
                                    <%--<asp:ImageButton ID="bntbuscar" runat="server" Height="20px" ImageUrl="~/logo sesaco/Search-icon.png" OnClick="bntbuscar_Click" Width="25px" CausesValidation="False" />--%>

                                </td>
                            </tr>

                        </table>
                        <hr />




                    </div>

                </div>



                <div class="row">

                    <div class="col-sm-3 col-md-3 col-xs-12">
                        <asp:Label ID="Label6" runat="server" Text="Nombre:" Font-Size="Large"></asp:Label>

                        <p>
                            <asp:TextBox ID="txtnombre" runat="server" placeholder="Nombre" Font-Size="Small" class="textboxs altura" Font-Names="Segoe UI Symbol" Width="100%"></asp:TextBox>

                        </p>



                    </div>


                    <div class="col-sm-3 col-md-3 col-xs-12 ">
                        <asp:Label ID="Label3" runat="server" Text="Apellido" Font-Size="Large"></asp:Label>
                        <p>
                            <asp:TextBox ID="txtapellido" runat="server" placeholder="Apellido" Font-Size="Small" class="textboxs altura" Font-Names="Segoe UI Symbol" Width="100%"></asp:TextBox>
                        </p>

                    </div>


                    <div class="col-sm-3 col-md-3 col-xs-12">

                        <asp:Label ID="Label1" runat="server" Text="Departamento:" Font-Size="Large"></asp:Label>

                        <p>

                            <asp:DropDownList ID="cmbdep" runat="server" Font-Size="Small" class="textboxs altura" Font-Names="Segoe UI Symbol" Width="100%" AutoPostBack="True">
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

                        </p>

                    </div>

                    <div class="col-sm-3 col-md-3 col-xs-12">
                        <asp:Label ID="Label2" runat="server" Text="Teléfono:" Font-Size="Large"></asp:Label>
                        <p>

                            <asp:TextBox ID="txttelefono" placeholder="Teléfono" runat="server" Font-Size="Small" class="textboxs altura" Font-Names="Segoe UI Symbol" Width="100%"></asp:TextBox>

                        </p>

                    </div>

                </div>

                <div class="row">


                    <div class="col-sm-3 col-md-3 col-xs-12">
                        <asp:Label ID="Label4" runat="server" Text="Correo:" Font-Size="Large"></asp:Label>
                        <p>
                            <asp:TextBox ID="txtCorreo" placeholder="Correo" runat="server" Font-Size="Small" class="textboxs altura" Font-Names="Segoe UI Symbol" Width="100%"></asp:TextBox>

                        </p>

                    </div>

                    <div class="col-sm-3 col-md-3 col-xs-12">
                        <asp:Label ID="Label5" runat="server" Text="Categoría:" Font-Size="Large"></asp:Label>
                        <p>
                            <asp:DropDownList ID="cmbcat" runat="server" Font-Size="Small" class="textboxs altura" Font-Names="Segoe UI Symbol" Width="100%" AutoPostBack="True">
                                 <asp:ListItem>Seleccionar:</asp:ListItem>
                                    <asp:ListItem>Bajadas Eléctricas</asp:ListItem>
                                    <asp:ListItem>Bajadas Neúmaticas</asp:ListItem>
                                    <asp:ListItem>Comedor</asp:ListItem>
                                    <asp:ListItem>Iluminación</asp:ListItem>
                                    <asp:ListItem>Oficinas</asp:ListItem>
                                    <asp:ListItem>Sanitarios</asp:ListItem>
                                    <asp:ListItem>Otro</asp:ListItem>
                            </asp:DropDownList>

                        </p>

                    </div>


                    <div class="col-sm-3 col-md-3 col-xs-12">
                        <asp:Label ID="Label7" runat="server" Text="Descripción:" Font-Size="Large"></asp:Label>
                        <p>
                            <asp:TextBox ID="txtdesc" placeholder="Descripción" runat="server" Font-Size="Small" TextMode="MultiLine" Font-Names="Segoe UI Symbol" Width="100%"></asp:TextBox>
                        </p>

                    </div>

                    <div class="col-sm-3 col-md-3 col-xs-12">
                        <asp:Label ID="Label8" runat="server" Text="Estatus:" Font-Size="Large"></asp:Label>
                        <p>
                            <asp:DropDownList ID="cmbestatus" runat="server" Font-Size="Small" class="textboxs altura" Font-Names="Segoe UI Symbol" Width="100%" AutoPostBack="True">
                                <asp:ListItem>Seleccionar:</asp:ListItem>
                               
                                <asp:ListItem>En Proceso</asp:ListItem>
                                <asp:ListItem>Cerrado</asp:ListItem>
                            </asp:DropDownList>

                        </p>

                    </div>
                     </div>
              
                 <div class="row">

                    <div class="col-sm-2 col-md-2 col-xs-12 " style="margin-top: 0px">

                        <button runat="server" causesvalidation="false" value="btnactualizar" id="Actualizar" class="bttn-new-a" style="margin-top: 26px; width: 125px; text-align: center; line-height: 90%; height: 35px; font-size: 14px;">Actualizar</button>

                    </div>

                    <div class="col-sm-2 col-md-2 col-xs-12 " style="margin-top: 0px">
                        <button runat="server" causesvalidation="true" value="btnnuevo" id="Nuevo" class="bttn-new-a" style="margin-top: 26px; text-align: center; width: 125px; height: 35px; line-height: 90%; font-size: 14px;">Nuevo</button>

                    </div>

                   <div class="col-sm-2 col-md-2 col-xs-12 " style="margin-top: 0px">
                        <button runat="server" causesvalidation="true" value="btncompras" id="Compras" class="bttn-new-a" style="margin-top: 26px; text-align: center; width: 125px; height: 35px; line-height: 90%; font-size: 14px;">Compras</button>

                    </div>


               </div>
                <p></p>

                <div class="row"> 

                       <div class="col-sm-3 col-md-3 col-xs-12">
                        <asp:Label ID="Label122" runat="server" Text="Asignar a:" Font-Size="Large" Visible="True"></asp:Label>
                        <p>
                            <asp:DropDownList ID="cmbAsignar" runat="server" Font-Size="Small" class="textboxs altura" Font-Names="Segoe UI Symbol" Width="100%" AutoPostBack="True" Visible="True">
                                <asp:ListItem>Seleccionar:</asp:ListItem>
                                <asp:ListItem Value="Daniel.Ruiz@voss.net">Daniel Ruiz</asp:ListItem>
                                <asp:ListItem Value="Enrique.Mendoza@voss.net">Enrique Mendoza</asp:ListItem>
                                
                               
                            </asp:DropDownList>

                        </p>

                    </div>

                    

                      <div class="col-sm-3 col-md-3 col-xs-12">
                        <asp:Label ID="Label13" runat="server" Text="Fecha Compromiso:" Font-Size="Large" Visible="True"></asp:Label>
                        <p>
                           <asp:TextBox ID="txtFc" runat="server" TextMode="Date" Font-Size="Small" class="textboxs altura" Font-Names="Segoe UI Symbol" Width="80%" Visible="True"></asp:TextBox>
                        </p>
                       
                         </div>  
                   

                     <div class="col-sm-2 col-md-2 col-xs-12 " style="margin-top: 0px">
                        <button runat="server" causesvalidation="true" value="btnasignar" id="Asignar" class="bttn-new-a" style="margin-top: 26px; text-align: center; width: 125px; height: 35px; line-height: 90%; font-size: 14px;" visible="True">Asignar</button>
                        
                    </div>
                    

                </div>

               

                <br />
                
               

                <div class="row ">
                    <div class="col-md-12 col-md-12 col-xs-12 " style="text-align: center">


                        <asp:GridView ID="GridView1" runat="server" AutoGenerateColumns="False" BorderColor="#999999" BorderStyle="None" CellPadding="4" ForeColor="#333333" GridLines="Vertical" Width="100%" Style="height: auto;" CssClass="display compact" OnRowCommand="GridView1_RowCommand" Font-Names="Arial" Font-Size="11px">
                            <AlternatingRowStyle BackColor="White" />
                            <Columns>

                                <asp:TemplateField HeaderText="Editar">
                                    <EditItemTemplate>
                                        <asp:TextBox ID="TextBox2" runat="server" Text='<%# Bind("ID") %>'></asp:TextBox>
                                    </EditItemTemplate>
                                    <ItemTemplate>
                                        <div class="auto-style42">
                                            <%--<asp:LinkButton ID="LinkButton1" runat="server" CommandArgument="<%# ((GridViewRow) Container).RowIndex %>" CommandName="Select" Font-Bold="True" Font-Size="13px" ForeColor="#0000CC" Text='<%# Bind("ID") %>' ToolTip="Clic para Modificar Estatus" CausesValidation="false" Visible="false"></asp:LinkButton>--%>
                                            <asp:ImageButton ID="ImageButton2" runat="server" CausesValidation="True" CommandArgument="<%# ((GridViewRow) Container).RowIndex %>" CommandName="Editar" Height="23px" ImageUrl="~/images/edita.png" Width="22px" />
                                        </div>
                                    </ItemTemplate>
                                    <ItemStyle Width="35px" />
                                </asp:TemplateField>
                                <asp:TemplateField HeaderText="Folio">
                                    <EditItemTemplate>
                                        <asp:TextBox ID="TextBox15" runat="server" Text='<%# Bind("Folio") %>'></asp:TextBox>
                                    </EditItemTemplate>
                                    <ItemTemplate>
                                        <asp:Label ID="Label13" runat="server" Text='<%# Bind("Folio") %>'></asp:Label>
                                    </ItemTemplate>
                                </asp:TemplateField>
                                <asp:BoundField DataField="Nombre" HeaderText="Nombre" />
                                <asp:TemplateField HeaderText="Nombre" Visible="False">
                                    <EditItemTemplate>
                                        <asp:TextBox ID="TextBox3" runat="server" Text='<%# Bind("Nombre") %>'></asp:TextBox>
                                    </EditItemTemplate>
                                    <ItemTemplate>
                                        <asp:Label ID="Label2" runat="server" Text='<%# Bind("Nombre") %>'></asp:Label>
                                    </ItemTemplate>
                                </asp:TemplateField>
                                <asp:TemplateField HeaderText="Apellido" Visible="False">
                                    <EditItemTemplate>
                                        <asp:TextBox ID="TextBox4" runat="server" Text='<%# Bind("Apellido") %>'></asp:TextBox>
                                    </EditItemTemplate>
                                    <ItemTemplate>
                                        <asp:Label ID="Label1" runat="server" Text='<%# Bind("Apellido") %>'></asp:Label>
                                    </ItemTemplate>
                                </asp:TemplateField>
                                <asp:TemplateField HeaderText="Departamento">
                                    <EditItemTemplate>
                                        <asp:TextBox ID="TextBox5" runat="server" Text='<%# Bind("Departamento") %>'></asp:TextBox>
                                    </EditItemTemplate>
                                    <ItemTemplate>
                                        <asp:Label ID="Label3" runat="server" Text='<%# Bind("Departamento") %>'></asp:Label>
                                    </ItemTemplate>
                                </asp:TemplateField>
                                <asp:TemplateField HeaderText="Teléfono">
                                    <EditItemTemplate>
                                        <asp:TextBox ID="TextBox6" runat="server" Text='<%# Bind("Telefono") %>'></asp:TextBox>
                                    </EditItemTemplate>
                                    <ItemTemplate>
                                        <asp:Label ID="Label4" runat="server" Text='<%# Bind("Telefono") %>'></asp:Label>
                                    </ItemTemplate>
                                </asp:TemplateField>
                                <asp:TemplateField HeaderText="Correo">
                                    <EditItemTemplate>
                                        <asp:TextBox ID="TextBox7" runat="server" Text='<%# Bind("Correo") %>'></asp:TextBox>
                                    </EditItemTemplate>
                                    <ItemTemplate>
                                        <asp:Label ID="Label5" runat="server" Text='<%# Bind("Correo") %>'></asp:Label>
                                    </ItemTemplate>
                                </asp:TemplateField>
                                <asp:TemplateField HeaderText="Categoria">
                                    <EditItemTemplate>
                                        <asp:TextBox ID="TextBox8" runat="server" Text='<%# Bind("Categoria") %>'></asp:TextBox>
                                    </EditItemTemplate>
                                    <ItemTemplate>
                                        <asp:Label ID="Label6" runat="server" Text='<%# Bind("Categoria") %>'></asp:Label>
                                    </ItemTemplate>
                                </asp:TemplateField>
                                <asp:TemplateField HeaderText="Descripción">
                                    <EditItemTemplate>
                                        <asp:TextBox ID="TextBox9" runat="server" Text='<%# Bind("Descripcion") %>'></asp:TextBox>
                                    </EditItemTemplate>
                                    <ItemTemplate>
                                        <asp:Label ID="Label7" runat="server" Text='<%# Bind("Descripcion") %>'></asp:Label>
                                    </ItemTemplate>
                                </asp:TemplateField>
                                <asp:TemplateField HeaderText="Estatus">
                                    <EditItemTemplate>
                                        <asp:TextBox ID="TextBox11" runat="server" Text='<%# Bind("Estatus") %>'></asp:TextBox>
                                    </EditItemTemplate>
                                    <ItemTemplate>
                                        <asp:Label ID="Label8" runat="server" Text='<%# Bind("Estatus") %>'></asp:Label>
                                    </ItemTemplate>
                                    <ControlStyle Font-Bold="True" />
                                </asp:TemplateField>
                                <asp:TemplateField HeaderText="Fecha Inicio">
                                    <EditItemTemplate>
                                        <asp:TextBox ID="TextBox12" runat="server" Text='<%# Bind("FechaInicio") %>'></asp:TextBox>
                                    </EditItemTemplate>
                                    <ItemTemplate>
                                        <asp:Label ID="Label10" runat="server" Text='<%# Bind("FechaInicio") %>'></asp:Label>
                                    </ItemTemplate>
                                </asp:TemplateField>
                                <asp:TemplateField HeaderText="Fecha Compromiso">
                                    <EditItemTemplate>
                                        <asp:TextBox ID="TextBox10" runat="server" Text='<%# Bind("FechaCierre") %>'></asp:TextBox>
                                    </EditItemTemplate>
                                    <ItemTemplate>
                                        <asp:Label ID="Label9" runat="server" Text='<%# Bind("FechaCierre") %>'></asp:Label>
                                    </ItemTemplate>
                                </asp:TemplateField>
                                <asp:TemplateField HeaderText="Fecha Fin">
                                    <EditItemTemplate>
                                        <asp:TextBox ID="TextBox13" runat="server" Text='<%# Bind("FechaFin") %>'></asp:TextBox>
                                    </EditItemTemplate>
                                    <ItemTemplate>
                                        <asp:Label ID="Label11" runat="server" Text='<%# Bind("FechaFin") %>'></asp:Label>
                                    </ItemTemplate>
                                </asp:TemplateField>
                                <asp:TemplateField HeaderText="Asignado">
                                    <EditItemTemplate>
                                        <asp:TextBox ID="TextBox14" runat="server" Text='<%# Bind("Asignado") %>'></asp:TextBox>
                                    </EditItemTemplate>
                                    <ItemTemplate>
                                        <asp:Label ID="Label12" runat="server" Text='<%# Bind("Asignado") %>'></asp:Label>
                                    </ItemTemplate>
                                </asp:TemplateField>
                            </Columns>
                            <EditRowStyle BackColor="#2461BF" />
                            <FooterStyle BackColor="#0594A9" Font-Bold="True" ForeColor="White" />
                            <HeaderStyle BackColor="#0594A9" Font-Bold="True" ForeColor="White" />
                            <PagerStyle BackColor="#2461BF" ForeColor="White" HorizontalAlign="Center" />
                            <RowStyle BackColor="#EFF3FB" />
                            <SelectedRowStyle BackColor="#D1DDF1" Font-Bold="True" ForeColor="#333333" />
                            <SortedAscendingCellStyle BackColor="#F5F7FB" />
                            <SortedAscendingHeaderStyle BackColor="#6D95E1" />
                            <SortedDescendingCellStyle BackColor="#E9EBEF" />
                            <SortedDescendingHeaderStyle BackColor="#4870BE" />
                        </asp:GridView>

                    </div>
                </div>

                <hr />
            </div>

        </div>

        <%--TERMINA CONTAINER--%>

       

        <!-- Modal HTML -->
       



        <div class="copyrights" style="margin-top: -40px;">
            <div class="container">
                <div class="footer-distributed">
                    <div class="footer-left">
                        <p class="footer-company-name">All Rights Reserved. &copy;  <a href="#">Bit Net - 2024  <%: DateTime.Now.Year %> </a>-<a>  Design By : IT Department </a></p>
                    </div>
                </div>
            </div>
            <!-- end container -->
        </div>
        <!-- end copyrights -->


    </form>
</body>
</html>
