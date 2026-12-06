using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;

namespace RecetasApp
{
    public class MainForm : Form
    {
        // Paleta de colores
        private static readonly Color ColorPrincipal = Color.FromArgb(255, 112, 67);
        private static readonly Color ColorFondo = Color.FromArgb(255, 248, 240);
        private static readonly Color ColorTexto = Color.FromArgb(62, 39, 35);
        private static readonly Color ColorSubtexto = Color.FromArgb(141, 110, 99);
        private static readonly Color ColorSeleccion = Color.FromArgb(255, 224, 210);

        private Font fuenteNombre = new Font("Segoe UI", 11F, FontStyle.Bold);
        private Font fuenteSub = new Font("Segoe UI", 9F);
        private Font fuenteTitulo = new Font("Segoe UI", 26F, FontStyle.Bold);
        private Font fuenteCategoria = new Font("Segoe UI", 10F, FontStyle.Bold);
        private Font fuenteMeta = new Font("Segoe UI", 11F);
        private Font fuenteSeccion = new Font("Segoe UI", 15F, FontStyle.Bold);
        private Font fuenteTexto = new Font("Segoe UI", 12F);

        private List<Receta> todas;
        private Receta actual;
        private Random azar = new Random();

        private Panel encabezado;
        private Label lblTitulo;
        private Label lblBuscar;
        private TextBox txtBuscar;
        private Button btnSorpresa;
        private ListBox lista;
        private Panel detalle;

        public MainForm()
        {
            todas = RecetasData.Obtener();
            ConstruirInterfaz();
            Filtrar();
        }

        private void ConstruirInterfaz()
        {
            this.Text = "Mis Recetas";
            this.ClientSize = new Size(1000, 640);
            this.MinimumSize = new Size(760, 480);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.BackColor = ColorFondo;
            this.Font = new Font("Segoe UI", 10F);

            // Panel de detalle (se agrega primero para que ocupe el espacio restante)
            detalle = new Panel();
            detalle.Dock = DockStyle.Fill;
            detalle.BackColor = ColorFondo;
            detalle.AutoScroll = true;
            detalle.SizeChanged += new EventHandler(Detalle_SizeChanged);

            // Lista de recetas
            lista = new ListBox();
            lista.Dock = DockStyle.Left;
            lista.Width = 290;
            lista.BorderStyle = BorderStyle.None;
            lista.BackColor = Color.White;
            lista.DrawMode = DrawMode.OwnerDrawFixed;
            lista.ItemHeight = 60;
            lista.IntegralHeight = false;
            lista.DrawItem += new DrawItemEventHandler(Lista_DrawItem);
            lista.SelectedIndexChanged += new EventHandler(Lista_SelectedIndexChanged);

            // Encabezado
            encabezado = new Panel();
            encabezado.Dock = DockStyle.Top;
            encabezado.Height = 72;
            encabezado.BackColor = ColorPrincipal;
            encabezado.Resize += new EventHandler(Encabezado_Resize);

            lblTitulo = new Label();
            lblTitulo.Text = "Mis Recetas";
            lblTitulo.Font = new Font("Segoe UI", 22F, FontStyle.Bold);
            lblTitulo.ForeColor = Color.White;
            lblTitulo.AutoSize = true;
            lblTitulo.Location = new Point(20, 14);

            lblBuscar = new Label();
            lblBuscar.Text = "Buscar:";
            lblBuscar.ForeColor = Color.White;
            lblBuscar.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            lblBuscar.AutoSize = true;

            txtBuscar = new TextBox();
            txtBuscar.Width = 200;
            txtBuscar.Font = new Font("Segoe UI", 11F);
            txtBuscar.BorderStyle = BorderStyle.FixedSingle;
            txtBuscar.TextChanged += new EventHandler(TxtBuscar_TextChanged);

            btnSorpresa = new Button();
            btnSorpresa.Text = "Sorpréndeme";
            btnSorpresa.Size = new Size(130, 34);
            btnSorpresa.FlatStyle = FlatStyle.Flat;
            btnSorpresa.FlatAppearance.BorderSize = 0;
            btnSorpresa.BackColor = Color.White;
            btnSorpresa.ForeColor = ColorPrincipal;
            btnSorpresa.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            btnSorpresa.Cursor = Cursors.Hand;
            btnSorpresa.Click += new EventHandler(BtnSorpresa_Click);

            encabezado.Controls.Add(lblTitulo);
            encabezado.Controls.Add(lblBuscar);
            encabezado.Controls.Add(txtBuscar);
            encabezado.Controls.Add(btnSorpresa);

            this.Controls.Add(detalle);
            this.Controls.Add(lista);
            this.Controls.Add(encabezado);

            PosicionarEncabezado();
        }

