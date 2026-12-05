<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="Equipos.aspx.cs" Inherits="ProyectoProgramacionII.Capa_De_Presentacion.Equipos" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
<meta http-equiv="Content-Type" content="text/html; charset=utf-8"/>
<title>Equipos</title>
</head>

<style>
    * {
        box-sizing: border-box;
    }

    body {
        margin: 0;
        padding: 0;
        font-family: 'Segoe UI', Tahoma, Geneva, Verdana, sans-serif;
        background-color: #eef2f7;
        color: #1e293b;
    }

    /* Barra de Navegación Unificada */
    .navbar {
        background: linear-gradient(90deg, #0b5ed7 0%, #0d6efd 50%, #0b5ed7 100%);
        display: flex;
        align-items: center;
        flex-wrap: wrap;
        box-shadow: 0 4px 14px rgba(13, 110, 253, 0.22);
        padding: 6px 12px;
        gap: 4px;
    }

    /* Botón de Cerrar Sesión (Esquina superior izquierda) */
    .btn-logout {
        color: #ffffff;
        background-color: rgba(15, 23, 42, 0.28);
        border: 1px solid rgba(255, 255, 255, 0.35);
        padding: 8px 14px;
        margin-right: 8px;
        border-radius: 8px;
        font-size: 0.86rem;
        font-weight: 600;
        text-decoration: none;
        transition: all 0.2s ease;
        display: inline-flex;
        align-items: center;
        gap: 6px;
    }

    .btn-logout:hover {
        background-color: #dc3545;
        border-color: #dc3545;
        color: #ffffff;
        transform: translateY(-1px);
        box-shadow: 0 4px 10px rgba(220, 53, 69, 0.45);
    }

    .navbar-brand {
        color: #ffffff;
        font-weight: 700;
        font-size: 1.15rem;
        padding: 9px 16px;
        text-decoration: none;
        background-color: rgba(255, 255, 255, 0.14);
        border-radius: 8px;
        margin-right: 8px;
        letter-spacing: 0.3px;
    }

    .nav-link {
        color: rgba(255, 255, 255, 0.9);
        text-decoration: none;
        padding: 10px 14px;
        border-radius: 8px;
        display: inline-block;
        transition: all 0.2s ease;
        font-size: 0.92rem;
        font-weight: 500;
    }

    .nav-link:hover {
        background-color: rgba(255, 255, 255, 0.18);
        color: #ffffff;
    }

    .nav-link.active {
        background-color: #ffffff;
        color: #0d6efd;
        font-weight: 700;
        box-shadow: 0 2px 6px rgba(0, 0, 0, 0.12);
    }

    /* Contenedor Principal */
    .container {
        max-width: 1100px;
        margin: 36px auto;
        padding: 0 20px;
    }

    /* Tarjetas de Secciones */
    .card {
        background: linear-gradient(180deg, #ffffff 0%, #f8fafc 100%);
        padding: 28px 30px;
        border-radius: 16px;
        box-shadow: 0 8px 24px rgba(15, 23, 42, 0.06);
        border: 1px solid #e2e8f0;
        border-top: 5px solid #0d6efd;
        margin-bottom: 28px;
        transition: box-shadow 0.25s ease;
    }

    .card:hover {
        box-shadow: 0 12px 28px rgba(15, 23, 42, 0.08);
    }

    .card h2 {
        margin-top: 0;
        margin-bottom: 20px;
        color: #0f172a;
        font-size: 1.45rem;
        font-weight: 700;
        letter-spacing: -0.3px;
        border-bottom: 2px solid #e2e8f0;
        padding-bottom: 12px;
    }

    /* Formulario en Cuadrícula */
    .form-grid {
        display: grid;
        grid-template-columns: repeat(auto-fit, minmax(220px, 1fr));
        gap: 20px;
        margin-bottom: 24px;
    }

    .form-group {
        display: flex;
        flex-direction: column;
    }

    .form-group label {
        font-weight: 600;
        font-size: 0.9rem;
        margin-bottom: 7px;
        color: #334155;
    }

    .form-control {
        padding: 11px 14px;
        border: 1px solid #cbd5e1;
        border-radius: 10px;
        font-size: 0.95rem;
        background-color: #ffffff;
        color: #0f172a;
        transition: all 0.2s ease;
    }

    .form-control:hover {
        border-color: #94a3b8;
    }

    .form-control:focus {
        border-color: #0d6efd;
        outline: none;
        box-shadow: 0 0 0 4px rgba(13, 110, 253, 0.15);
    }

    /* Contenedor de Botones de Acción */
    .action-buttons {
        display: flex;
        gap: 12px;
        align-items: center;
        flex-wrap: wrap;
        padding-top: 6px;
    }

    .btn {
        padding: 11px 22px;
        border: none;
        border-radius: 10px;
        font-weight: 600;
        font-size: 0.92rem;
        cursor: pointer;
        color: #ffffff;
        transition: all 0.2s ease;
        display: inline-flex;
        align-items: center;
        justify-content: center;
    }

    .btn:hover {
        transform: translateY(-2px);
    }

    .btn-agregar {
        background: linear-gradient(135deg, #198754 0%, #157347 100%);
        box-shadow: 0 4px 10px rgba(25, 135, 84, 0.25);
    }

    .btn-agregar:hover {
        box-shadow: 0 6px 14px rgba(25, 135, 84, 0.35);
    }

    .btn-modificar {
        background: linear-gradient(135deg, #ffc107 0%, #ffca2c 100%);
        color: #0f172a;
        box-shadow: 0 4px 10px rgba(255, 193, 7, 0.25);
    }

    .btn-modificar:hover {
        box-shadow: 0 6px 14px rgba(255, 193, 7, 0.35);
    }

    .btn-borrar {
        background: linear-gradient(135deg, #dc3545 0%, #bb2d3b 100%);
        box-shadow: 0 4px 10px rgba(220, 53, 69, 0.25);
    }

    .btn-borrar:hover {
        box-shadow: 0 6px 14px rgba(220, 53, 69, 0.35);
    }

    /* Estilos para el GridView */
    .grid-view {
        width: 100%;
        border-collapse: separate;
        border-spacing: 0;
        margin-top: 10px;
        border: 1px solid #e2e8f0;
        border-radius: 10px;
        overflow: hidden;
        background-color: #ffffff;
    }

    .grid-view th {
        background: linear-gradient(180deg, #f8fafc 0%, #f1f5f9 100%);
        color: #0f172a;
        padding: 13px 14px;
        text-align: left;
        border-bottom: 2px solid #cbd5e1;
        font-weight: 700;
        font-size: 0.9rem;
    }

    .grid-view td {
        padding: 12px 14px;
        border-bottom: 1px solid #e2e8f0;
        color: #334155;
        font-size: 0.92rem;
    }

    .grid-view tr:last-child td {
        border-bottom: none;
    }

    .grid-view tr:hover td {
        background-color: #eff6ff;
        color: #0f172a;
    }
</style>
</head>
<body>
    <form id="formEquipos" runat="server">
        
        <!-- Barra de Navegación Completa (Mantiene Equipos activo) -->
        <nav class="navbar">
            <asp:HyperLink ID="lnkCerrarSesion" runat="server" NavigateUrl="Login.aspx" CssClass="btn-logout">
                ✕ Cerrar Sesión
            </asp:HyperLink>

            <span class="navbar-brand">Sistema Base</span>
            <asp:HyperLink ID="lnkInicio" runat="server" NavigateUrl="Menu.aspx" CssClass="nav-link">Inicio</asp:HyperLink>
            <asp:HyperLink ID="lnkUsuarios" runat="server" NavigateUrl="Usuarios.aspx" CssClass="nav-link">Usuarios</asp:HyperLink>
            <asp:HyperLink ID="lnkEquipos" runat="server" NavigateUrl="Equipos.aspx" CssClass="nav-link active">Equipos</asp:HyperLink>
            <asp:HyperLink ID="lnkTecnicos" runat="server" NavigateUrl="Tecnicos.aspx" CssClass="nav-link">Técnicos</asp:HyperLink>
            <asp:HyperLink ID="lnkReparaciones" runat="server" NavigateUrl="Reparaciones.aspx" CssClass="nav-link">Reparaciones</asp:HyperLink>
            <asp:HyperLink ID="lnkDetallesReparacion" runat="server" NavigateUrl="DetallesReparacion.aspx" CssClass="nav-link">Detalles Reparaciones</asp:HyperLink>
            <asp:HyperLink ID="lnkAsignaciones" runat="server" NavigateUrl="Asignaciones.aspx" CssClass="nav-link">Asignaciones</asp:HyperLink>
            <asp:HyperLink ID="lnkAyuda" runat="server" NavigateUrl="Ayuda.aspx" CssClass="nav-link">Ayuda</asp:HyperLink>
        </nav>

        <!-- Contenido Principal -->
        <div class="container">
            
            <!-- Sección del Formulario para Equipos -->
            <div class="card">
                <h2>Administración de Equipos</h2>
                
                <div class="form-grid">
                    <div class="form-group">
                        <asp:Label ID="lblIdEquipo" runat="server" Text="ID del Equipo:" AssociatedControlID="txtIdEquipo"></asp:Label>
                        <asp:TextBox ID="txtIdEquipo" runat="server" CssClass="form-control" placeholder="Ej. 001" TextMode="Number"></asp:TextBox>
                    </div>

                    <div class="form-group">
                        <asp:Label ID="lblTipoEquipo" runat="server" Text="Tipo de Equipo:" AssociatedControlID="txtTipoEquipo"></asp:Label>
                        <asp:TextBox ID="txtTipoEquipo" runat="server" CssClass="form-control" placeholder="Ej. Laptop, Desktop, Impresora"></asp:TextBox>
                    </div>

                    <div class="form-group">
                        <asp:Label ID="lblModeloEquipo" runat="server" Text="Modelo del Equipo:" AssociatedControlID="txtModeloEquipo"></asp:Label>
                        <asp:TextBox ID="txtModeloEquipo" runat="server" CssClass="form-control" placeholder="Ej. Dell Latitude 5420" ></asp:TextBox>
                    </div>

                    <div class="form-group">
                        <asp:Label ID="lblIdUsuario" runat="server" Text="ID del Usuario (Propietario):" AssociatedControlID="txtIdUsuario"></asp:Label>
                        <asp:TextBox ID="txtIdUsuario" runat="server" CssClass="form-control" placeholder="Ej. 001"></asp:TextBox>
                    </div>
                </div>

                <!-- Botones de Acción Requeridos -->
                <div class="action-buttons">
                    <asp:Button ID="btnAgregar" runat="server" Text="Agregar" CssClass="btn btn-agregar" OnClick="btnAgregar_Click" />
                    <asp:Button ID="btnModificar" runat="server" Text="Modificar" CssClass="btn btn-modificar" OnClick="btnModificar_Click" />
                    <asp:Button ID="btnBorrar" runat="server" Text="Borrar" CssClass="btn btn-borrar" OnClick="btnBorrar_Click" />
                    <asp:Label ID="lblError2" runat="server" ForeColor="Maroon" Text="..."></asp:Label>
                </div>
            </div>

            <!-- Sección de Visualización de Datos (GridView) -->
            <div class="card">
                <h2>Lista de Equipos Registrados</h2>
                
                <asp:GridView ID="gvEquipos" runat="server" CssClass="grid-view">
                </asp:GridView>

            </div>

        </div>

    </form>
</body>
</html>