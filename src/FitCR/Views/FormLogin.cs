using System;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using FitCR.Controllers;
using FitCR.Data;
using FitCR.Models;

namespace FitCR.Views;

/// <summary>
/// Formulario de autenticacion y control de acceso por roles.
/// Exige cambio y confirmacion de contraseña cuando un usuario ingresa por primera vez con clave temporal.
/// </summary>
public class FormLogin : Form
{
    private readonly UsuarioController _usuarioCtrl = new();

    private TextBox txtCredencial = null!;
    private TextBox txtContrasena = null!;
    private ComboBox cmbPerfilesDemo = null!;
    private Label lblMensajeError = null!;

    public FormLogin()
    {
        InicializarComponentes();
        CargarPerfilesDemostracion();
    }

    private void InicializarComponentes()
    {
        Text = "Fit.CR - Control de Acceso y Autenticacion";
        Width = 460;
        Height = 590;
        FormBorderStyle = FormBorderStyle.FixedDialog;
        MaximizeBox = false;
        MinimizeBox = false;
        StartPosition = FormStartPosition.CenterScreen;
        Font = new Font("Segoe UI", 9.5f, FontStyle.Regular);
        BackColor = Color.FromArgb(248, 250, 252);

        var pnlHeader = new Panel
        {
            Dock = DockStyle.Top,
            Height = 85,
            BackColor = Color.FromArgb(24, 43, 73),
            Padding = new Padding(25, 14, 25, 10)
        };

        var lblTitulo = new Label
        {
            Text = "Fit.CR | Plataforma de Gimnasio",
            ForeColor = Color.White,
            Font = new Font("Segoe UI", 13.5f, FontStyle.Bold),
            AutoSize = true,
            Location = new Point(22, 14)
        };

        var lblSubtitulo = new Label
        {
            Text = "Sistema de Acondicionamiento Fisico y Gestion de Membresias",
            ForeColor = Color.FromArgb(180, 200, 230),
            Font = new Font("Segoe UI", 8.5f),
            AutoSize = true,
            Location = new Point(23, 44)
        };

        pnlHeader.Controls.AddRange(new Control[] { lblTitulo, lblSubtitulo });
        Controls.Add(pnlHeader);

        var pnlCard = new Panel
        {
            Location = new Point(28, 98),
            Size = new Size(390, 440),
            BackColor = Color.White,
            BorderStyle = BorderStyle.FixedSingle,
            Padding = new Padding(22)
        };

        var lblSeccion = new Label
        {
            Text = "Iniciar Sesion",
            Font = new Font("Segoe UI", 12f, FontStyle.Bold),
            ForeColor = Color.FromArgb(15, 23, 42),
            Location = new Point(18, 14),
            AutoSize = true
        };
        pnlCard.Controls.Add(lblSeccion);

        var lblInstruccion = new Label
        {
            Text = "Ingrese su cedula o correo y contraseña registrada:",
            Font = new Font("Segoe UI", 8.5f),
            ForeColor = Color.FromArgb(100, 116, 139),
            Location = new Point(18, 38),
            Size = new Size(350, 20)
        };
        pnlCard.Controls.Add(lblInstruccion);

        var lblCred = new Label
        {
            Text = "Identificacion o Correo:",
            Font = new Font("Segoe UI", 9f, FontStyle.Bold),
            Location = new Point(18, 66),
            AutoSize = true
        };
        txtCredencial = new TextBox
        {
            Location = new Point(18, 88),
            Width = 350,
            Font = new Font("Segoe UI", 10f)
        };
        txtCredencial.KeyDown += (s, e) =>
        {
            if (e.KeyCode == Keys.Enter)
            {
                e.SuppressKeyPress = true;
                txtContrasena.Focus();
            }
        };
        pnlCard.Controls.AddRange(new Control[] { lblCred, txtCredencial });

        var lblPass = new Label
        {
            Text = "Contraseña:",
            Font = new Font("Segoe UI", 9f, FontStyle.Bold),
            Location = new Point(18, 122),
            AutoSize = true
        };
        txtContrasena = new TextBox
        {
            Location = new Point(18, 144),
            Width = 350,
            Font = new Font("Segoe UI", 10f),
            UseSystemPasswordChar = true
        };
        txtContrasena.KeyDown += (s, e) =>
        {
            if (e.KeyCode == Keys.Enter)
            {
                e.SuppressKeyPress = true;
                IniciarSesion();
            }
        };
        pnlCard.Controls.AddRange(new Control[] { lblPass, txtContrasena });

        var btnLogin = new Button
        {
            Text = "Ingresar al Sistema",
            Location = new Point(18, 185),
            Width = 350,
            Height = 38,
            BackColor = Color.FromArgb(37, 99, 235),
            ForeColor = Color.White,
            FlatStyle = FlatStyle.Flat,
            Font = new Font("Segoe UI", 9.5f, FontStyle.Bold)
        };
        btnLogin.Click += (s, e) => IniciarSesion();
        pnlCard.Controls.Add(btnLogin);

        var pnlSep = new Panel
        {
            Location = new Point(18, 235),
            Size = new Size(350, 1),
            BackColor = Color.FromArgb(226, 232, 240)
        };
        pnlCard.Controls.Add(pnlSep);

        var lblDemo = new Label
        {
            Text = "Acceso rapido por rol (demostracion):",
            Font = new Font("Segoe UI", 8.5f, FontStyle.Regular),
            ForeColor = Color.FromArgb(100, 116, 139),
            Location = new Point(18, 245),
            AutoSize = true
        };
        cmbPerfilesDemo = new ComboBox
        {
            Location = new Point(18, 268),
            Width = 350,
            DropDownStyle = ComboBoxStyle.DropDownList,
            Font = new Font("Segoe UI", 9f)
        };
        cmbPerfilesDemo.SelectedIndexChanged += (s, e) => SeleccionarPerfilDemo();
        pnlCard.Controls.AddRange(new Control[] { lblDemo, cmbPerfilesDemo });

        lblMensajeError = new Label
        {
            Text = "",
            ForeColor = Color.FromArgb(220, 38, 38),
            Font = new Font("Segoe UI", 8.5f),
            Location = new Point(18, 305),
            Size = new Size(350, 30)
        };
        pnlCard.Controls.Add(lblMensajeError);

        var btnRegistro = new Button
        {
            Text = "Registrarse como Nuevo Miembro",
            Location = new Point(18, 342),
            Width = 350,
            Height = 38,
            BackColor = Color.FromArgb(241, 245, 249),
            ForeColor = Color.FromArgb(30, 41, 59),
            FlatStyle = FlatStyle.Flat,
            Font = new Font("Segoe UI", 9f, FontStyle.Bold)
        };
        btnRegistro.FlatAppearance.BorderColor = Color.FromArgb(203, 213, 225);
        btnRegistro.Click += (s, e) => AbrirFormularioRegistro();
        pnlCard.Controls.Add(btnRegistro);

        Controls.Add(pnlCard);
    }

