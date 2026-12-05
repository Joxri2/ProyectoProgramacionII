<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="Menu.aspx.cs" Inherits="ProyectoProgramacionII.Capa_De_Presentacion.Menu" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
<meta http-equiv="Content-Type" content="text/html; charset=utf-8"/>
<title>Menu principal</title>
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

    /* Sección de Bienvenida (Hero) Integrada */
    .hero {
        background: linear-gradient(180deg, #ffffff 0%, #f8fafc 100%);
        padding: 36px 32px;
        border-radius: 16px;
        box-shadow: 0 8px 24px rgba(15, 23, 42, 0.06);
        border: 1px solid #e2e8f0;
        border-top: 5px solid #0d6efd;
        text-align: center;
        margin-bottom: 32px;
    }

    /* Label de Bienvenida Integrado al Diseño */
    .lbl-bienvenida {
        display: inline-flex;
        align-items: center;
        padding: 7px 18px;
        font-family: 'Segoe UI', Arial, sans-serif;
        font-size: 0.92rem;
        font-weight: 600;
        color: #0369a1;
        background: linear-gradient(135deg, #e0f2fe 0%, #bae6fd 100%);
        border: 1px solid #7dd3fc;
        border-radius: 999px;
        box-shadow: 0 2px 6px rgba(2, 132, 199, 0.12);
    }

    .lbl-bienvenida:empty {
        display: none;
    }

    .hero h1 {
        margin: 16px 0 10px 0;
        color: #0f172a;
        font-size: 2.1rem;
        font-weight: 800;
        letter-spacing: -0.5px;
    }

    .hero p {
        margin: 0;
        color: #64748b;
        font-size: 1.05rem;
    }

    /* Tarjetas de Accesos Directos (Rediseño Moderno) */
    .grid-cards {
        display: grid;
        grid-template-columns: repeat(auto-fit, minmax(300px, 1fr));
        gap: 24px;
    }

    .card {
        background: #ffffff;
        padding: 30px 28px;
        border-radius: 16px;
        box-shadow: 0 6px 18px rgba(15, 23, 42, 0.05);
        border: 1px solid #e2e8f0;
        transition: all 0.25s ease;
        text-align: center;
        display: flex;
        flex-direction: column;
        justify-content: space-between;
        position: relative;
        overflow: hidden;
    }

    .card::before {
        content: '';
        position: absolute;
        top: 0;
        left: 0;
        right: 0;
        height: 4px;
        background: linear-gradient(90deg, #0d6efd, #38bdf8);
        opacity: 0;
        transition: opacity 0.25s ease;
    }

    .card:hover {
        transform: translateY(-6px);
        box-shadow: 0 14px 28px rgba(13, 110, 253, 0.14);
        border-color: #bfdbfe;
    }

    .card:hover::before {
        opacity: 1;
    }

    .card h3 {
        margin: 0 0 10px 0;
        color: #0f172a;
        font-size: 1.3rem;
        font-weight: 700;
    }

    .card p {
        color: #64748b;
        font-size: 0.92rem;
        line-height: 1.5;
        margin: 0 0 24px 0;
    }

    /* Botones de Tarjeta Estilizados */
    .btn-card {
        display: inline-flex;
        align-items: center;
        justify-content: center;
        gap: 8px;
        background: linear-gradient(135deg, #0d6efd 0%, #0284c7 100%);
        color: #ffffff;
        padding: 12px 24px;
        border-radius: 10px;
        text-decoration: none;
        font-weight: 600;
        font-size: 0.95rem;
        transition: all 0.2s ease;
        box-shadow: 0 4px 12px rgba(13, 110, 253, 0.28);
    }

    .btn-card:hover {
        background: linear-gradient(135deg, #0b5ed7 0%, #0369a1 100%);
        transform: translateY(-2px);
        box-shadow: 0 8px 18px rgba(13, 110, 253, 0.38);
        color: #ffffff;
    }

    .btn-card::after {
        content: '→';
        font-size: 1rem;
        transition: transform 0.2s ease;
    }

    .btn-card:hover::after {
        transform: translateX(4px);
    }
</style>
</head>
<body>
    <form id="form1" runat="server">
        
        <!-- Menú de Navegación Completo -->
        <nav class="navbar">
            <!-- Botón Cerrar Sesión colocado al inicio (esquina superior izquierda) -->
            <asp:HyperLink ID="lnkCerrarSesion" runat="server" NavigateUrl="Login.aspx" CssClass="btn-logout">
                ✕ Cerrar Sesión
            </asp:HyperLink>

            <span class="navbar-brand">Sistema Base</span>
            <asp:HyperLink ID="lnkInicio" runat="server" NavigateUrl="Menu.aspx" CssClass="nav-link active">Inicio</asp:HyperLink>
            <asp:HyperLink ID="lnkUsuarios" runat="server" NavigateUrl="usuarios.aspx" CssClass="nav-link">Usuarios</asp:HyperLink>
            <asp:HyperLink ID="lnkEquipos" runat="server" NavigateUrl="Equipos.aspx" CssClass="nav-link">Equipos</asp:HyperLink>
            <asp:HyperLink ID="lnkTecnicos" runat="server" NavigateUrl="Tecnicos.aspx" CssClass="nav-link">Técnicos</asp:HyperLink>
            <asp:HyperLink ID="lnkReparaciones" runat="server" NavigateUrl="Reparaciones.aspx" CssClass="nav-link">Reparaciones</asp:HyperLink>
            <asp:HyperLink ID="lnkDetallesReparacion" runat="server" NavigateUrl="DetallesReparacion.aspx" CssClass="nav-link">Detalles Reparaciones</asp:HyperLink>
            <asp:HyperLink ID="lnkAsignaciones" runat="server" NavigateUrl="Asignaciones.aspx" CssClass="nav-link">Asignaciones</asp:HyperLink>
            <asp:HyperLink ID="lnkAyuda" runat="server" NavigateUrl="Ayuda.aspx" CssClass="nav-link">Ayuda</asp:HyperLink>
        </nav>

        <!-- Contenido Central -->
        <div class="container">
            
            <!-- Encabezado de Bienvenida Integrado -->
            <div class="hero">
                <asp:Label ID="lblBienvenida" runat="server" Text="" CssClass="lbl-bienvenida"></asp:Label>
                <h1>SISTEMA DE ADMINISTRACIÓN</h1>
                <p>Selecciona una opción del menú o de los accesos rápidos a continuación.</p>
            </div>

            <!-- Accesos Rápidos (Usuarios y Técnicos) -->
            <div class="grid-cards">
                
                <div class="card">
                    <div>
                        <h3>Gestión de Usuarios</h3>
                        <p>Modifica, registra o elimina usuarios</p>
                    </div>
                    <asp:HyperLink ID="btnIrUsuarios" runat="server" NavigateUrl="usuarios.aspx" CssClass="btn-card">Ir a Usuarios</asp:HyperLink>
                </div>

                <div class="card">
                    <div>
                        <h3>Gestión de Técnicos</h3>
                        <p>Modifica, registra o elimina técnicos</p>
                    </div>
                    <asp:HyperLink ID="btnIrTecnicos" runat="server" NavigateUrl="Tecnicos.aspx" CssClass="btn-card">Ir a Técnicos</asp:HyperLink>
                </div>

            </div>

        </div>

    </form>
</body>
</html>