using System.DirectoryServices.ActiveDirectory;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace LigaDeDominio
{
    public partial class Form1 : Form
    {
        // Lista de jugadores: se inicializa con algunos datos de ejemplo
        private List<Jugador> jugadores = new List<Jugador>
        {
            new Jugador { Nombre = "Ramón Peña",       Jugadas = 20, Ganadas = 16 },
            new Jugador { Nombre = "Yuleisy Marte",    Jugadas = 18, Ganadas = 9 },
            new Jugador { Nombre = "Frank Batista",    Jugadas = 15, Ganadas = 3 },
            new Jugador { Nombre = "Altagracia Reyes", Jugadas = 22, Ganadas = 12 },
            new Jugador { Nombre = "Kelvin Ozuna",     Jugadas = 10, Ganadas = 3 },
            new Jugador { Nombre = "Lucrecia Mejía",   Jugadas = 25, Ganadas = 20 },
            new Jugador { Nombre = "Wilkin Polanco",   Jugadas = 0,  Ganadas = 0 },
        };


        private Dictionary<string, Func<Jugador, bool>> filtros = new Dictionary<string, Func<Jugador, bool>>
        {

         { "Todos",         x => true },
         { "Con partidas",  x => x.Jugadas > 0 },
         { "Más de 50 %",   x => x.Porcentaje > 50 },
         { "Leyendas",      x => x.Nivel == "Leyenda" },
         { "Novatos",       x => x.Nivel == "Novato" },
        };




        public Form1()
        {
            InitializeComponent();
            btnLimpiar.Click += (s, ev) => Limpiar();
        }

        // Muestra la lista de jugadores en el ListBox y la cantidad en el Label
        private void Mostrar(List<Jugador> lista)
        {


            lstJugadores.Items.Clear();
            foreach (Jugador j in lista)
            {
                lstJugadores.Items.Add(j.Nombre + " - " + j.Puntos + " pts - "
                    + j.Porcentaje.ToString("N1") + "% - " + j.Nivel);
            }
            lblInfo.Text = lista.Count + " jugador(es)";
        }

        // Muestra la lista de jugadores filtrada según el ComboBox
        private void Form1_Load(object sender, EventArgs e)
        {
            foreach (string nombre in filtros.Keys)
            {
                cmbFiltro.Items.Add(nombre);
            }
            cmbFiltro.SelectedIndex = 0;   // dispara SelectedIndexChanged y muestra "Todos"
        }


        private void cmbFiltro_SelectedIndexChanged(object sender, EventArgs e)
        {
            string elegido = cmbFiltro.SelectedItem.ToString();
            Func<Jugador, bool> filtro = filtros[elegido];          // saco la lambda del diccionario
            Mostrar(jugadores.Where(filtro).ToList());             // se la paso a Where
        }



        private void btnAgregar_Click(object sender, EventArgs e)
        {

            try
            {
                string nombre = txtNombre.Text.Trim();
                int jugadas = int.Parse(txtJugadas.Text);      // puede lanzar FormatException
                int ganadas = int.Parse(txtGanadas.Text);

                if (nombre == "")
                {
                    throw new ArgumentException("Escribe el nombre del jugador.");
                }
                if (jugadas < 0 || ganadas < 0)
                {
                    throw new ArgumentException("Las partidas no pueden ser negativas.");
                }
                if (ganadas > jugadas)
                {
                    throw new ArgumentException("No puede ganar más partidas de las que jugó.");
                }

                if (jugadores.Exists(x => x.Nombre.ToLower() == nombre.ToLower()))
                {
                    throw new ArgumentException(nombre + " ya está registrado.");
                }

                // Agrega el jugador a la lista y actualiza la interfaz
                jugadores.Add(new Jugador { Nombre = nombre, Jugadas = jugadas, Ganadas = ganadas });
                Mostrar(jugadores);
                Limpiar();
            }
            catch (FormatException)
            {
                MessageBox.Show("Jugadas y Ganadas deben ser números enteros.", "Dato inválido");
            }
            catch (ArgumentException ex)
            {
                MessageBox.Show(ex.Message, "Revisa los datos");
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error inesperado: " + ex.Message);
            }

        }

        private void Limpiar()
        {
            txtNombre.Clear();
            txtJugadas.Clear();
            txtGanadas.Clear();
            txtNombre.Focus();
        }

        private void btnResumen_Click(object sender, EventArgs e)
        {
            int totalJugadas = 0;
            decimal sumaPorcentajes = 0;
            int conPartidas = 0;

            foreach (Jugador j in jugadores)
            {
                totalJugadas += j.Jugadas;
                if (j.Jugadas == 0)
                {
                    continue;               // salta al siguiente jugador
                }
                sumaPorcentajes += j.Porcentaje;
                conPartidas++;
            }

            decimal promedio = 0;
            if (conPartidas > 0)
            {
                promedio = sumaPorcentajes / conPartidas;
            }
            lblInfo.Text = "Partidas sumadas: " + totalJugadas + " · Promedio de victorias: " + promedio.ToString("N2") + " %";
        }

        private void btnCampeon_Click(object sender, EventArgs e)
        {
            Jugador campeon = jugadores[0];
            for (int i = 1; i < jugadores.Count; i++)
            {
                if (jugadores[i].Puntos > campeon.Puntos)
                {
                    campeon = jugadores[i];
                }
            }
            MessageBox.Show("Campeón: " + campeon.Nombre + " con " + campeon.Puntos + " puntos");
        }

        private void btnMeta_Click(object sender, EventArgs e)
        {

            int i = 0;
            int acumulado = 0;
            while (i < jugadores.Count && acumulado < 100)
            {
                acumulado += jugadores[i].Puntos;
                i++;
            }
            lblInfo.Text = "Con los primeros " + i + " jugadores se llega a " + acumulado + " puntos";
        }

        private void btnNiveles_Click(object sender, EventArgs e)
        {

            Dictionary<string, int> porNivel = new Dictionary<string, int>();

            foreach (Jugador j in jugadores)
            {
                if (porNivel.ContainsKey(j.Nivel))
                {
                    porNivel[j.Nivel]++;           // ya existe: le sumo 1
                }
                else
                {
                    porNivel.Add(j.Nivel, 1);       // no existe: lo creo con 1
                }
            }

            lstJugadores.Items.Clear();
            foreach (KeyValuePair<string, int> par in porNivel)
            {
                lstJugadores.Items.Add(par.Key + ": " + par.Value + " jugador(es)");
            }
            lblInfo.Text = porNivel.Count + " nivel(es) distintos";
        }

        private void btnBuscar_Click(object sender, EventArgs e)
        {

            string texto = txtBuscar.Text.Trim().ToLower();
            List<Jugador> encontrados = jugadores.FindAll(x => x.Nombre.ToLower().Contains(texto));
            Mostrar(encontrados);
        }

        private void btnTop3_Click(object sender, EventArgs e)
        {

            List<Jugador> ordenados = jugadores.OrderByDescending(x => x.Puntos).ToList();
            lstJugadores.Items.Clear();
            for (int i = 0; i < 3 && i < ordenados.Count; i++)
            {
                lstJugadores.Items.Add((i + 1) + ". " + ordenados[i].Nombre + " - " + ordenados[i].Puntos + " pts");
            }
            lblInfo.Text = "Los 3 mejores";
        }

        private void btnPromedio_Click(object sender, EventArgs e)
        {
            double promedio = jugadores.Average(x => x.Puntos);
            int leyendas = jugadores.Count(x => x.Nivel == "Leyenda");
            lblInfo.Text = "Promedio de puntos: " + promedio.ToString("N2") + " · Leyendas: " + leyendas;
        }
    }

}