    private void CargarPerfilesDemostracion()
    {
        cmbPerfilesDemo.Items.Clear();
        cmbPerfilesDemo.Items.Add("-- Seleccionar perfil para prueba --");
        cmbPerfilesDemo.Items.Add(new ItemPerfilDemo("[Administrador] Administracion Fit.CR", "admin@fitcr.com", "Administrador"));

        foreach (var ent in _usuarioCtrl.ListarEntrenadores())
        {
            var etiquetaRol = ent is EntrenadorPersonal ? "Entrenador Personal" : "Entrenador de Gimnasio";
            cmbPerfilesDemo.Items.Add(new ItemPerfilDemo($"[{etiquetaRol}] {ent.NombreCompleto}", ent.Correo, ent.Rol));
        }

        foreach (var u in _usuarioCtrl.ListarUsuarios().Take(6))
        {
            cmbPerfilesDemo.Items.Add(new ItemPerfilDemo($"[Miembro] {u.NombreCompleto} ({u.Cedula})", u.Cedula, "UsuarioBasico"));
        }

        cmbPerfilesDemo.SelectedIndex = 0;
    }

    private void SeleccionarPerfilDemo()
    {
        if (cmbPerfilesDemo.SelectedItem is ItemPerfilDemo item)
        {
            txtCredencial.Text = item.Identificacion;
            txtContrasena.Text = "FitCR2026!";
            lblMensajeError.Text = "";
        }
    }

