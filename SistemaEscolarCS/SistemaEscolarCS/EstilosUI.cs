namespace SistemaEscolarCS
{
    public static class EstilosUI
    {
       
        public static readonly Color AzulPrimario = Color.FromArgb(30, 58, 95);       
        public static readonly Color AzulHover = Color.FromArgb(43, 79, 125);         
        public static readonly Color FondoApp = Color.FromArgb(244, 246, 249);        
        public static readonly Color FondoPanel = Color.White;
        public static readonly Color BordeSuave = Color.FromArgb(218, 224, 232);     
        public static readonly Color TextoOscuro = Color.FromArgb(31, 41, 55);        
        public static readonly Color TextoSecundario = Color.FromArgb(95, 107, 122); 
        public static readonly Color RojoTexto = Color.FromArgb(185, 28, 28);        
        public static readonly Color RojoFondo = Color.FromArgb(254, 242, 242);       
        public static readonly Color RojoBorde = Color.FromArgb(252, 165, 165);      

        public static readonly Font FuenteTitulo = new("Segoe UI", 12.5f, FontStyle.Bold);
        public static readonly Font FuenteSubtitulo = new("Segoe UI", 9.5f, FontStyle.Bold);
        public static readonly Font FuenteNormal = new("Segoe UI", 9f, FontStyle.Regular);
        public static readonly Font FuentePequena = new("Segoe UI", 8.5f, FontStyle.Regular);

        public static void EstiloBotonPrimario(Button btn)
        {
            btn.FlatStyle = FlatStyle.Flat;
            btn.FlatAppearance.BorderSize = 0;
            btn.FlatAppearance.MouseOverBackColor = AzulHover;
            btn.BackColor = AzulPrimario;
            btn.ForeColor = Color.White;
            btn.Font = new Font("Segoe UI", 9f, FontStyle.Bold);
            btn.Cursor = Cursors.Hand;
        }

        public static void EstiloBotonSecundario(Button btn)
        {
            btn.FlatStyle = FlatStyle.Flat;
            btn.FlatAppearance.BorderSize = 1;
            btn.FlatAppearance.BorderColor = BordeSuave;
            btn.FlatAppearance.MouseOverBackColor = FondoApp;
            btn.BackColor = Color.White;
            btn.ForeColor = TextoOscuro;
            btn.Font = FuenteNormal;
            btn.Cursor = Cursors.Hand;
        }

        public static void EstiloBotonPeligro(Button btn)
        {
            btn.FlatStyle = FlatStyle.Flat;
            btn.FlatAppearance.BorderSize = 1;
            btn.FlatAppearance.BorderColor = RojoBorde;
            btn.FlatAppearance.MouseOverBackColor = Color.FromArgb(254, 226, 226);
            btn.BackColor = RojoFondo;
            btn.ForeColor = RojoTexto;
            btn.Font = FuenteNormal;
            btn.Cursor = Cursors.Hand;
        }

        public static void EstiloBotonMenu(Button btn)
        {
            btn.FlatStyle = FlatStyle.Flat;
            btn.FlatAppearance.BorderSize = 0;
            btn.FlatAppearance.MouseOverBackColor = AzulHover;
            btn.BackColor = AzulPrimario;
            btn.ForeColor = Color.FromArgb(235, 240, 247);
            btn.Font = new Font("Segoe UI", 9.5f, FontStyle.Regular);
            btn.TextAlign = ContentAlignment.MiddleLeft;
            btn.Padding = new Padding(18, 0, 0, 0);
            btn.Height = 42;
            btn.Dock = DockStyle.Top;
            btn.Cursor = Cursors.Hand;
        }

        public static void EstiloGrid(DataGridView dgv)
        {
            dgv.BackgroundColor = FondoPanel;
            dgv.BorderStyle = BorderStyle.None;
            dgv.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
            dgv.GridColor = Color.FromArgb(232, 236, 241);
            dgv.RowHeadersVisible = false;
            dgv.EnableHeadersVisualStyles = false;
            dgv.AllowUserToResizeRows = false;
            dgv.RowTemplate.Height = 30;
            dgv.ColumnHeadersHeight = 34;
            dgv.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.None;

            dgv.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(241, 245, 249);
            dgv.ColumnHeadersDefaultCellStyle.ForeColor = TextoOscuro;
            dgv.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 9f, FontStyle.Bold);
            dgv.ColumnHeadersDefaultCellStyle.Padding = new Padding(6, 0, 6, 0);

            dgv.DefaultCellStyle.BackColor = Color.White;
            dgv.DefaultCellStyle.ForeColor = TextoOscuro;
            dgv.DefaultCellStyle.Font = FuenteNormal;
            dgv.DefaultCellStyle.Padding = new Padding(6, 0, 6, 0);
            dgv.DefaultCellStyle.SelectionBackColor = Color.FromArgb(224, 234, 246);
            dgv.DefaultCellStyle.SelectionForeColor = AzulPrimario;

            dgv.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(250, 251, 253);
        }

        public static void AplicarACampos(Control contenedor)
        {
            foreach (Control ctrl in contenedor.Controls)
            {
                if (ctrl is Label lbl)
                {
                    lbl.Font = FuenteNormal;
                    lbl.ForeColor = TextoSecundario;
                }
                else if (ctrl is TextBox txt)
                {
                    txt.Font = FuenteNormal;
                    txt.ForeColor = TextoOscuro;
                    txt.BackColor = Color.White;
                    txt.BorderStyle = BorderStyle.FixedSingle;
                }
                else if (ctrl is ComboBox cbo)
                {
                    cbo.Font = FuenteNormal;
                    cbo.ForeColor = TextoOscuro;
                    cbo.BackColor = Color.White;
                    cbo.FlatStyle = FlatStyle.Flat;
                }
                else if (ctrl is NumericUpDown num)
                {
                    num.Font = FuenteNormal;
                    num.ForeColor = TextoOscuro;
                    num.BackColor = Color.White;
                    num.BorderStyle = BorderStyle.FixedSingle;
                }
            }
        }
    }
}