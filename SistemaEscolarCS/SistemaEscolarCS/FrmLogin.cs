namespace SistemaEscolarCS
{
    public class FrmLogin : Form
    {
        private readonly ApiService _api = new();
        private readonly TextBox _txtUser = new() { Left = 35, Top = 112, Width = 270, Text = "admin", BorderStyle = BorderStyle.FixedSingle };
        private readonly TextBox _txtPass = new() { Left = 35, Top = 172, Width = 270, PasswordChar = '•', Text = "1234", BorderStyle = BorderStyle.FixedSingle };
        private readonly Button _btnEntrar = new() { Text = "Iniciar sesión", Left = 35, Top = 222, Width = 270, Height = 36 };

        public FrmLogin()
        {
            Text = "Acceso - Sistema Escolar";
            ClientSize = new Size(340, 290);
            StartPosition = FormStartPosition.CenterScreen;
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            BackColor = EstilosUI.FondoPanel;
            Font = EstilosUI.FuenteNormal;

         
            var barraSuperior = new Panel
            {
                Dock = DockStyle.Top,
                Height = 6,
                BackColor = EstilosUI.AzulPrimario
            };

            var lblTitulo = new Label
            {
                Text = "Escuela Primaria",
                Left = 35,
                Top = 28,
                AutoSize = true,
                Font = new Font("Segoe UI", 14f, FontStyle.Bold),
                ForeColor = EstilosUI.AzulPrimario
            };

            var lblSubtitulo = new Label
            {
                Text = "Inicia sesión para continuar",
                Left = 36,
                Top = 56,
                AutoSize = true,
                Font = EstilosUI.FuenteNormal,
                ForeColor = EstilosUI.TextoSecundario
            };

            var lblUser = new Label { Text = "Usuario", Left = 35, Top = 92, AutoSize = true, ForeColor = EstilosUI.TextoOscuro };
            var lblPass = new Label { Text = "Contraseña", Left = 35, Top = 152, AutoSize = true, ForeColor = EstilosUI.TextoOscuro };

            _txtUser.Font = new Font("Segoe UI", 10f);
            _txtPass.Font = new Font("Segoe UI", 10f);
            EstilosUI.EstiloBotonPrimario(_btnEntrar);

            Controls.AddRange(new Control[]
            {
                barraSuperior, lblTitulo, lblSubtitulo,
                lblUser, _txtUser, lblPass, _txtPass, _btnEntrar
            });

            AcceptButton = _btnEntrar; 
            _btnEntrar.Click += async (_, _) => await IniciarSesionAsync();
        }

        private async Task IniciarSesionAsync()
        {
            try
            {
                _btnEntrar.Enabled = false;
                _btnEntrar.Text = "Verificando...";
                var res = await _api.LoginAsync(_txtUser.Text.Trim(), _txtPass.Text.Trim());
                if (res != null && res.Ok)
                {
                    Hide();
                    using var principal = new FrmPrincipal(_api, res.Usuario, res.Rol);
                    principal.ShowDialog();
                    Close();
                }
                else
                {
                    MessageBox.Show(res?.Mensaje ?? "Credenciales inválidas", "Acceso denegado", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"No se pudo conectar al Web Service Python.\n{ex.Message}", "Error de conexión", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                _btnEntrar.Enabled = true;
                _btnEntrar.Text = "Iniciar sesión";
            }
        }
    }
}