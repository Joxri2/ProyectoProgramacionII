<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="Login.aspx.cs" Inherits="ProyectoProgramacionII.Capa_De_Presentacion.Login" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
<meta http-equiv="Content-Type" content="text/html; charset=utf-8"/>
<title>Login</title>
    <style>
        * {
            box-sizing: border-box;
        }

        body {
            margin: 0;
            padding: 20px;
            font-family: 'Segoe UI', Tahoma, Geneva, Verdana, sans-serif;
            background: linear-gradient(135deg, #e2e8f0 0%, #eef2f7 50%, #dbeafe 100%);
            color: #1e293b;
            display: flex;
            align-items: center;
            justify-content: center;
            min-height: 100vh;
        }

        form {
            width: 100%;
            display: flex;
            align-items: center;
            justify-content: center;
        }

        .login-box {
            background: linear-gradient(180deg, #ffffff 0%, #f8fafc 100%);
            width: 100%;
            max-width: 400px;
            padding: 38px 34px;
            border-radius: 18px;
            box-shadow: 0 14px 34px rgba(15, 23, 42, 0.1), 0 2px 8px rgba(13, 110, 253, 0.08);
            border: 1px solid #e2e8f0;
            border-top: 6px solid #0d6efd;
        }

        .login-box h1 {
            margin: 0 0 6px 0;
            font-size: 1.75rem;
            font-weight: 800;
            color: #0f172a;
            text-align: center;
            letter-spacing: -0.4px;
        }

        .login-box p {
            margin: 0 0 26px 0;
            color: #64748b;
            text-align: center;
            font-size: 0.95rem;
        }

        .form-group {
            display: flex;
            flex-direction: column;
            margin-bottom: 18px;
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

        .btn {
            width: 100%;
            padding: 12px 20px;
            margin-top: 6px;
            border: none;
            border-radius: 10px;
            font-weight: 700;
            font-size: 1rem;
            cursor: pointer;
            color: #ffffff;
            background: linear-gradient(135deg, #0d6efd 0%, #0284c7 100%);
            box-shadow: 0 4px 12px rgba(13, 110, 253, 0.28);
            transition: all 0.2s ease;
        }

        .btn:hover {
            background: linear-gradient(135deg, #0b5ed7 0%, #0369a1 100%);
            transform: translateY(-2px);
            box-shadow: 0 8px 18px rgba(13, 110, 253, 0.38);
        }

        .msg {
            display: block;
            text-align: center;
            margin-top: 16px;
            font-size: 0.9rem;
            font-weight: 600;
            min-height: 20px;
        }
    </style>
</head>
<body>
    <form id="form1" runat="server">
        <div class="login-box">
            <h1>Sistema Base</h1>
            <p>Inicie sesión para continuar</p>

            <div class="form-group">
                <asp:Label ID="lblUsuario" runat="server" Text="Usuario:" AssociatedControlID="txtUsuario"></asp:Label>
                <asp:TextBox ID="txtUsuario" runat="server" CssClass="form-control" placeholder="Nombre de usuario"></asp:TextBox>
            </div>

            <div class="form-group">
                <asp:Label ID="lblClave" runat="server" Text="Contraseña:" AssociatedControlID="txtClave"></asp:Label>
                <asp:TextBox ID="txtClave" runat="server" CssClass="form-control" TextMode="Password" placeholder="Contraseña"></asp:TextBox>
            </div>

            <asp:Button ID="btnIngresar" runat="server" Text="Ingresar" CssClass="btn" OnClick="btnIngresar_Click" />
            <asp:Label ID="lblError" runat="server" CssClass="msg" ForeColor="Maroon"></asp:Label>
        </div>
    </form>
</body>
</html>