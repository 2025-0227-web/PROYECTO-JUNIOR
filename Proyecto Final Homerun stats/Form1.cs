using System;
using System.Collections.Generic;
using System.Windows.Forms;
using System.Drawing; 
using System.IO;      

namespace Proyecto_Final_Homerun_stats
{
    public partial class Form1 : Form
    {
        private List<Jugador> roster = new List<Jugador>();

        int numeroInning = 1;
        int carrerasVisitantes = 0;
        int carrerasHome = 0;
        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            CargarJugadoresIniciales();
            ActualizarTablaRoster();
        }

        private void CargarJugadoresIniciales()
        {
            roster.Clear(); 

            
            roster.Add(new Jugador("Sandy Alcántara", "Lanzador (P)", 0, 0, 0, 0, 0, 89, @"fotos\Sandy.jpg"));

            
            roster.Add(new Jugador("Yainer Díaz", "Receptor (C)", 160, 60, 12, 1, 9, 0, @"fotos\yainer.jpg"));
            roster.Add(new Jugador("Vladimir Guerrero Jr.", "Primera Base (1B)", 280, 98, 18, 1, 16, 0, @"fotos\Vlady.jpg"));
            roster.Add(new Jugador("Ketel Marte", "Segunda Base (2B)", 220, 84, 15, 2, 12, 0, @"fotos\Ketel.jpg"));
            roster.Add(new Jugador("Junior Caminero", "Tercera Base (3B)", 190, 52, 10, 1, 8, 0, @"fotos\caminero.jpg"));
            roster.Add(new Jugador("Elly de la Cruz", "Campo Corto (SS)", 300, 78, 16, 6, 14, 0, @"fotos\Elly.jpg"));
            roster.Add(new Jugador("Fernando Tatis Jr.", "Jardín Izquierdo (LF)", 290, 82, 14, 2, 15, 0, @"fotos\tatis.jpg"));
            roster.Add(new Jugador("Julio Rodríguez", "Jardín Central (CF)", 305, 85, 17, 3, 13, 0, @"fotos\Julio.jpg"));
            roster.Add(new Jugador("Juan Soto", "Jardín Derecho (RF)", 315, 96, 19, 2, 22, 0, @"fotos\Soto.jpg"));
            roster.Add(new Jugador("Rafael Devers", "Bateador Designado (DH)", 295, 83, 20, 0, 17, 0, @"fotos\Devers.jpg"));

            ActualizarTablaRoster();
            MostrarMVPDelEquipo();
        }

        private void ActualizarTablaRoster()
        {
            dgvRoster.DataSource = null;
            dgvRoster.DataSource = roster;

            if (dgvRoster.Columns.Count > 0)
            {
                
                dgvRoster.Columns["Nombre"].HeaderText = "Jugador";
                dgvRoster.Columns["Posicion"].HeaderText = "POS";
                dgvRoster.Columns["TurnosAlBate"].HeaderText = "AB";
                dgvRoster.Columns["Hits"].HeaderText = "H";
                dgvRoster.Columns["Dobles"].HeaderText = "2B";
                dgvRoster.Columns["Triples"].HeaderText = "3B";
                dgvRoster.Columns["HomeRuns"].HeaderText = "HR";
                dgvRoster.Columns["Ponches"].HeaderText = "K";

                if (dgvRoster.Columns.Contains("RutaImagen"))
                {
                    dgvRoster.Columns["RutaImagen"].Visible = false;
                }

                
                dgvRoster.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.AllCells;
            }
        }

