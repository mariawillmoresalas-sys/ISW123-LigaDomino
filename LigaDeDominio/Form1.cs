namespace LigaDeDominio
{
    public partial class Form1 : Form
    {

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


        private void Form1_Load(object sender, EventArgs e)
        {
            Mostrar(jugadores);
        }





    }
}