        // ---------- Encabezado ----------
        private void Encabezado_Resize(object sender, EventArgs e)
        {
            PosicionarEncabezado();
        }

        private void PosicionarEncabezado()
        {
            int derecha = encabezado.ClientSize.Width - 20;
            txtBuscar.Location = new Point(derecha - txtBuscar.Width, 22);
            lblBuscar.Location = new Point(txtBuscar.Left - lblBuscar.Width - 6, 26);
            btnSorpresa.Location = new Point(lblBuscar.Left - btnSorpresa.Width - 20, 19);
        }

        private void TxtBuscar_TextChanged(object sender, EventArgs e)
        {
            Filtrar();
        }

        private void BtnSorpresa_Click(object sender, EventArgs e)
        {
            if (lista.Items.Count > 0)
            {
                lista.SelectedIndex = azar.Next(lista.Items.Count);
            }
        }

        // ---------- Lista ----------
        private void Filtrar()
        {
            string q = txtBuscar.Text.Trim().ToLower();

            lista.BeginUpdate();
            lista.Items.Clear();
            foreach (Receta r in todas)
            {
                bool coincide = q.Length == 0
                    || r.Nombre.ToLower().Contains(q)
                    || r.Categoria.ToLower().Contains(q)
                    || string.Join(" ", r.Ingredientes).ToLower().Contains(q);
                if (coincide)
                {
                    lista.Items.Add(r);
                }
            }
            lista.EndUpdate();

            if (lista.Items.Count > 0)
            {
                lista.SelectedIndex = 0;
            }
            else
            {
                MostrarReceta(null, true);
            }
        }

        private void Lista_SelectedIndexChanged(object sender, EventArgs e)
        {
            MostrarReceta(lista.SelectedItem as Receta, true);
        }

        private void Lista_DrawItem(object sender, DrawItemEventArgs e)
        {
            if (e.Index < 0) { return; }

            Receta r = (Receta)lista.Items[e.Index];
            bool seleccionado = (e.State & DrawItemState.Selected) == DrawItemState.Selected;

            using (SolidBrush fondo = new SolidBrush(seleccionado ? ColorSeleccion : Color.White))
            {
                e.Graphics.FillRectangle(fondo, e.Bounds);
            }
            using (SolidBrush barra = new SolidBrush(r.Color))
            {
                e.Graphics.FillRectangle(barra, e.Bounds.X, e.Bounds.Y, 6, e.Bounds.Height);
            }
            using (SolidBrush txt = new SolidBrush(ColorTexto))
            {
                e.Graphics.DrawString(r.Nombre, fuenteNombre, txt, e.Bounds.X + 20, e.Bounds.Y + 10);
            }
            using (SolidBrush sub = new SolidBrush(ColorSubtexto))
            {
                e.Graphics.DrawString(r.Categoria + "  |  " + r.Tiempo, fuenteSub, sub,
                                      e.Bounds.X + 20, e.Bounds.Y + 34);
            }
        }

        // ---------- Detalle ----------
        private void Detalle_SizeChanged(object sender, EventArgs e)
        {
            if (actual != null)
            {
                MostrarReceta(actual, false);
            }
        }