        private void cmbPosicion_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cmbPosicion.SelectedItem == null) return;
            string posicion = cmbPosicion.SelectedItem.ToString();

            switch (posicion)
            {
                case "Lanzador (P)":
                    lblRolEspecial.Text = "Rol: Dominio de Picheo y Ponches (K)";
                    break;
                case "Bateador Designado (DH)":
                    lblRolEspecial.Text = "Rol: Poder Puro y Home Runs (HR)";
                    break;
                case "Campo Corto (SS)":
                case "Segunda Base (2B)":
                    lblRolEspecial.Text = "Rol: Agilidad en el Infield y Hits";
                    break;
                default:
                    lblRolEspecial.Text = "Rol: Bateo y Promedio General (AVG)";
                    break;
            }
        }
        private void dgvRoster_SelectionChanged(object sender, EventArgs e)
        {
            if (dgvRoster.CurrentRow != null)
            {
                Jugador seleccionado = (Jugador)dgvRoster.CurrentRow.DataBoundItem;

                if (seleccionado != null && !string.IsNullOrEmpty(seleccionado.FotoUrl))
                {
                   
                    if (System.IO.File.Exists(seleccionado.FotoUrl))
                    {
                        picJugador.Image = Image.FromFile(seleccionado.FotoUrl);
                    }
                    else
                    {
                        picJugador.Image = null; 
                    }
                }
            }

         
            MostrarMVPDelEquipo();
        }

       
        private void btnAgregarJugador_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtNombre.Text) || cmbPosicion.SelectedIndex == -1)
            {
                MessageBox.Show("Por favor complete el nombre y seleccione una posición.", "Atención", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            int turnos = 0, hits = 0, dobles = 0, triples = 0, homeRuns = 0, ponches = 0;

            int.TryParse(txtTurnos.Text, out turnos);
            int.TryParse(txtHits.Text, out hits);
            int.TryParse(txtDobles.Text, out dobles);
            int.TryParse(txtTriples.Text, out triples);
            int.TryParse(txtHomeRuns.Text, out homeRuns);
            int.TryParse(txtPonches.Text, out ponches);

            Jugador nuevo = new Jugador(txtNombre.Text, cmbPosicion.SelectedItem.ToString(), turnos, hits, dobles, triples, homeRuns, ponches);
            roster.Add(nuevo);

            ActualizarTablaRoster();

            // Limpieza de campos tras el registro
            txtNombre.Clear();
            txtTurnos.Clear();
            txtHits.Clear();
            txtDobles.Clear();
            txtTriples.Clear();
            txtHomeRuns.Clear();
            txtPonches.Clear();
            cmbPosicion.SelectedIndex = -1;

            MessageBox.Show("¡Jugador registrado exitosamente en el Roster!", "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void MostrarMVPDelEquipo()
        {
            if (roster.Count == 0) return;

            Jugador mejorJugador = null;
            double maxPuntaje = 0;

            // Recorremos todo el equipo para encontrar al mejor
            foreach (Jugador j in roster)
            {
                double puntaje = j.CalcularPuntajeMVP();
                if (puntaje > maxPuntaje)
                {
                    maxPuntaje = puntaje;
                    mejorJugador = j;
                }
            }

            if (mejorJugador != null)
            {
                lblRolEspecial.Text = $" MVP DE LA TEMPORADA: {mejorJugador.Nombre} (AVG: {mejorJugador.CalcularPromedio():F3} | HR: {mejorJugador.HomeRuns})";
                lblRolEspecial.ForeColor = System.Drawing.Color.DarkGoldenrod;
            }
            else
            {
                lblRolEspecial.Text = "Aún ningún jugador cumple con el mínimo de .300 AVG y 15 HR para MVP.";
                lblRolEspecial.ForeColor = System.Drawing.Color.DimGray;
            }
        }

        
        private void btnSimularInning_Click(object sender, EventArgs e)
        {
            // 1. VALIDACIÓN DE FIN DE JUEGO (Llegó a 9 Innings)
            if (numeroInning > 9)
            {
                MessageBox.Show("El partido ya ha finalizado (9 Innings completados). Puedes reiniciar las estadísticas o cargar un nuevo juego.",
                                "Juego Finalizado", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return; 
            }

            if (roster.Count == 0)
            {
                MessageBox.Show("Por favor registra o carga jugadores antes de simular.", "Roster Vacío", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            Random rand = new Random();
            Jugador jugador = roster[rand.Next(roster.Count)];

            // 2. SIMULACIÓN DE JUGADAS
            if (jugador.Posicion == "Lanzador (P)")
            {
                jugador.Ponches++;
                lstGameLog.Items.Add($" ¡{jugador.Nombre} Consiguió un PONCHE (K) magistral! (Total K: {jugador.Ponches})");
            }
            else
            {
                jugador.TurnosAlBate++;
                int probabilidad = rand.Next(1, 101);

                if (probabilidad <= 45) // Out
                {
                    lstGameLog.Items.Add($" {jugador.Nombre} elevó de Out al campo.");
                }
                else if (probabilidad <= 65) // Sencillo
                {
                    jugador.Hits++;
                    carrerasHome += rand.Next(0, 2);
                    lstGameLog.Items.Add($" ¡{jugador.Nombre} Esa bola lleva ojos! se embasa con sencillo.");
                }
                else if (probabilidad <= 80) // Doble
                {
                    jugador.Hits++;
                    jugador.Dobles++;
                    carrerasHome += rand.Next(0, 2);
                    lstGameLog.Items.Add($" ¡{jugador.Nombre} conecta DOBLE por la raya!");
                }
                else if (probabilidad <= 90) // Triple
                {
                    jugador.Hits++;
                    jugador.Triples++;
                    carrerasHome += rand.Next(1, 2);
                    lstGameLog.Items.Add($"¡{jugador.Nombre} conecta TRIPLE por el jardín profundo!");
                }
                else // Home Run 
                {
                    jugador.Hits++;
                    jugador.HomeRuns++;
                    int carrerasProducidas = rand.Next(1, 4);
                    carrerasHome += carrerasProducidas;
                    lstGameLog.Items.Add($"🚀 ¡¡HOME RUN DE {jugador.Nombre}!! La puso amarillitaaa que golpe.");
                }
            }

            // 3. REGISTRO DE CARRERAS VISITANTES
            carrerasVisitantes += rand.Next(0, 2);

            // 4. VERIFICAR SI FINALIZÓ EL INNING 9
            if (numeroInning == 9)
            {
                // Actualizar el marcador al Inning 9 final
                if (lblMarcador != null)
                {
                    lblMarcador.Text = $"INNING 9 (FINAL)\nVISITANTES: {carrerasVisitantes} | HOME: {carrerasHome}";
                }

                string resultadoJuego = "";
                if (carrerasHome > carrerasVisitantes)
                {
                    resultadoJuego = $" ¡VICTORIA PARA EL EQUIPO DE CASA! ({carrerasHome} a {carrerasVisitantes})";
                }
                else if (carrerasVisitantes > carrerasHome)
                {
                    resultadoJuego = $" ¡GANAN LOS VISITANTES! ({carrerasVisitantes} a {carrerasHome})";
                }
                else
                {
                    resultadoJuego = $" ¡EMPATE A EXTRA INNINGS! ({carrerasHome} a {carrerasVisitantes})";
                }

               
                lstGameLog.Items.Add("=======================================");
                lstGameLog.Items.Add($"🏁 ¡FINAL DEL JUEGO! {resultadoJuego}");
                lstGameLog.Items.Add("=======================================");

                MessageBox.Show($"¡FINAL DEL JUEGO DE 9 INNINGS!\n\n{resultadoJuego}", "Resultado Final", MessageBoxButtons.OK, MessageBoxIcon.Information);

                numeroInning++; // Sube a 10 para bloquear futuros clics en el botón
            }
            else
            {
                // Si aún no es el Inning 9, avanza al siguiente normalmente
                numeroInning++;
                if (lblMarcador != null)
                {
                    lblMarcador.Text = $"INNING {numeroInning}\nVISITANTES: {carrerasVisitantes} | HOME: {carrerasHome}";
                }
            }

            
            ActualizarTablaRoster();
            MostrarMVPDelEquipo();
            lstGameLog.TopIndex = lstGameLog.Items.Count - 1;
        }

        private void btnNuevoJuego_Click(object sender, EventArgs e)
        {
            DialogResult resultado = MessageBox.Show(
                "¿Deseas reiniciar el partido y comenzar un nuevo juego?",
                "Nuevo Juego",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question
            );

            if (resultado == DialogResult.Yes)
            {
                // 1. Resetear el control de innings y carreras
                numeroInning = 1;
                carrerasVisitantes = 0;
                carrerasHome = 0;

                // 2. Limpiar el historial del juego anterior
                if (lstGameLog != null)
                {
                    lstGameLog.Items.Clear();
                    lstGameLog.Items.Add("=========================================");
                    lstGameLog.Items.Add(" ¡NUEVO JUEGO INICIADO! - INNING 1");
                    lstGameLog.Items.Add("=========================================");
                }

                // 3. Resetear el marcador visual en pantalla
                if (lblMarcador != null)
                {
                    lblMarcador.Text = $"INNING {numeroInning}\nVISITANTES: {carrerasVisitantes} | HOME: {carrerasHome}";
                }

               
                ActualizarTablaRoster();
                MostrarMVPDelEquipo();

                MessageBox.Show("¡El juego ha sido reiniciado con éxito! Puedes empezar a simular de nuevo.", "Juego Reiniciado", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        private void btnMostrarRoster_Click(object sender, EventArgs e)
        {
         
            
            ActualizarTablaRoster();

            
            MostrarMVPDelEquipo();

            MessageBox.Show("¡Roster y reportes actualizados correctamente!", "Reporte Actualizado", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
    }
    }
    
    

