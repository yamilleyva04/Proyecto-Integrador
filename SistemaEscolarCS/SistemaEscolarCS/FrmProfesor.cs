namespace SistemaEscolarCS
{
    public class FrmProfesor : FrmBaseABC
    {
        private readonly TextBox _txtNombre = new() { Left = 115, Top = 15, Width = 180 };
        private readonly TextBox _txtApellido = new() { Left = 405, Top = 15, Width = 180 };
        private readonly TextBox _txtNumEmp = new() { Left = 115, Top = 55, Width = 180 };
        private readonly TextBox _txtEspecialidad = new() { Left = 405, Top = 55, Width = 180 };

        public FrmProfesor(ApiService api, SocketClientService socketSrv, string usuario)
            : base(api, socketSrv, usuario, "ABC de Profesores")
        {
            PnlCampos.Controls.AddRange(new Control[]
            {
                new Label { Text = "Nombre:", Left = 20, Top = 18, AutoSize = true }, _txtNombre,
                new Label { Text = "Apellido:", Left = 315, Top = 18, AutoSize = true }, _txtApellido,
                new Label { Text = "Núm. Empleado:", Left = 20, Top = 58, AutoSize = true }, _txtNumEmp,
                new Label { Text = "Especialidad:", Left = 315, Top = 58, AutoSize = true }, _txtEspecialidad
            });
        }

        protected override async Task CargarDatosAsync()
        {
            DgvDatos.DataSource = await Api.ObtenerTodosAsync<Profesor>("profesores");
        }

        private Profesor LeerFormulario() => new()
        {
            Id = IdSeleccionado,
            Nombre = _txtNombre.Text.Trim(),
            Apellido = _txtApellido.Text.Trim(),
            NumEmpleado = _txtNumEmp.Text.Trim(),
            Especialidad = string.IsNullOrWhiteSpace(_txtEspecialidad.Text) ? null : _txtEspecialidad.Text.Trim()
        };

        protected override async Task GuardarAsync()
        {
            var prof = LeerFormulario();
            if (string.IsNullOrEmpty(prof.Nombre) || string.IsNullOrEmpty(prof.Apellido) || string.IsNullOrEmpty(prof.NumEmpleado))
            {
                MessageBox.Show("Nombre, Apellido y Núm. Empleado son obligatorios.");
                return;
            }
            var (ok, err) = await Api.CrearAsync("profesores", prof);
            if (!ok) { MessageBox.Show(err, "Error"); return; }

            SocketSrv.EnviarEvento($"{UsuarioActual} registró a {prof.Descripcion()}");
            LimpiarCampos();
            await CargarDatosAsync();
        }

        protected override async Task ActualizarAsync()
        {
            if (IdSeleccionado == 0) return;
            var prof = LeerFormulario();
            var (ok, err) = await Api.ActualizarAsync("profesores", IdSeleccionado, prof);
            if (!ok) { MessageBox.Show(err, "Error"); return; }

            SocketSrv.EnviarEvento($"{UsuarioActual} actualizó al profesor ID {IdSeleccionado}");
            LimpiarCampos();
            await CargarDatosAsync();
        }

        protected override async Task EliminarAsync()
        {
            if (IdSeleccionado == 0) return;
            var (ok, err) = await Api.EliminarAsync("profesores", IdSeleccionado);
            if (!ok) { MessageBox.Show(err, "Error"); return; }

            SocketSrv.EnviarEvento($"{UsuarioActual} eliminó al profesor ID {IdSeleccionado}");
            LimpiarCampos();
            await CargarDatosAsync();
        }

        protected override void AlSeleccionarFila()
        {
            if (DgvDatos.CurrentRow?.DataBoundItem is Profesor p)
            {
                IdSeleccionado = p.Id;
                _txtNombre.Text = p.Nombre;
                _txtApellido.Text = p.Apellido;
                _txtNumEmp.Text = p.NumEmpleado;
                _txtEspecialidad.Text = p.Especialidad ?? "";
            }
        }

        protected override void LimpiarCampos()
        {
            base.LimpiarCampos();
            _txtNombre.Clear(); _txtApellido.Clear(); _txtNumEmp.Clear(); _txtEspecialidad.Clear();
        }
    }
}