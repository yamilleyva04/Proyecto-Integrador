namespace SistemaEscolarCS
{
    public class FrmPrincipal : Form
    {
        private readonly ApiService _api;
        private readonly SocketClientService _socketSrv = new();
        private readonly string _usuario;

        private readonly ListBox _lstAvisos = new();
        private readonly TextBox _txtAviso = new();
        private readonly Button _btnEnviar = new() { Text = "Enviar", Width = 95, Height = 30 };

        public FrmPrincipal(ApiService api, string usuario, string rol)
        {
            _api = api;
            _usuario = usuario;

            Text = "Sistema Escolar Primaria";
            Width = 900;
            Height = 560;
            MinimumSize = new Size(760, 480);
            StartPosition = FormStartPosition.CenterScreen;
            BackColor = EstilosUI.FondoApp;
            Font = EstilosUI.FuenteNormal;

            var pnlSidebar = new Panel
            {
                Dock = DockStyle.Left,
                Width = 210,
                BackColor = EstilosUI.AzulPrimario
            };

            var pnlLogo = new Panel { Dock = DockStyle.Top, Height = 76, Padding = new Padding(18, 16, 12, 10) };
            pnlLogo.Controls.Add(new Label
            {
                Text = "Escuela Primaria",
                Dock = DockStyle.Top,
                Height = 26,
                Font = new Font("Segoe UI", 12f, FontStyle.Bold),
                ForeColor = Color.White
            });
            pnlLogo.Controls.Add(new Label
            {
                Text = "Control Escolar",
                Dock = DockStyle.Bottom,
                Height = 20,
                Font = EstilosUI.FuentePequena,
                ForeColor = Color.FromArgb(180, 198, 220)
            });

            var btnAlumnos = new Button { Text = "Alumnos" };
            var btnProfesores = new Button { Text = "Profesores" };
            var btnMaterias = new Button { Text = "Materias" };
            var btnAulas = new Button { Text = "Aulas" };
            var btnGrupos = new Button { Text = "Grupos" };

            foreach (var b in new[] { btnAlumnos, btnProfesores, btnMaterias, btnAulas, btnGrupos })
                EstilosUI.EstiloBotonMenu(b);

            btnAlumnos.Click += (_, _) => new FrmAlumno(_api, _socketSrv, _usuario).ShowDialog();
            btnProfesores.Click += (_, _) => new FrmProfesor(_api, _socketSrv, _usuario).ShowDialog();
            btnMaterias.Click += (_, _) => new FrmMateria(_api, _socketSrv, _usuario).ShowDialog();
            btnAulas.Click += (_, _) => new FrmAula(_api, _socketSrv, _usuario).ShowDialog();
            btnGrupos.Click += (_, _) => new FrmGrupo(_api, _socketSrv, _usuario).ShowDialog();

            var btnSalir = new Button
            {
                Text = "Cerrar sesión",
                Dock = DockStyle.Bottom,
                Height = 42,
                FlatStyle = FlatStyle.Flat,
                BackColor = Color.FromArgb(22, 44, 74),
                ForeColor = Color.FromArgb(215, 225, 238),
                Font = EstilosUI.FuenteNormal,
                TextAlign = ContentAlignment.MiddleLeft,
                Padding = new Padding(18, 0, 0, 0),
                Cursor = Cursors.Hand
            };
            btnSalir.FlatAppearance.BorderSize = 0;
            btnSalir.Click += (_, _) => Close();

       
            pnlSidebar.Controls.Add(btnGrupos);
            pnlSidebar.Controls.Add(btnAulas);
            pnlSidebar.Controls.Add(btnMaterias);
            pnlSidebar.Controls.Add(btnProfesores);
            pnlSidebar.Controls.Add(btnAlumnos);
            pnlSidebar.Controls.Add(pnlLogo);
            pnlSidebar.Controls.Add(btnSalir);

         
            var pnlMain = new Panel { Dock = DockStyle.Fill, BackColor = EstilosUI.FondoApp };

            var pnlTopBar = new Panel
            {
                Dock = DockStyle.Top,
                Height = 56,
                BackColor = EstilosUI.FondoPanel,
                Padding = new Padding(22, 0, 22, 0)
            };
            pnlTopBar.Paint += (_, e) =>
            {
                using var pen = new Pen(EstilosUI.BordeSuave);
                e.Graphics.DrawLine(pen, 0, pnlTopBar.Height - 1, pnlTopBar.Width, pnlTopBar.Height - 1);
            };
            pnlTopBar.Controls.Add(new Label
            {
                Text = "Panel Principal",
                Dock = DockStyle.Left,
                Width = 220,
                TextAlign = ContentAlignment.MiddleLeft,
                Font = EstilosUI.FuenteTitulo,
                ForeColor = EstilosUI.TextoOscuro
            });
            pnlTopBar.Controls.Add(new Label
            {
                Text = $"Usuario: {usuario}  |  Rol: {rol}",
                Dock = DockStyle.Right,
                Width = 280,
                TextAlign = ContentAlignment.MiddleRight,
                Font = EstilosUI.FuenteNormal,
                ForeColor = EstilosUI.TextoSecundario
            });

           
            var pnlContenido = new Panel { Dock = DockStyle.Fill, Padding = new Padding(22) };
            var pnlBorde = new Panel { Dock = DockStyle.Fill, Padding = new Padding(1), BackColor = EstilosUI.BordeSuave };
            var pnlCard = new Panel { Dock = DockStyle.Fill, BackColor = EstilosUI.FondoPanel, Padding = new Padding(16) };

            var lblBitacora = new Label
            {
                Text = "Bitácora y avisos en tiempo real",
                Dock = DockStyle.Top,
                Height = 28,
                Font = EstilosUI.FuenteSubtitulo,
                ForeColor = EstilosUI.AzulPrimario
            };

            _lstAvisos.Dock = DockStyle.Fill;
            _lstAvisos.BorderStyle = BorderStyle.FixedSingle;
            _lstAvisos.Font = new Font("Segoe UI", 9.5f);
            _lstAvisos.ForeColor = EstilosUI.TextoOscuro;
            _lstAvisos.BackColor = Color.FromArgb(252, 253, 254);
            _lstAvisos.IntegralHeight = false;

          
            var pnlEnvio = new Panel { Dock = DockStyle.Bottom, Height = 44, Padding = new Padding(0, 12, 0, 0) };
            _txtAviso.Dock = DockStyle.Fill;
            _txtAviso.Font = new Font("Segoe UI", 9.5f);
            _txtAviso.BorderStyle = BorderStyle.FixedSingle;
            _txtAviso.PlaceholderText = "Escribe un aviso para los usuarios conectados...";

            var pnlBtnWrap = new Panel { Dock = DockStyle.Right, Width = 105, Padding = new Padding(10, 0, 0, 0) };
            EstilosUI.EstiloBotonPrimario(_btnEnviar);
            _btnEnviar.Dock = DockStyle.Fill;
            pnlBtnWrap.Controls.Add(_btnEnviar);

            pnlEnvio.Controls.Add(_txtAviso);
            pnlEnvio.Controls.Add(pnlBtnWrap);

            pnlCard.Controls.Add(_lstAvisos);
            pnlCard.Controls.Add(pnlEnvio);
            pnlCard.Controls.Add(lblBitacora);
            pnlBorde.Controls.Add(pnlCard);
            pnlContenido.Controls.Add(pnlBorde);

            pnlMain.Controls.Add(pnlContenido);
            pnlMain.Controls.Add(pnlTopBar);

            Controls.Add(pnlMain);
            Controls.Add(pnlSidebar);

            AcceptButton = _btnEnviar;
            _btnEnviar.Click += (_, _) =>
            {
                if (!string.IsNullOrWhiteSpace(_txtAviso.Text))
                {
                    _socketSrv.EnviarEvento($"{_usuario}: {_txtAviso.Text.Trim()}");
                    _txtAviso.Clear();
                    _txtAviso.Focus();
                }
            };

            _socketSrv.MensajeRecibido += OnMensajeSocket;
            Load += (_, _) =>
            {
                try
                {
                    _socketSrv.Conectar();
                    _socketSrv.EnviarEvento($"{_usuario} inició sesión en el sistema.");
                }
                catch (Exception ex)
                {
                    _lstAvisos.Items.Add($"[Error Socket] No se pudo conectar: {ex.Message}");
                }
            };
            FormClosing += (_, _) => _socketSrv.Desconectar();
        }

        private void OnMensajeSocket(string msg)
        {
            if (InvokeRequired)
            {
                Invoke(new Action<string>(OnMensajeSocket), msg);
                return;
            }
            _lstAvisos.Items.Add(msg);
            _lstAvisos.TopIndex = _lstAvisos.Items.Count - 1;
        }
    }
}