        private void MostrarReceta(Receta r, bool reiniciarScroll)
        {
            actual = r;
            int scrollY = -detalle.AutoScrollPosition.Y;

            detalle.SuspendLayout();
            detalle.Controls.Clear();

            int x = 40;
            int ancho = Math.Max(300, detalle.ClientSize.Width - 80);
            int y = 30;

            if (r == null)
            {
                AgregarTexto("No se encontraron recetas.", fuenteSeccion, ColorSubtexto, x, y, ancho);
                detalle.ResumeLayout();
                return;
            }

            y = AgregarTexto(r.Categoria.ToUpper(), fuenteCategoria, r.Color, x, y, ancho);
            y = AgregarTexto(r.Nombre, fuenteTitulo, ColorTexto, x, y + 2, ancho);
            y = AgregarTexto("Tiempo: " + r.Tiempo + "      Porciones: " + r.Porciones,
                             fuenteMeta, ColorSubtexto, x, y + 2, ancho);

            // Ingredientes dentro de una tarjeta blanca
            y = AgregarTexto("Ingredientes", fuenteSeccion, ColorTexto, x, y + 20, ancho);
            string textoIng = "";
            for (int i = 0; i < r.Ingredientes.Length; i++)
            {
                if (i > 0) { textoIng += Environment.NewLine; }
                textoIng += "•   " + r.Ingredientes[i];
            }
            Size medida = TextRenderer.MeasureText(textoIng, fuenteTexto,
                              new Size(ancho - 40, 0), TextFormatFlags.WordBreak);
            Panel tarjeta = new Panel();
            tarjeta.BackColor = Color.White;
            tarjeta.SetBounds(x, y + 6, ancho, medida.Height + 36);
            Label lblIng = new Label();
            lblIng.AutoSize = false;
            lblIng.Font = fuenteTexto;
            lblIng.ForeColor = ColorTexto;
            lblIng.Text = textoIng;
            lblIng.SetBounds(20, 16, ancho - 40, medida.Height + 6);
            tarjeta.Controls.Add(lblIng);
            // Franja de color en la tarjeta
            Panel franja = new Panel();
            franja.BackColor = r.Color;
            franja.SetBounds(0, 0, 6, tarjeta.Height);
            tarjeta.Controls.Add(franja);
            detalle.Controls.Add(tarjeta);
            y = tarjeta.Bottom;

            // Preparación
            y = AgregarTexto("Preparación", fuenteSeccion, ColorTexto, x, y + 24, ancho);
            y += 6;
            for (int i = 0; i < r.Pasos.Length; i++)
            {
                Label num = new Label();
                num.AutoSize = false;
                num.Text = (i + 1).ToString();
                num.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
                num.ForeColor = Color.White;
                num.BackColor = r.Color;
                num.TextAlign = ContentAlignment.MiddleCenter;
                num.SetBounds(x, y + 2, 28, 28);
                detalle.Controls.Add(num);

                int anchoPaso = ancho - 44;
                Size m = TextRenderer.MeasureText(r.Pasos[i], fuenteTexto,
                             new Size(anchoPaso, 0), TextFormatFlags.WordBreak);
                Label paso = new Label();
                paso.AutoSize = false;
                paso.Text = r.Pasos[i];
                paso.Font = fuenteTexto;
                paso.ForeColor = ColorTexto;
                paso.SetBounds(x + 44, y, anchoPaso, m.Height + 6);
                detalle.Controls.Add(paso);

                y += Math.Max(m.Height + 6, 32) + 10;
            }

            // Espacio final para que el scroll no quede pegado
            Label fin = new Label();
            fin.SetBounds(x, y, 10, 30);
            detalle.Controls.Add(fin);

            detalle.ResumeLayout();
            detalle.AutoScrollPosition = new Point(0, reiniciarScroll ? 0 : scrollY);
        }

        private int AgregarTexto(string texto, Font fuente, Color color, int x, int y, int ancho)
        {
            Size m = TextRenderer.MeasureText(texto, fuente, new Size(ancho, 0), TextFormatFlags.WordBreak);
            Label l = new Label();
            l.AutoSize = false;
            l.Text = texto;
            l.Font = fuente;
            l.ForeColor = color;
            l.BackColor = Color.Transparent;
            l.SetBounds(x, y, ancho, m.Height + 6);
            detalle.Controls.Add(l);
            return l.Bottom;
        }
    }
}
