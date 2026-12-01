using System;
using System.Drawing;
using System.Windows.Forms;
using FitCR.Controllers;
using FitCR.Models;

namespace FitCR.Views;

/// <summary>
/// Ventana modal obligatoria para establecer y confirmar contraseña en el primer ingreso o tras un reseteo.
/// </summary>
public class FormCambioContrasenaObligatorio : Form
{
    private readonly Persona _persona;
    private readonly UsuarioController _usuarioCtrl;

    private TextBox txtNueva = null!;
    private TextBox txtConfirmar = null!;
    private Label lblError = null!;

    public FormCambioContrasenaObligatorio(Persona persona, UsuarioController usuarioController)
    {
        _persona = persona;
        _usuarioCtrl = usuarioController;
        InicializarComponentes();
    }

    private void InicializarComponentes()
    {
        Text = "Fit.CR - Cambio Obligatorio de Contraseña";
        Width = 430;
        Height = 320;
        StartPosition = FormStartPosition.CenterParent;
        FormBorderStyle = FormBorderStyle.FixedDialog;
        MaximizeBox = false;
        MinimizeBox = false;
        BackColor = Color.White;
        Font = new Font("Segoe UI", 9.5f);

        var pnlHeader = new Panel
        {
            Dock = DockStyle.Top,
            Height = 65,
            BackColor = Color.FromArgb(24, 43, 73),
            Padding = new Padding(20, 12, 20, 10)
        };

        var lblTitulo = new Label
        {
            Text = "Establecer Contraseña Personal",
            ForeColor = Color.White,
            Font = new Font("Segoe UI", 12f, FontStyle.Bold),
            AutoSize = true
        };

        var lblSub = new Label
        {
            Text = $"Primer ingreso de {_persona.NombreCompleto}: defina y confirme su clave.",
            ForeColor = Color.FromArgb(180, 200, 230),
            Font = new Font("Segoe UI", 8.5f),
            Location = new Point(20, 36),
            AutoSize = true
        };

        pnlHeader.Controls.AddRange(new Control[] { lblTitulo, lblSub });
        Controls.Add(pnlHeader);

        var lbl1 = new Label { Text = "Nueva Contraseña (min. 6 caracteres):", Location = new Point(25, 82), AutoSize = true, Font = new Font("Segoe UI", 9f, FontStyle.Bold) };
        txtNueva = new TextBox { Location = new Point(25, 105), Width = 365, UseSystemPasswordChar = true };

        var lbl2 = new Label { Text = "Confirmar Contraseña:", Location = new Point(25, 140), AutoSize = true, Font = new Font("Segoe UI", 9f, FontStyle.Bold) };
        txtConfirmar = new TextBox { Location = new Point(25, 163), Width = 365, UseSystemPasswordChar = true };

        lblError = new Label
        {
            Text = string.Empty,
            ForeColor = Color.FromArgb(220, 38, 38),
            Font = new Font("Segoe UI", 8.5f),
            Location = new Point(25, 198),
            Size = new Size(365, 22)
        };

        var btnGuardar = new Button
        {
            Text = "Confirmar Contraseña y Entrar",
            Location = new Point(25, 226),
            Width = 235,
            Height = 38,
            BackColor = Color.FromArgb(37, 99, 235),
            ForeColor = Color.White,
            FlatStyle = FlatStyle.Flat,
            Font = new Font("Segoe UI", 9f, FontStyle.Bold)
        };
        btnGuardar.Click += (s, e) => Guardar();

        var btnCancelar = new Button
        {
            Text = "Cancelar",
            Location = new Point(270, 226),
            Width = 120,
            Height = 38,
            BackColor = Color.FromArgb(100, 116, 139),
            ForeColor = Color.White,
            FlatStyle = FlatStyle.Flat
        };
        btnCancelar.Click += (s, e) => { DialogResult = DialogResult.Cancel; Close(); };

        Controls.AddRange(new Control[] { lbl1, txtNueva, lbl2, txtConfirmar, lblError, btnGuardar, btnCancelar });
    }

    private void Guardar()
    {
        var (exito, mensaje) = _usuarioCtrl.CambiarContrasenaConConfirmacion(
            _persona,
            txtNueva.Text.Trim(),
            txtConfirmar.Text.Trim());

        if (!exito)
        {
            lblError.Text = mensaje;
            return;
        }

        MessageBox.Show(mensaje, "Seguridad Fit.CR", MessageBoxButtons.OK, MessageBoxIcon.Information);
        DialogResult = DialogResult.OK;
        Close();
    }
}
