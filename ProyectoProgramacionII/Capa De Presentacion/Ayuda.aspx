<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="Ayuda.aspx.cs" Inherits="ProyectoProgramacionII.Capa_De_Presentacion.Ayuda" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
<meta http-equiv="Content-Type" content="text/html; charset=utf-8"/>
<title>Guía de Ayuda</title>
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
            max-width: 1120px;
            margin: 36px auto;
            padding: 0 20px;
        }

        /* Encabezado Principal de Ayuda */
        .help-header {
            background: linear-gradient(135deg, #0b5ed7 0%, #0d6efd 55%, #0284c7 100%);
            color: #ffffff;
            padding: 34px 36px;
            border-radius: 18px;
            box-shadow: 0 10px 26px rgba(13, 110, 253, 0.22);
            margin-bottom: 26px;
        }

        .help-badge {
            display: inline-block;
            background-color: rgba(255, 255, 255, 0.18);
            border: 1px solid rgba(255, 255, 255, 0.3);
            padding: 5px 14px;
            border-radius: 999px;
            font-size: 0.82rem;
            font-weight: 600;
            letter-spacing: 0.4px;
            margin-bottom: 12px;
        }

        .help-header h1 {
            margin: 0 0 10px 0;
            font-size: 2rem;
            font-weight: 800;
            letter-spacing: -0.4px;
        }

        .help-header p {
            margin: 0;
            font-size: 1.02rem;
            color: rgba(255, 255, 255, 0.92);
            max-width: 780px;
            line-height: 1.6;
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
        }

        .card h2 {
            margin-top: 0;
            margin-bottom: 18px;
            color: #0f172a;
            font-size: 1.45rem;
            font-weight: 700;
            letter-spacing: -0.3px;
            border-bottom: 2px solid #e2e8f0;
            padding-bottom: 12px;
        }

        /* Cuadro de aviso importante */
        .alert-box {
            background: linear-gradient(135deg, #fffbeb 0%, #fef3c7 100%);
            border: 1px solid #fde68a;
            border-left: 5px solid #f59e0b;
            padding: 16px 20px;
            margin: 18px 0 26px 0;
            border-radius: 12px;
            color: #78350f;
            line-height: 1.55;
        }

        .alert-box strong {
            color: #92400e;
        }

        /* Flujo Recomendado de Registro */
        .flow-strip {
            display: flex;
            align-items: center;
            flex-wrap: wrap;
            gap: 10px;
            background-color: #f1f5f9;
            border: 1px solid #cbd5e1;
            padding: 16px 18px;
            border-radius: 12px;
            margin-bottom: 26px;
        }

        .flow-title {
            width: 100%;
            font-size: 0.85rem;
            font-weight: 700;
            text-transform: uppercase;
            letter-spacing: 0.5px;
            color: #475569;
            margin-bottom: 4px;
        }

        .flow-step {
            background-color: #ffffff;
            border: 1px solid #cbd5e1;
            color: #0f172a;
            padding: 8px 14px;
            border-radius: 999px;
            font-size: 0.88rem;
            font-weight: 600;
            box-shadow: 0 2px 5px rgba(15, 23, 42, 0.04);
        }

        .flow-step span {
            display: inline-block;
            background-color: #0d6efd;
            color: #ffffff;
            width: 20px;
            height: 20px;
            line-height: 20px;
            text-align: center;
            border-radius: 50%;
            font-size: 0.78rem;
            margin-right: 6px;
        }

        .flow-arrow {
            color: #0d6efd;
            font-weight: 800;
            font-size: 1.1rem;
        }

        /* Cuadrícula de Módulos */
        .modules-grid {
            display: grid;
            grid-template-columns: repeat(auto-fit, minmax(310px, 1fr));
            gap: 20px;
            margin-top: 10px;
        }

        .module-box {
            background-color: #ffffff;
            border: 1px solid #e2e8f0;
            border-radius: 14px;
            padding: 22px;
            box-shadow: 0 4px 12px rgba(15, 23, 42, 0.04);
            transition: transform 0.2s ease, box-shadow 0.2s ease, border-color 0.2s ease;
            display: flex;
            flex-direction: column;
            justify-content: space-between;
        }

        .module-box:hover {
            transform: translateY(-4px);
            box-shadow: 0 10px 22px rgba(13, 110, 253, 0.1);
            border-color: #bfdbfe;
        }

        .module-box h3 {
            margin: 0 0 8px 0;
            color: #0d6efd;
            font-size: 1.18rem;
            font-weight: 700;
            display: flex;
            align-items: center;
            gap: 8px;
        }

        .module-num {
            background-color: #e0f2fe;
            color: #0369a1;
            font-size: 0.85rem;
            font-weight: 800;
            padding: 3px 9px;
            border-radius: 8px;
        }

        .module-box p {
            margin: 0 0 12px 0;
            font-size: 0.93rem;
            color: #475569;
            line-height: 1.55;
        }

        .module-box ul {
            margin: 0;
            padding-left: 18px;
        }

        .module-box li {
            font-size: 0.9rem;
            color: #334155;
            line-height: 1.55;
            margin-bottom: 6px;
        }

        .rule-tag {
            display: inline-block;
            margin-top: 10px;
            font-size: 0.8rem;
            font-weight: 600;
            color: #0369a1;
            background-color: #f0f9ff;
            border: 1px solid #bae6fd;
            padding: 4px 10px;
            border-radius: 6px;
        }

        /* Sección de Buenas Prácticas y Solución Rápida */
        .tips-grid {
            display: grid;
            grid-template-columns: repeat(auto-fit, minmax(280px, 1fr));
            gap: 18px;
            margin-top: 14px;
        }

        .tip-item {
            background-color: #f8fafc;
            border: 1px solid #e2e8f0;
            border-left: 4px solid #0284c7;
            border-radius: 12px;
            padding: 18px 20px;
        }

        .tip-item h4 {
            margin: 0 0 8px 0;
            color: #0f172a;
            font-size: 1.02rem;
            font-weight: 700;
        }

        .tip-item p {
            margin: 0;
            font-size: 0.9rem;
            color: #475569;
            line-height: 1.55;
        }

        .action-pill {
            display: inline-block;
            padding: 2px 8px;
            border-radius: 6px;
            font-size: 0.8rem;
            font-weight: 700;
        }

        .pill-add { background-color: #dcfce7; color: #166534; }
        .pill-mod { background-color: #fef9c3; color: #854d0e; }
        .pill-del { background-color: #fee2e2; color: #991b1b; }
    </style>
</head>
<body>
    <form id="formAyuda" runat="server">
        
        <!-- Barra de Navegación Completa (Incluye Ayuda y la mantiene activa) -->
        <nav class="navbar">
            <asp:HyperLink ID="lnkCerrarSesion" runat="server" NavigateUrl="Login.aspx" CssClass="btn-logout">
                ✕ Cerrar Sesión
            </asp:HyperLink>

            <span class="navbar-brand">Sistema Base</span>
            <asp:HyperLink ID="lnkInicio" runat="server" NavigateUrl="Menu.aspx" CssClass="nav-link">Inicio</asp:HyperLink>
            <asp:HyperLink ID="lnkUsuarios" runat="server" NavigateUrl="Usuarios.aspx" CssClass="nav-link">Usuarios</asp:HyperLink>
            <asp:HyperLink ID="lnkEquipos" runat="server" NavigateUrl="Equipos.aspx" CssClass="nav-link">Equipos</asp:HyperLink>
            <asp:HyperLink ID="lnkTecnicos" runat="server" NavigateUrl="Tecnicos.aspx" CssClass="nav-link">Técnicos</asp:HyperLink>
            <asp:HyperLink ID="lnkReparaciones" runat="server" NavigateUrl="Reparaciones.aspx" CssClass="nav-link">Reparaciones</asp:HyperLink>
            <asp:HyperLink ID="lnkDetallesReparacion" runat="server" NavigateUrl="DetallesReparacion.aspx" CssClass="nav-link">Detalles Reparaciones</asp:HyperLink>
            <asp:HyperLink ID="lnkAsignaciones" runat="server" NavigateUrl="Asignaciones.aspx" CssClass="nav-link">Asignaciones</asp:HyperLink>
            <asp:HyperLink ID="lnkAyuda" runat="server" NavigateUrl="Ayuda.aspx" CssClass="nav-link active">Ayuda</asp:HyperLink>
        </nav>

        <!-- Contenido Principal de Guía -->
        <div class="container">

            <!-- Cabecera Destacada -->
            <div class="help-header">
                <div class="help-badge">CENTRO DE SOPORTE Y DOCUMENTACIÓN</div>
                <h1>Guía de Uso del Sistema</h1>
                <p>Bienvenido al manual de ayuda del sistema de administración. Aquí se detalla el funcionamiento, el orden recomendado y las consideraciones clave para el uso correcto de cada módulo y sus restricciones por llaves foráneas.</p>
            </div>
            
            <div class="card">
                <h2>Módulos y Reglas de Integridad</h2>

                <div class="alert-box">
                    <strong>Nota Importante de Dependencias:</strong> Para registrar elementos que dependen de otras tablas (como Equipos, Reparaciones, Detalles o Asignaciones), es obligatorio que el ID principal relacionado ya exista previamente en la base de datos.
                </div>

                <!-- Orden Recomendado -->
                <div class="flow-strip">
                    <div class="flow-title">Orden Recomendado de Registro</div>
                    <div class="flow-step"><span>1</span>Usuarios</div>
                    <div class="flow-arrow">→</div>
                    <div class="flow-step"><span>2</span>Equipos</div>
                    <div class="flow-arrow">→</div>
                    <div class="flow-step"><span>3</span>Técnicos</div>
                    <div class="flow-arrow">→</div>
                    <div class="flow-step"><span>4</span>Reparaciones</div>
                    <div class="flow-arrow">→</div>
                    <div class="flow-step"><span>5</span>Detalles / Asignaciones</div>
                </div>

                <!-- Tarjetas de los 6 Módulos -->
                <div class="modules-grid">

                    <div class="module-box">
                        <div>
                            <h3><span class="module-num">01</span> Usuarios</h3>
                            <p>Permite registrar a los clientes o dueños de los equipos.</p>
                            <ul>
                                <li><strong>Funcionamiento:</strong> Ingrese un ID numérico único, nombre, correo y teléfono. Puede agregar, modificar o eliminar registros.</li>
                            </ul>
                        </div>
                        <div>
                            <span class="rule-tag">Base principal de clientes</span>
                        </div>
                    </div>

                    <div class="module-box">
                        <div>
                            <h3><span class="module-num">02</span> Equipos</h3>
                            <p>Administra los dispositivos que ingresan para revisión.</p>
                            <ul>
                                <li><strong>Regla:</strong> Para agregar un equipo es necesario tener un <strong>ID de usuario activo</strong> registrado previamente, de lo contrario la base de datos rechazará la inserción.</li>
                            </ul>
                        </div>
                        <div>
                            <span class="rule-tag">Requiere: ID de Usuario existente</span>
                        </div>
                    </div>

                    <div class="module-box">
                        <div>
                            <h3><span class="module-num">03</span> Técnicos</h3>
                            <p>Control del personal experto encargado de dar soporte.</p>
                            <ul>
                                <li><strong>Funcionamiento:</strong> Requiere el ID del técnico, su nombre y la especialidad correspondiente.</li>
                            </ul>
                        </div>
                        <div>
                            <span class="rule-tag">Catálogo de soporte técnico</span>
                        </div>
                    </div>

                    <div class="module-box">
                        <div>
                            <h3><span class="module-num">04</span> Reparaciones</h3>
                            <p>Gestiona las solicitudes de servicio vinculadas a los equipos.</p>
                            <ul>
                                <li><strong>Regla:</strong> Requiere obligatoriamente un <strong>ID de equipo</strong> válido que ya esté registrado en la sección de Equipos.</li>
                            </ul>
                        </div>
                        <div>
                            <span class="rule-tag">Requiere: ID de Equipo existente</span>
                        </div>
                    </div>

                    <div class="module-box">
                        <div>
                            <h3><span class="module-num">05</span> Detalles Reparaciones</h3>
                            <p>Desglose de las acciones realizadas durante una orden de trabajo.</p>
                            <ul>
                                <li><strong>Regla:</strong> Requiere un <strong>Reparación ID</strong> existente para poder asociar la descripción, fecha de inicio y fecha final del proceso.</li>
                            </ul>
                        </div>
                        <div>
                            <span class="rule-tag">Requiere: Reparación ID existente</span>
                        </div>
                    </div>

                    <div class="module-box">
                        <div>
                            <h3><span class="module-num">06</span> Asignaciones</h3>
                            <p>Vincula qué técnico se hace cargo de cuál reparación.</p>
                            <ul>
                                <li><strong>Regla:</strong> Requiere tanto un <strong>Reparación ID</strong> válido como un <strong>Técnico ID</strong> existente en el sistema.</li>
                            </ul>
                        </div>
                        <div>
                            <span class="rule-tag">Requiere: Reparación ID + Técnico ID</span>
                        </div>
                    </div>

                </div>
            </div>

            <!-- Tarjeta de Operaciones CRUD y Resolución de Errores -->
            <div class="card">
                <h2>Operaciones y Solución de Problemas Comunes</h2>
                <div class="tips-grid">
                    <div class="tip-item">
                        <h4>Uso de Botones de Acción</h4>
                        <p>
                            <span class="action-pill pill-add">Agregar</span> Inserta un nuevo registro con un ID único.<br />
                            <span class="action-pill pill-mod">Modificar</span> Actualiza los datos del registro indicado.<br />
                            <span class="action-pill pill-del">Borrar</span> Elimina el registro según su ID.
                        </p>
                    </div>
                    <div class="tip-item">
                        <h4>Error por Llave Foránea (FK)</h4>
                        <p>Si el sistema muestra un error al guardar o borrar, verifica que el ID padre exista (al agregar) o que el registro no esté siendo usado en otra tabla (al borrar).</p>
                    </div>
                    <div class="tip-item">
                        <h4>Validación de IDs y Fechas</h4>
                        <p>Asegúrate de ingresar IDs numéricos válidos y fechas coherentes (por ejemplo, que la fecha final no sea anterior a la fecha de inicio en los detalles).</p>
                    </div>
                </div>
            </div>

        </div>

    </form>
</body>
</html>