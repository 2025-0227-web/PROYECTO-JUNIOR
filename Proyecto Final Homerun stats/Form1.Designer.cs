namespace Proyecto_Final_Homerun_stats
{
    partial class Form1
    {
        /// <summary>
        /// Variable del diseñador necesaria.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Limpiar los recursos que se estén usando.
        /// </summary>
        /// <param name="disposing">true si los recursos administrados se deben desechar; false en caso contrario.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Código generado por el Diseñador de Windows Forms

        /// <summary>
        /// Método necesario para admitir el Diseñador. No se puede modificar
        /// el contenido de este método con el editor de código.
        /// </summary>
        private void InitializeComponent()
        {
            System.Windows.Forms.Button btnNuevoJuego;
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Form1));
            this.pnlHeader = new System.Windows.Forms.Panel();
            this.lblAutores = new System.Windows.Forms.Label();
            this.lblTituloApp = new System.Windows.Forms.Label();
            this.pnlRoster = new System.Windows.Forms.Panel();
            this.btnMostrarRoster = new System.Windows.Forms.Button();
            this.dgvRoster = new System.Windows.Forms.DataGridView();
            this.picJugador = new System.Windows.Forms.PictureBox();
            this.lblTituloRoster = new System.Windows.Forms.Label();
            this.pnlDraft = new System.Windows.Forms.Panel();
            this.txtPonches = new System.Windows.Forms.TextBox();
            this.txtHomeRuns = new System.Windows.Forms.TextBox();
            this.txtTriples = new System.Windows.Forms.TextBox();
            this.txtDobles = new System.Windows.Forms.TextBox();
            this.lblponches = new System.Windows.Forms.Label();
            this.lblhomeruns = new System.Windows.Forms.Label();
            this.lbltriples = new System.Windows.Forms.Label();
            this.lbldobles = new System.Windows.Forms.Label();
            this.btnAgregarJugador = new System.Windows.Forms.Button();
            this.txtHits = new System.Windows.Forms.TextBox();
            this.txtTurnos = new System.Windows.Forms.TextBox();
            this.label4 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.lblRolEspecial = new System.Windows.Forms.Label();
            this.cmbPosicion = new System.Windows.Forms.ComboBox();
            this.label2 = new System.Windows.Forms.Label();
            this.txtNombre = new System.Windows.Forms.TextBox();
            this.label1 = new System.Windows.Forms.Label();
            this.lblTituloDraft = new System.Windows.Forms.Label();
            this.pnlSimulador = new System.Windows.Forms.Panel();
            this.btnSimularInning = new System.Windows.Forms.Button();
            this.lstGameLog = new System.Windows.Forms.ListBox();
            this.pnlScoreboard = new System.Windows.Forms.Panel();
            this.lblMarcador = new System.Windows.Forms.Label();
            this.lblTituloSim = new System.Windows.Forms.Label();
            this.pictureBox1 = new System.Windows.Forms.PictureBox();
            this.pictureBox2 = new System.Windows.Forms.PictureBox();
            btnNuevoJuego = new System.Windows.Forms.Button();
            this.pnlHeader.SuspendLayout();
            this.pnlRoster.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvRoster)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.picJugador)).BeginInit();
            this.pnlDraft.SuspendLayout();
            this.pnlSimulador.SuspendLayout();
            this.pnlScoreboard.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox2)).BeginInit();
            this.SuspendLayout();
            // 
            // btnNuevoJuego
            // 
            btnNuevoJuego.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(191)))), ((int)(((byte)(13)))), ((int)(((byte)(62)))));
            btnNuevoJuego.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            btnNuevoJuego.ForeColor = System.Drawing.SystemColors.ButtonFace;
            btnNuevoJuego.Location = new System.Drawing.Point(285, 432);
            btnNuevoJuego.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            btnNuevoJuego.Name = "btnNuevoJuego";
            btnNuevoJuego.Size = new System.Drawing.Size(272, 81);
            btnNuevoJuego.TabIndex = 4;
            btnNuevoJuego.Text = "Nuevo Juego 🔄";
            btnNuevoJuego.UseVisualStyleBackColor = false;
            btnNuevoJuego.Click += new System.EventHandler(this.btnNuevoJuego_Click);
            // 
            // pnlHeader
            // 
            this.pnlHeader.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(45)))), ((int)(((byte)(98)))));
            this.pnlHeader.Controls.Add(this.pictureBox1);
            this.pnlHeader.Controls.Add(this.lblAutores);
            this.pnlHeader.Controls.Add(this.lblTituloApp);
            this.pnlHeader.Location = new System.Drawing.Point(3, 76);
            this.pnlHeader.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.pnlHeader.Name = "pnlHeader";
            this.pnlHeader.Size = new System.Drawing.Size(2068, 86);
            this.pnlHeader.TabIndex = 0;
            // 
            // lblAutores
            // 
            this.lblAutores.AutoSize = true;
            this.lblAutores.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblAutores.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(191)))), ((int)(((byte)(13)))), ((int)(((byte)(62)))));
            this.lblAutores.Location = new System.Drawing.Point(1204, 30);
            this.lblAutores.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblAutores.Name = "lblAutores";
            this.lblAutores.Size = new System.Drawing.Size(365, 20);
            this.lblAutores.TabIndex = 1;
            this.lblAutores.Text = "Grupo 5 | Junior Plasencia -- Víctor Sánchez";
            // 
            // lblTituloApp
            // 
            this.lblTituloApp.AutoSize = true;
            this.lblTituloApp.Font = new System.Drawing.Font("Microsoft Sans Serif", 18F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTituloApp.ForeColor = System.Drawing.Color.White;
            this.lblTituloApp.Location = new System.Drawing.Point(47, 21);
            this.lblTituloApp.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblTituloApp.Name = "lblTituloApp";
            this.lblTituloApp.Size = new System.Drawing.Size(565, 29);
            this.lblTituloApp.TabIndex = 0;
            this.lblTituloApp.Text = "HOMERUN STATS - SIMULADOR DE BESIBOL";
            // 
            // pnlRoster
            // 
            this.pnlRoster.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(10)))), ((int)(((byte)(34)))), ((int)(((byte)(64)))));
            this.pnlRoster.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pnlRoster.Controls.Add(this.btnMostrarRoster);
            this.pnlRoster.Controls.Add(this.dgvRoster);
            this.pnlRoster.Controls.Add(this.picJugador);
            this.pnlRoster.Controls.Add(this.lblTituloRoster);
            this.pnlRoster.Location = new System.Drawing.Point(697, 217);
            this.pnlRoster.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.pnlRoster.Name = "pnlRoster";
            this.pnlRoster.Size = new System.Drawing.Size(722, 701);
            this.pnlRoster.TabIndex = 1;
            // 
            // btnMostrarRoster
            // 
            this.btnMostrarRoster.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(45)))), ((int)(((byte)(98)))));
            this.btnMostrarRoster.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnMostrarRoster.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnMostrarRoster.ForeColor = System.Drawing.SystemColors.ControlLightLight;
            this.btnMostrarRoster.Location = new System.Drawing.Point(301, 459);
            this.btnMostrarRoster.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.btnMostrarRoster.Name = "btnMostrarRoster";
            this.btnMostrarRoster.Size = new System.Drawing.Size(305, 54);
            this.btnMostrarRoster.TabIndex = 3;
            this.btnMostrarRoster.Text = "🔄 ACTUALIZAR REPORTE";
            this.btnMostrarRoster.UseVisualStyleBackColor = false;
            this.btnMostrarRoster.Click += new System.EventHandler(this.btnMostrarRoster_Click);
            // 
            // dgvRoster
            // 
            this.dgvRoster.AllowUserToAddRows = false;
            this.dgvRoster.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvRoster.BackgroundColor = System.Drawing.SystemColors.ButtonHighlight;
            this.dgvRoster.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvRoster.Location = new System.Drawing.Point(4, 226);
            this.dgvRoster.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.dgvRoster.MultiSelect = false;
            this.dgvRoster.Name = "dgvRoster";
            this.dgvRoster.ReadOnly = true;
            this.dgvRoster.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvRoster.Size = new System.Drawing.Size(712, 214);
            this.dgvRoster.TabIndex = 2;
            this.dgvRoster.SelectionChanged += new System.EventHandler(this.dgvRoster_SelectionChanged);
            // 
            // picJugador
            // 
            this.picJugador.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.picJugador.Location = new System.Drawing.Point(25, 90);
            this.picJugador.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.picJugador.Name = "picJugador";
            this.picJugador.Size = new System.Drawing.Size(133, 123);
            this.picJugador.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.picJugador.TabIndex = 1;
            this.picJugador.TabStop = false;
            // 
            // lblTituloRoster
            // 
            this.lblTituloRoster.AutoSize = true;
            this.lblTituloRoster.Font = new System.Drawing.Font("Microsoft Sans Serif", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTituloRoster.ForeColor = System.Drawing.Color.White;
            this.lblTituloRoster.Location = new System.Drawing.Point(73, 16);
            this.lblTituloRoster.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblTituloRoster.Name = "lblTituloRoster";
            this.lblTituloRoster.Size = new System.Drawing.Size(337, 24);
            this.lblTituloRoster.TabIndex = 0;
            this.lblTituloRoster.Text = "📋 ROSTER ACTUAL DEL EQUIPO";
            // 
            // pnlDraft
            // 
            this.pnlDraft.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(10)))), ((int)(((byte)(34)))), ((int)(((byte)(64)))));
            this.pnlDraft.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pnlDraft.Controls.Add(this.pictureBox2);
            this.pnlDraft.Controls.Add(this.txtPonches);
            this.pnlDraft.Controls.Add(this.txtHomeRuns);
            this.pnlDraft.Controls.Add(this.txtTriples);
            this.pnlDraft.Controls.Add(this.txtDobles);
            this.pnlDraft.Controls.Add(this.lblponches);
            this.pnlDraft.Controls.Add(this.lblhomeruns);
            this.pnlDraft.Controls.Add(this.lbltriples);
            this.pnlDraft.Controls.Add(this.lbldobles);
            this.pnlDraft.Controls.Add(this.btnAgregarJugador);
            this.pnlDraft.Controls.Add(this.txtHits);
            this.pnlDraft.Controls.Add(this.txtTurnos);
            this.pnlDraft.Controls.Add(this.label4);
            this.pnlDraft.Controls.Add(this.label3);
            this.pnlDraft.Controls.Add(this.lblRolEspecial);
            this.pnlDraft.Controls.Add(this.cmbPosicion);
            this.pnlDraft.Controls.Add(this.label2);
            this.pnlDraft.Controls.Add(this.txtNombre);
            this.pnlDraft.Controls.Add(this.label1);
            this.pnlDraft.Controls.Add(this.lblTituloDraft);
            this.pnlDraft.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(45)))), ((int)(((byte)(98)))));
            this.pnlDraft.Location = new System.Drawing.Point(56, 217);
            this.pnlDraft.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.pnlDraft.Name = "pnlDraft";
            this.pnlDraft.Size = new System.Drawing.Size(613, 701);
            this.pnlDraft.TabIndex = 2;
            // 
            // txtPonches
            // 
            this.txtPonches.Location = new System.Drawing.Point(160, 459);
            this.txtPonches.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.txtPonches.Name = "txtPonches";
            this.txtPonches.Size = new System.Drawing.Size(132, 22);
            this.txtPonches.TabIndex = 18;
            // 
            // txtHomeRuns
            // 
            this.txtHomeRuns.Location = new System.Drawing.Point(200, 416);
            this.txtHomeRuns.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.txtHomeRuns.Name = "txtHomeRuns";
            this.txtHomeRuns.Size = new System.Drawing.Size(132, 22);
            this.txtHomeRuns.TabIndex = 17;
            // 
            // txtTriples
            // 
            this.txtTriples.Location = new System.Drawing.Point(160, 370);
            this.txtTriples.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.txtTriples.Name = "txtTriples";
            this.txtTriples.Size = new System.Drawing.Size(132, 22);
            this.txtTriples.TabIndex = 16;
            // 
            // txtDobles
            // 
            this.txtDobles.Location = new System.Drawing.Point(159, 325);
            this.txtDobles.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.txtDobles.Name = "txtDobles";
            this.txtDobles.Size = new System.Drawing.Size(148, 22);
            this.txtDobles.TabIndex = 15;
            // 
            // lblponches
            // 
            this.lblponches.AutoSize = true;
            this.lblponches.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblponches.ForeColor = System.Drawing.Color.White;
            this.lblponches.Location = new System.Drawing.Point(25, 459);
            this.lblponches.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblponches.Name = "lblponches";
            this.lblponches.Size = new System.Drawing.Size(94, 16);
            this.lblponches.TabIndex = 14;
            this.lblponches.Text = "Ponches (K):";
            // 
            // lblhomeruns
            // 
            this.lblhomeruns.AutoSize = true;
            this.lblhomeruns.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblhomeruns.ForeColor = System.Drawing.Color.White;
            this.lblhomeruns.Location = new System.Drawing.Point(23, 416);
            this.lblhomeruns.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblhomeruns.Name = "lblhomeruns";
            this.lblhomeruns.Size = new System.Drawing.Size(127, 16);
            this.lblhomeruns.TabIndex = 13;
            this.lblhomeruns.Text = "Home Runs (HR):";
            // 
            // lbltriples
            // 
            this.lbltriples.AutoSize = true;
            this.lbltriples.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbltriples.ForeColor = System.Drawing.Color.White;
            this.lbltriples.Location = new System.Drawing.Point(28, 370);
            this.lbltriples.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lbltriples.Name = "lbltriples";
            this.lbltriples.Size = new System.Drawing.Size(92, 16);
            this.lbltriples.TabIndex = 12;
            this.lbltriples.Text = "Triples (3B):";
            // 
            // lbldobles
            // 
            this.lbldobles.AutoSize = true;
            this.lbldobles.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbldobles.ForeColor = System.Drawing.Color.White;
            this.lbldobles.Location = new System.Drawing.Point(27, 325);
            this.lbldobles.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lbldobles.Name = "lbldobles";
            this.lbldobles.Size = new System.Drawing.Size(93, 16);
            this.lbldobles.TabIndex = 11;
            this.lbldobles.Text = "Dobles (2B):";
            // 
            // btnAgregarJugador
            // 
            this.btnAgregarJugador.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(45)))), ((int)(((byte)(98)))));
            this.btnAgregarJugador.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnAgregarJugador.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnAgregarJugador.ForeColor = System.Drawing.Color.White;
            this.btnAgregarJugador.Location = new System.Drawing.Point(97, 502);
            this.btnAgregarJugador.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.btnAgregarJugador.Name = "btnAgregarJugador";
            this.btnAgregarJugador.Size = new System.Drawing.Size(275, 54);
            this.btnAgregarJugador.TabIndex = 10;
            this.btnAgregarJugador.Text = "REGISTRAR JUGADOR";
            this.btnAgregarJugador.UseVisualStyleBackColor = false;
            this.btnAgregarJugador.Click += new System.EventHandler(this.btnAgregarJugador_Click);
            // 
            // txtHits
            // 
            this.txtHits.Location = new System.Drawing.Point(239, 272);
            this.txtHits.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.txtHits.Name = "txtHits";
            this.txtHits.Size = new System.Drawing.Size(211, 22);
            this.txtHits.TabIndex = 9;
            // 
            // txtTurnos
            // 
            this.txtTurnos.Location = new System.Drawing.Point(239, 226);
            this.txtTurnos.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.txtTurnos.Name = "txtTurnos";
            this.txtTurnos.Size = new System.Drawing.Size(211, 22);
            this.txtTurnos.TabIndex = 8;
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label4.ForeColor = System.Drawing.Color.White;
            this.label4.Location = new System.Drawing.Point(23, 277);
            this.label4.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(150, 16);
            this.label4.TabIndex = 7;
            this.label4.Text = "Hits Conectados (H):";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label3.ForeColor = System.Drawing.Color.White;
            this.label3.Location = new System.Drawing.Point(23, 226);
            this.label3.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(146, 16);
            this.label3.TabIndex = 6;
            this.label3.Text = "Turnos al Bate (AB):";
            // 
            // lblRolEspecial
            // 
            this.lblRolEspecial.AutoSize = true;
            this.lblRolEspecial.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Italic))), System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblRolEspecial.ForeColor = System.Drawing.Color.DimGray;
            this.lblRolEspecial.Location = new System.Drawing.Point(23, 180);
            this.lblRolEspecial.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblRolEspecial.Name = "lblRolEspecial";
            this.lblRolEspecial.Size = new System.Drawing.Size(115, 15);
            this.lblRolEspecial.TabIndex = 5;
            this.lblRolEspecial.Text = "Métrica clave: ---";
            // 
            // cmbPosicion
            // 
            this.cmbPosicion.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbPosicion.FormattingEnabled = true;
            this.cmbPosicion.Items.AddRange(new object[] {
            "Lanzador (P)",
            "Receptor (C)",
            "Primera Base (1B)",
            "Segunda Base (2B)",
            "Tercera Base (3B)",
            "Campo Corto (SS)",
            "Jardín Izquierdo (LF)",
            "Jardín Central (CF)",
            "Jardín Derecho (RF)",
            "Bateador Designado (DH)"});
            this.cmbPosicion.Location = new System.Drawing.Point(239, 133);
            this.cmbPosicion.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.cmbPosicion.Name = "cmbPosicion";
            this.cmbPosicion.Size = new System.Drawing.Size(367, 24);
            this.cmbPosicion.TabIndex = 4;
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.ForeColor = System.Drawing.Color.White;
            this.label2.Location = new System.Drawing.Point(15, 134);
            this.label2.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(162, 16);
            this.label2.TabIndex = 3;
            this.label2.Text = "Posición en el Campo:";
            // 
            // txtNombre
            // 
            this.txtNombre.Location = new System.Drawing.Point(224, 90);
            this.txtNombre.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.txtNombre.Name = "txtNombre";
            this.txtNombre.Size = new System.Drawing.Size(381, 22);
            this.txtNombre.TabIndex = 2;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.ForeColor = System.Drawing.Color.White;
            this.label1.Location = new System.Drawing.Point(12, 90);
            this.label1.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(153, 16);
            this.label1.TabIndex = 1;
            this.label1.Text = "Nombre del Jugador:";
            // 
            // lblTituloDraft
            // 
            this.lblTituloDraft.AutoSize = true;
            this.lblTituloDraft.Font = new System.Drawing.Font("Microsoft Sans Serif", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTituloDraft.ForeColor = System.Drawing.Color.White;
            this.lblTituloDraft.Location = new System.Drawing.Point(76, 16);
            this.lblTituloDraft.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblTituloDraft.Name = "lblTituloDraft";
            this.lblTituloDraft.Size = new System.Drawing.Size(222, 24);
            this.lblTituloDraft.TabIndex = 0;
            this.lblTituloDraft.Text = "⚾ DRAFT & REGISTRO";
            // 
            // pnlSimulador
            // 
            this.pnlSimulador.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(10)))), ((int)(((byte)(34)))), ((int)(((byte)(64)))));
            this.pnlSimulador.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pnlSimulador.Controls.Add(btnNuevoJuego);
            this.pnlSimulador.Controls.Add(this.btnSimularInning);
            this.pnlSimulador.Controls.Add(this.lstGameLog);
            this.pnlSimulador.Controls.Add(this.pnlScoreboard);
            this.pnlSimulador.Controls.Add(this.lblTituloSim);
            this.pnlSimulador.ForeColor = System.Drawing.SystemColors.ControlLight;
            this.pnlSimulador.Location = new System.Drawing.Point(1452, 217);
            this.pnlSimulador.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.pnlSimulador.Name = "pnlSimulador";
            this.pnlSimulador.Size = new System.Drawing.Size(558, 701);
            this.pnlSimulador.TabIndex = 3;
            // 
            // btnSimularInning
            // 
            this.btnSimularInning.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(191)))), ((int)(((byte)(13)))), ((int)(((byte)(62)))));
            this.btnSimularInning.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnSimularInning.ForeColor = System.Drawing.Color.White;
            this.btnSimularInning.Location = new System.Drawing.Point(4, 431);
            this.btnSimularInning.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.btnSimularInning.Name = "btnSimularInning";
            this.btnSimularInning.Size = new System.Drawing.Size(272, 85);
            this.btnSimularInning.TabIndex = 3;
            this.btnSimularInning.Text = "⚡ SIMULAR ENTRADA (INNING)";
            this.btnSimularInning.UseVisualStyleBackColor = false;
            this.btnSimularInning.Click += new System.EventHandler(this.btnSimularInning_Click);
            // 
            // lstGameLog
            // 
            this.lstGameLog.FormattingEnabled = true;
            this.lstGameLog.ItemHeight = 16;
            this.lstGameLog.Location = new System.Drawing.Point(4, 226);
            this.lstGameLog.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.lstGameLog.Name = "lstGameLog";
            this.lstGameLog.Size = new System.Drawing.Size(547, 196);
            this.lstGameLog.TabIndex = 2;
            // 
            // pnlScoreboard
            // 
            this.pnlScoreboard.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(15)))), ((int)(((byte)(21)))), ((int)(((byte)(42)))));
            this.pnlScoreboard.Controls.Add(this.lblMarcador);
            this.pnlScoreboard.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(15)))), ((int)(((byte)(23)))), ((int)(((byte)(42)))));
            this.pnlScoreboard.Location = new System.Drawing.Point(4, 75);
            this.pnlScoreboard.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.pnlScoreboard.Name = "pnlScoreboard";
            this.pnlScoreboard.Size = new System.Drawing.Size(553, 123);
            this.pnlScoreboard.TabIndex = 1;
            // 
            // lblMarcador
            // 
            this.lblMarcador.AutoSize = true;
            this.lblMarcador.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblMarcador.ForeColor = System.Drawing.Color.White;
            this.lblMarcador.Location = new System.Drawing.Point(148, 15);
            this.lblMarcador.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblMarcador.Name = "lblMarcador";
            this.lblMarcador.Size = new System.Drawing.Size(192, 48);
            this.lblMarcador.TabIndex = 0;
            this.lblMarcador.Text = "INNING 1\r\n\r\nVISITANTES: 0  |  HOME: 0\r\n";
            this.lblMarcador.TextAlign = System.Drawing.ContentAlignment.TopCenter;
            // 
            // lblTituloSim
            // 
            this.lblTituloSim.AutoSize = true;
            this.lblTituloSim.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTituloSim.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(191)))), ((int)(((byte)(13)))), ((int)(((byte)(62)))));
            this.lblTituloSim.Location = new System.Drawing.Point(125, 16);
            this.lblTituloSim.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblTituloSim.Name = "lblTituloSim";
            this.lblTituloSim.Size = new System.Drawing.Size(241, 20);
            this.lblTituloSim.TabIndex = 0;
            this.lblTituloSim.Text = "🏟️ SIMULADOR & GAME LOG";
            // 
            // pictureBox1
            // 
            this.pictureBox1.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Zoom;
            this.pictureBox1.Image = ((System.Drawing.Image)(resources.GetObject("pictureBox1.Image")));
            this.pictureBox1.Location = new System.Drawing.Point(1783, 6);
            this.pictureBox1.Name = "pictureBox1";
            this.pictureBox1.Size = new System.Drawing.Size(188, 77);
            this.pictureBox1.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.pictureBox1.TabIndex = 4;
            this.pictureBox1.TabStop = false;
            // 
            // pictureBox2
            // 
            this.pictureBox2.BackColor = System.Drawing.Color.Transparent;
            this.pictureBox2.ErrorImage = ((System.Drawing.Image)(resources.GetObject("pictureBox2.ErrorImage")));
            this.pictureBox2.Image = ((System.Drawing.Image)(resources.GetObject("pictureBox2.Image")));
            this.pictureBox2.Location = new System.Drawing.Point(-9, 618);
            this.pictureBox2.Name = "pictureBox2";
            this.pictureBox2.Size = new System.Drawing.Size(147, 82);
            this.pictureBox2.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.pictureBox2.TabIndex = 5;
            this.pictureBox2.TabStop = false;
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.BurlyWood;
            this.BackgroundImage = ((System.Drawing.Image)(resources.GetObject("$this.BackgroundImage")));
            this.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.ClientSize = new System.Drawing.Size(1924, 929);
            this.Controls.Add(this.pnlSimulador);
            this.Controls.Add(this.pnlDraft);
            this.Controls.Add(this.pnlRoster);
            this.Controls.Add(this.pnlHeader);
            this.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.Name = "Form1";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "HomeRun Stats - Simulador de Béisbol";
            this.Load += new System.EventHandler(this.Form1_Load);
            this.pnlHeader.ResumeLayout(false);
            this.pnlHeader.PerformLayout();
            this.pnlRoster.ResumeLayout(false);
            this.pnlRoster.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvRoster)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.picJugador)).EndInit();
            this.pnlDraft.ResumeLayout(false);
            this.pnlDraft.PerformLayout();
            this.pnlSimulador.ResumeLayout(false);
            this.pnlSimulador.PerformLayout();
            this.pnlScoreboard.ResumeLayout(false);
            this.pnlScoreboard.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox2)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel pnlHeader;
        private System.Windows.Forms.Panel pnlRoster;
        private System.Windows.Forms.Panel pnlDraft;
        private System.Windows.Forms.Panel pnlSimulador;
        private System.Windows.Forms.Label lblTituloApp;
        private System.Windows.Forms.Label lblAutores;
        private System.Windows.Forms.Label lblTituloDraft;
        private System.Windows.Forms.TextBox txtNombre;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.ComboBox cmbPosicion;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label lblRolEspecial;
        private System.Windows.Forms.TextBox txtHits;
        private System.Windows.Forms.TextBox txtTurnos;
        private System.Windows.Forms.Button btnAgregarJugador;
        private System.Windows.Forms.Label lblTituloRoster;
        private System.Windows.Forms.DataGridView dgvRoster;
        private System.Windows.Forms.PictureBox picJugador;
        private System.Windows.Forms.Button btnMostrarRoster;
        private System.Windows.Forms.Label lblTituloSim;
        private System.Windows.Forms.Panel pnlScoreboard;
        private System.Windows.Forms.Button btnSimularInning;
        private System.Windows.Forms.ListBox lstGameLog;
        private System.Windows.Forms.Label lblMarcador;
        private System.Windows.Forms.Label lblponches;
        private System.Windows.Forms.Label lblhomeruns;
        private System.Windows.Forms.Label lbltriples;
        private System.Windows.Forms.Label lbldobles;
        private System.Windows.Forms.TextBox txtPonches;
        private System.Windows.Forms.TextBox txtHomeRuns;
        private System.Windows.Forms.TextBox txtTriples;
        private System.Windows.Forms.TextBox txtDobles;
        private System.Windows.Forms.PictureBox pictureBox1;
        private System.Windows.Forms.PictureBox pictureBox2;
    }
}

