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



        public Form1()
        {
            InitializeComponent();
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

        // Evento que se ejecuta al cargar el formulario
        private void Form1_Load(object sender, EventArgs e)
        {
            Mostrar(jugadores);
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
    }
    
}