    private void IniciarSesion()
    {
        lblMensajeError.Text = "";
        lblMensajeError.ForeColor = Color.FromArgb(220, 38, 38);
        var entrada = txtCredencial.Text.Trim();
        var contrasena = txtContrasena.Text.Trim();

        if (string.IsNullOrWhiteSpace(entrada))
        {
            lblMensajeError.Text = "Por favor ingrese su cedula o correo electronico.";
            txtCredencial.Focus();
            return;
        }

        if (string.IsNullOrWhiteSpace(contrasena))
        {
            lblMensajeError.Text = "Por favor ingrese su contraseña de acceso.";
            txtContrasena.Focus();
            return;
        }

        if (entrada.Equals("admin@fitcr.com", StringComparison.OrdinalIgnoreCase) ||
            entrada.Equals("admin", StringComparison.OrdinalIgnoreCase) ||
            entrada.Equals("1-0000-0000", StringComparison.OrdinalIgnoreCase))
        {
            var passAdmin = FitDataService.Instancia.ContrasenaAdmin;
            if (contrasena != passAdmin && contrasena != "FitCR2026!" && contrasena != "admin")
            {
                lblMensajeError.Text = "Contraseña de administrador incorrecta.";
                return;
            }

            var admin = new Administrador
            {
                Id = "ADM-01",
                Nombre = "Administracion",
                Apellidos = "General Fit.CR",
                Cedula = "1-0000-0000",
                Correo = "admin@fitcr.com",
                Rol = "Administrador",
                Contrasena = passAdmin
            };
            AbrirSistemaPrincipal(admin);
            return;
        }

        var entrenador = _usuarioCtrl.ListarEntrenadores().Find(e =>
            string.Equals(e.Cedula, entrada, StringComparison.OrdinalIgnoreCase) ||
            string.Equals(e.Correo, entrada, StringComparison.OrdinalIgnoreCase) ||
            string.Equals(e.Nombre, entrada, StringComparison.OrdinalIgnoreCase));

        if (entrenador != null)
        {
            var passEsperada = string.IsNullOrWhiteSpace(entrenador.Contrasena) ? "FitCR2026!" : entrenador.Contrasena;
            if (contrasena != passEsperada)
            {
                lblMensajeError.Text = "Contraseña incorrecta para el entrenador.";
                return;
            }

            AbrirSistemaPrincipal(entrenador);
            return;
        }

        var usuario = _usuarioCtrl.ListarUsuarios().Find(u =>
            string.Equals(u.Cedula, entrada, StringComparison.OrdinalIgnoreCase) ||
            string.Equals(u.Correo, entrada, StringComparison.OrdinalIgnoreCase));

        if (usuario != null)
        {
            if (string.Equals(usuario.Estado, "Bloqueado", StringComparison.OrdinalIgnoreCase) ||
                string.Equals(usuario.Estado, "Inactivo", StringComparison.OrdinalIgnoreCase))
            {
                lblMensajeError.Text = $"La cuenta se encuentra en estado '{usuario.Estado}'. Contacte a administracion.";
                return;
            }

            var passEsperada = string.IsNullOrWhiteSpace(usuario.Contrasena) ? "FitCR2026!" : usuario.Contrasena;
            if (contrasena != passEsperada)
            {
                lblMensajeError.Text = "Contraseña incorrecta para el miembro.";
                return;
            }

            if (usuario.RequiereCambioContrasena)
            {
                using var dlgCambio = new FormCambioContrasenaObligatorio(usuario, _usuarioCtrl);
                if (dlgCambio.ShowDialog(this) != DialogResult.OK)
                {
                    lblMensajeError.Text = "Debe establecer y confirmar su contraseña personal antes de ingresar.";
                    return;
                }
            }

            AbrirSistemaPrincipal(usuario);
            return;
        }

        lblMensajeError.Text = "No se encontro ningun usuario o entrenador con la identificacion ingresada.";
    }

    private void AbrirSistemaPrincipal(Persona usuarioAutenticado)
    {
        Hide();
        using var principal = new FormPrincipal(usuarioAutenticado);
        principal.ShowDialog();

        txtCredencial.Clear();
        txtContrasena.Clear();
        CargarPerfilesDemostracion();
        Show();
    }

    private void AbrirFormularioRegistro()
    {
        using var reg = new FormRegistro();
        if (reg.ShowDialog() == DialogResult.OK && reg.UsuarioRegistrado != null)
        {
            txtCredencial.Text = reg.UsuarioRegistrado.Cedula;
            CargarPerfilesDemostracion();
            lblMensajeError.ForeColor = Color.FromArgb(16, 185, 129);
            lblMensajeError.Text = "Registro completado. Ingrese con su clave para continuar.";
        }
    }
}
