namespace SistemaEscolarCS
{
    public class FrmGrupo : FrmBaseABC
    {
        private readonly TextBox _txtNombreGrupo = new() { Left = 115, Top = 15, Width = 180 };
        private readonly ComboBox _cboProfesor = new() { Left = 390, Top = 15, Width = 260, DropDownStyle = ComboBoxStyle.DropDownList };
        private readonly ComboBox _cboMateria = new() { Left = 115, Top = 55, Width = 180, DropDownStyle = ComboBoxStyle.DropDownList };
        private readonly ComboBox _cboAula = new() { Left = 390, Top = 55, Width = 260, DropDownStyle = ComboBoxStyle.DropDownList };

        public FrmGrupo(ApiService api, SocketClientService socketSrv, string usuario)
            : base(api, socketSrv, usuario, "ABC de Grupos")
        {
            PnlCampos.Controls.AddRange(new Control[]
            {
                new Label { Text = "Nombre:", Left = 20, Top = 18, AutoSize = true }, _txtNombreGrupo,
                new Label { Text = "Profesor:", Left = 320, Top = 18, AutoSize = true }, _cboProfesor,
                new Label { Text = "Materia:", Left = 20, Top = 58, AutoSize = true }, _cboMateria,
                new Label { Text = "Aula:", Left = 320, Top = 58, AutoSize = true }, _cboAula
            });
        }

        protected override async Task CargarDatosAsync()
        {
            var profes = await Api.ObtenerTodosAsync<Profesor>("profesores");
            _cboProfesor.Items.Clear();
            _cboProfesor.Items.Add("(Sin profesor)");
            foreach (var p in profes) _cboProfesor.Items.Add(p);
            _cboProfesor.SelectedIndex = 0;

            var materias = await Api.ObtenerTodosAsync<Materia>("materias");
            _cboMateria.Items.Clear();
            _cboMateria.Items.Add("(Sin materia)");
            foreach (var m in materias) _cboMateria.Items.Add(m);
            _cboMateria.SelectedIndex = 0;

            var aulas = await Api.ObtenerTodosAsync<Aula>("aulas");
            _cboAula.Items.Clear();
            _cboAula.Items.Add("(Sin aula)");
            foreach (var a in aulas) _cboAula.Items.Add(a);
            _cboAula.SelectedIndex = 0;

            DgvDatos.DataSource = await Api.ObtenerTodosAsync<Grupo>("grupos");
        }

        private Grupo LeerFormulario() => new()
        {
            Id = IdSeleccionado,
            NombreGrupo = _txtNombreGrupo.Text.Trim(),
            IdProfesor = _cboProfesor.SelectedItem is Profesor p ? p.Id : null,
            IdMateria = _cboMateria.SelectedItem is Materia m ? m.Id : null,
            IdAula = _cboAula.SelectedItem is Aula a ? a.Id : null
        };

        protected override async Task GuardarAsync()
        {
            var grupo = LeerFormulario();
            if (string.IsNullOrEmpty(grupo.NombreGrupo)) { MessageBox.Show("El nombre de grupo es obligatorio."); return; }

            var (ok, err) = await Api.CrearAsync("grupos", grupo);
            if (!ok) { MessageBox.Show(err, "Error"); return; }

            SocketSrv.EnviarEvento($"{UsuarioActual} creó el grupo {grupo.NombreGrupo}");
            LimpiarCampos();
            await CargarDatosAsync();
        }

        protected override async Task ActualizarAsync()
        {
            if (IdSeleccionado == 0) return;
            var grupo = LeerFormulario();
            var (ok, err) = await Api.ActualizarAsync("grupos", IdSeleccionado, grupo);
            if (!ok) { MessageBox.Show(err, "Error"); return; }

            SocketSrv.EnviarEvento($"{UsuarioActual} actualizó el grupo ID {IdSeleccionado}");
            LimpiarCampos();
            await CargarDatosAsync();
        }

        protected override async Task EliminarAsync()
        {
            if (IdSeleccionado == 0) return;
            var (ok, err) = await Api.EliminarAsync("grupos", IdSeleccionado);
            if (!ok) { MessageBox.Show(err, "Error"); return; }

            SocketSrv.EnviarEvento($"{UsuarioActual} eliminó el grupo ID {IdSeleccionado}");
            LimpiarCampos();
            await CargarDatosAsync();
        }

        protected override void AlSeleccionarFila()
        {
            if (DgvDatos.CurrentRow?.DataBoundItem is Grupo g)
            {
                IdSeleccionado = g.Id;
                _txtNombreGrupo.Text = g.NombreGrupo;

                _cboProfesor.SelectedIndex = 0;
                for (int i = 1; i < _cboProfesor.Items.Count; i++)
                    if (_cboProfesor.Items[i] is Profesor p && p.Id == g.IdProfesor) { _cboProfesor.SelectedIndex = i; break; }

                _cboMateria.SelectedIndex = 0;
                for (int i = 1; i < _cboMateria.Items.Count; i++)
                    if (_cboMateria.Items[i] is Materia m && m.Id == g.IdMateria) { _cboMateria.SelectedIndex = i; break; }

                _cboAula.SelectedIndex = 0;
                for (int i = 1; i < _cboAula.Items.Count; i++)
                    if (_cboAula.Items[i] is Aula a && a.Id == g.IdAula) { _cboAula.SelectedIndex = i; break; }
            }
        }

        protected override void LimpiarCampos()
        {
            base.LimpiarCampos();
            _txtNombreGrupo.Clear();
            if (_cboProfesor.Items.Count > 0) _cboProfesor.SelectedIndex = 0;
            if (_cboMateria.Items.Count > 0) _cboMateria.SelectedIndex = 0;
            if (_cboAula.Items.Count > 0) _cboAula.SelectedIndex = 0;
        }
    }
}