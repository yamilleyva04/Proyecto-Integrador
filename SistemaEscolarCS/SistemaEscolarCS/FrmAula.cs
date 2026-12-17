namespace SistemaEscolarCS
{
    public class FrmAula : FrmBaseABC
    {
        private readonly TextBox _txtEdificio = new() { Left = 100, Top = 20, Width = 240 };
        private readonly NumericUpDown _numCapacidad = new() { Left = 100, Top = 60, Width = 100, Minimum = 1, Maximum = 200, Value = 30 };

        public FrmAula(ApiService api, SocketClientService socketSrv, string usuario)
            : base(api, socketSrv, usuario, "ABC de Aulas")
        {
            PnlCampos.Controls.AddRange(new Control[]
            {
                new Label { Text = "Edificio:", Left = 20, Top = 23, AutoSize = true }, _txtEdificio,
                new Label { Text = "Capacidad:", Left = 20, Top = 63, AutoSize = true }, _numCapacidad
            });
        }

        protected override async Task CargarDatosAsync()
        {
            DgvDatos.DataSource = await Api.ObtenerTodosAsync<Aula>("aulas");
        }

        protected override async Task GuardarAsync()
        {
            var aula = new Aula { Edificio = _txtEdificio.Text.Trim(), Capacidad = (int)_numCapacidad.Value };
            if (string.IsNullOrEmpty(aula.Edificio)) { MessageBox.Show("El edificio es obligatorio."); return; }

            var (ok, err) = await Api.CrearAsync("aulas", aula);
            if (!ok) { MessageBox.Show(err, "Error"); return; }

            SocketSrv.EnviarEvento($"{UsuarioActual} registró aula en {aula.Edificio}");
            LimpiarCampos();
            await CargarDatosAsync();
        }

        protected override async Task ActualizarAsync()
        {
            if (IdSeleccionado == 0) return;
            var aula = new Aula { Id = IdSeleccionado, Edificio = _txtEdificio.Text.Trim(), Capacidad = (int)_numCapacidad.Value };
            var (ok, err) = await Api.ActualizarAsync("aulas", IdSeleccionado, aula);
            if (!ok) { MessageBox.Show(err, "Error"); return; }

            SocketSrv.EnviarEvento($"{UsuarioActual} actualizó el aula ID {IdSeleccionado}");
            LimpiarCampos();
            await CargarDatosAsync();
        }

        protected override async Task EliminarAsync()
        {
            if (IdSeleccionado == 0) return;
            var (ok, err) = await Api.EliminarAsync("aulas", IdSeleccionado);
            if (!ok) { MessageBox.Show(err, "Error"); return; }

            SocketSrv.EnviarEvento($"{UsuarioActual} eliminó el aula ID {IdSeleccionado}");
            LimpiarCampos();
            await CargarDatosAsync();
        }

        protected override void AlSeleccionarFila()
        {
            if (DgvDatos.CurrentRow?.DataBoundItem is Aula a)
            {
                IdSeleccionado = a.Id;
                _txtEdificio.Text = a.Edificio;
                _numCapacidad.Value = Math.Clamp(a.Capacidad, 1, 200);
            }
        }

        protected override void LimpiarCampos()
        {
            base.LimpiarCampos();
            _txtEdificio.Clear(); _numCapacidad.Value = 30;
        }
    }
}