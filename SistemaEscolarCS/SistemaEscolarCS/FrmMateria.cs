namespace SistemaEscolarCS
{
    public class FrmMateria : FrmBaseABC
    {
        private readonly TextBox _txtNombre = new() { Left = 100, Top = 20, Width = 260 };
        private readonly NumericUpDown _numCreditos = new() { Left = 100, Top = 60, Width = 100, Minimum = 1, Maximum = 30, Value = 5 };

        public FrmMateria(ApiService api, SocketClientService socketSrv, string usuario)
            : base(api, socketSrv, usuario, "ABC de Materias")
        {
            PnlCampos.Controls.AddRange(new Control[]
            {
                new Label { Text = "Nombre:", Left = 20, Top = 23, AutoSize = true }, _txtNombre,
                new Label { Text = "Créditos:", Left = 20, Top = 63, AutoSize = true }, _numCreditos
            });
        }

        protected override async Task CargarDatosAsync()
        {
            DgvDatos.DataSource = await Api.ObtenerTodosAsync<Materia>("materias");
        }

        protected override async Task GuardarAsync()
        {
            var mat = new Materia { Nombre = _txtNombre.Text.Trim(), Creditos = (int)_numCreditos.Value };
            if (string.IsNullOrEmpty(mat.Nombre)) { MessageBox.Show("El nombre es obligatorio."); return; }

            var (ok, err) = await Api.CrearAsync("materias", mat);
            if (!ok) { MessageBox.Show(err, "Error"); return; }

            SocketSrv.EnviarEvento($"{UsuarioActual} creó la materia {mat.Nombre}");
            LimpiarCampos();
            await CargarDatosAsync();
        }

        protected override async Task ActualizarAsync()
        {
            if (IdSeleccionado == 0) return;
            var mat = new Materia { Id = IdSeleccionado, Nombre = _txtNombre.Text.Trim(), Creditos = (int)_numCreditos.Value };
            var (ok, err) = await Api.ActualizarAsync("materias", IdSeleccionado, mat);
            if (!ok) { MessageBox.Show(err, "Error"); return; }

            SocketSrv.EnviarEvento($"{UsuarioActual} actualizó la materia ID {IdSeleccionado}");
            LimpiarCampos();
            await CargarDatosAsync();
        }

        protected override async Task EliminarAsync()
        {
            if (IdSeleccionado == 0) return;
            var (ok, err) = await Api.EliminarAsync("materias", IdSeleccionado);
            if (!ok) { MessageBox.Show(err, "Error"); return; }

            SocketSrv.EnviarEvento($"{UsuarioActual} eliminó la materia ID {IdSeleccionado}");
            LimpiarCampos();
            await CargarDatosAsync();
        }

        protected override void AlSeleccionarFila()
        {
            if (DgvDatos.CurrentRow?.DataBoundItem is Materia m)
            {
                IdSeleccionado = m.Id;
                _txtNombre.Text = m.Nombre;
                _numCreditos.Value = Math.Clamp(m.Creditos, 1, 30);
            }
        }

        protected override void LimpiarCampos()
        {
            base.LimpiarCampos();
            _txtNombre.Clear(); _numCreditos.Value = 5;
        }
    }
}