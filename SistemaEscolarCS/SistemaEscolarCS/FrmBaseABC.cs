namespace SistemaEscolarCS
{
    public class FrmBaseABC : Form
    {
        protected readonly ApiService Api;
        protected readonly SocketClientService SocketSrv;
        protected readonly string UsuarioActual;

        protected Panel PnlCampos = new();
        protected DataGridView DgvDatos = new();
        protected Button BtnAgregar = new() { Text = "Agregar", Width = 105, Height = 32, Margin = new Padding(0, 0, 8, 0) };
        protected Button BtnActualizar = new() { Text = "Actualizar", Width = 105, Height = 32, Margin = new Padding(0, 0, 8, 0) };
        protected Button BtnEliminar = new() { Text = "Eliminar", Width = 105, Height = 32, Margin = new Padding(0, 0, 8, 0) };
        protected Button BtnLimpiar = new() { Text = "Limpiar", Width = 95, Height = 32, Margin = new Padding(0) };
        protected int IdSeleccionado = 0;

        public FrmBaseABC(ApiService api, SocketClientService socketSrv, string usuarioActual, string titulo)
        {
            Api = api;
            SocketSrv = socketSrv;
            UsuarioActual = usuarioActual;

            Text = titulo;
            Width = 760;
            Height = 540;
            MinimumSize = new Size(700, 460);
            StartPosition = FormStartPosition.CenterParent;
            BackColor = EstilosUI.FondoApp;
            Font = EstilosUI.FuenteNormal;

            var pnlHeader = new Panel
            {
                Dock = DockStyle.Top,
                Height = 52,
                BackColor = EstilosUI.FondoPanel,
                Padding = new Padding(20, 0, 20, 0)
            };
            pnlHeader.Paint += (_, e) =>
            {
                using var pen = new Pen(EstilosUI.BordeSuave);
                e.Graphics.DrawLine(pen, 0, pnlHeader.Height - 1, pnlHeader.Width, pnlHeader.Height - 1);
            };
            pnlHeader.Controls.Add(new Label
            {
                Text = titulo,
                Dock = DockStyle.Fill,
                TextAlign = ContentAlignment.MiddleLeft,
                Font = EstilosUI.FuenteTitulo,
                ForeColor = EstilosUI.AzulPrimario
            });

          
            PnlCampos.Dock = DockStyle.Top;
            PnlCampos.Height = 105;
            PnlCampos.BackColor = EstilosUI.FondoPanel;
            PnlCampos.Padding = new Padding(12);

       
            EstilosUI.EstiloBotonPrimario(BtnAgregar);
            EstilosUI.EstiloBotonSecundario(BtnActualizar);
            EstilosUI.EstiloBotonPeligro(BtnEliminar);
            EstilosUI.EstiloBotonSecundario(BtnLimpiar);

            var pnlBotones = new FlowLayoutPanel
            {
                Dock = DockStyle.Top,
                Height = 52,
                BackColor = EstilosUI.FondoApp,
                Padding = new Padding(20, 10, 20, 8)
            };
            pnlBotones.Controls.AddRange(new Control[] { BtnAgregar, BtnActualizar, BtnEliminar, BtnLimpiar });

          
            var pnlTabla = new Panel
            {
                Dock = DockStyle.Fill,
                Padding = new Padding(20, 0, 20, 20),
                BackColor = EstilosUI.FondoApp
            };

            var pnlBordeGrid = new Panel
            {
                Dock = DockStyle.Fill,
                Padding = new Padding(1),
                BackColor = EstilosUI.BordeSuave
            };

            DgvDatos.Dock = DockStyle.Fill;
            DgvDatos.ReadOnly = true;
            DgvDatos.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            DgvDatos.MultiSelect = false;
            DgvDatos.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            DgvDatos.AllowUserToAddRows = false;
            EstilosUI.EstiloGrid(DgvDatos);

            pnlBordeGrid.Controls.Add(DgvDatos);
            pnlTabla.Controls.Add(pnlBordeGrid);

            Controls.Add(pnlTabla);
            Controls.Add(pnlBotones);
            Controls.Add(PnlCampos);
            Controls.Add(pnlHeader);

            Load += async (_, _) =>
            {
                EstilosUI.AplicarACampos(PnlCampos);
                await CargarDatosAsync();
            };
            BtnAgregar.Click += async (_, _) => await GuardarAsync();
            BtnActualizar.Click += async (_, _) => await ActualizarAsync();
            BtnEliminar.Click += async (_, _) => await EliminarAsync();
            BtnLimpiar.Click += (_, _) => LimpiarCampos();
            DgvDatos.CellClick += (_, _) => AlSeleccionarFila();
        }

        protected virtual Task CargarDatosAsync() => Task.CompletedTask;
        protected virtual Task GuardarAsync() => Task.CompletedTask;
        protected virtual Task ActualizarAsync() => Task.CompletedTask;
        protected virtual Task EliminarAsync() => Task.CompletedTask;
        protected virtual void LimpiarCampos() { IdSeleccionado = 0; }
        protected virtual void AlSeleccionarFila() { }
    }
}