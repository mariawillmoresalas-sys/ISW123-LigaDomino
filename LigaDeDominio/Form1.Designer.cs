namespace LigaDeDominio
{
    partial class Form1
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            grpRegistrar = new GroupBox();
            txtNombre = new TextBox();
            txtJugadas = new TextBox();
            txtGanadas = new TextBox();
            btnAgregar = new Button();
            btnLimpiar = new Button();
            grpConsultas = new GroupBox();
            txtBuscar = new TextBox();
            btnBuscar = new Button();
            cmbFiltro = new ComboBox();
            btnResumen = new Button();
            btnCampeon = new Button();
            btnMeta = new Button();
            btnNiveles = new Button();
            btnTop3 = new Button();
            btnPromedio = new Button();
            lstJugadores = new ListBox();
            lblInfo = new Label();
            grpRegistrar.SuspendLayout();
            grpConsultas.SuspendLayout();
            SuspendLayout();
            // 
            // grpRegistrar
            // 
            grpRegistrar.Controls.Add(txtNombre);
            grpRegistrar.Controls.Add(txtJugadas);
            grpRegistrar.Controls.Add(txtGanadas);
            grpRegistrar.Controls.Add(btnAgregar);
            grpRegistrar.Controls.Add(btnLimpiar);
            grpRegistrar.Location = new Point(12, 12);
            grpRegistrar.Name = "grpRegistrar";
            grpRegistrar.Size = new Size(300, 150);
            grpRegistrar.TabIndex = 0;
            grpRegistrar.TabStop = false;
            grpRegistrar.Text = "Registrar jugador";
            // 
            // txtNombre
            // 
            txtNombre.Location = new Point(16, 28);
            txtNombre.Name = "txtNombre";
            txtNombre.PlaceholderText = "Nombre";
            txtNombre.Size = new Size(268, 23);
            txtNombre.TabIndex = 0;
            // 
            // txtJugadas
            // 
            txtJugadas.Location = new Point(16, 62);
            txtJugadas.Name = "txtJugadas";
            txtJugadas.PlaceholderText = "Jugadas";
            txtJugadas.Size = new Size(130, 23);
            txtJugadas.TabIndex = 1;
            // 
            // txtGanadas
            // 
            txtGanadas.Location = new Point(154, 62);
            txtGanadas.Name = "txtGanadas";
            txtGanadas.PlaceholderText = "Ganadas";
            txtGanadas.Size = new Size(130, 23);
            txtGanadas.TabIndex = 2;
            // 
            // btnAgregar
            // 
            btnAgregar.Location = new Point(16, 100);
            btnAgregar.Name = "btnAgregar";
            btnAgregar.Size = new Size(130, 32);
            btnAgregar.TabIndex = 3;
            btnAgregar.Text = "Agregar";
            btnAgregar.UseVisualStyleBackColor = true;
            btnAgregar.Click += btnAgregar_Click;
            // 
            // btnLimpiar
            // 
            btnLimpiar.Location = new Point(154, 100);
            btnLimpiar.Name = "btnLimpiar";
            btnLimpiar.Size = new Size(130, 32);
            btnLimpiar.TabIndex = 4;
            btnLimpiar.Text = "Limpiar";
            btnLimpiar.UseVisualStyleBackColor = true;
            // 
            // grpConsultas
            // 
            grpConsultas.Controls.Add(txtBuscar);
            grpConsultas.Controls.Add(btnBuscar);
            grpConsultas.Controls.Add(cmbFiltro);
            grpConsultas.Controls.Add(btnResumen);
            grpConsultas.Controls.Add(btnCampeon);
            grpConsultas.Controls.Add(btnMeta);
            grpConsultas.Controls.Add(btnNiveles);
            grpConsultas.Controls.Add(btnTop3);
            grpConsultas.Controls.Add(btnPromedio);
            grpConsultas.Location = new Point(324, 12);
            grpConsultas.Name = "grpConsultas";
            grpConsultas.Size = new Size(356, 150);
            grpConsultas.TabIndex = 1;
            grpConsultas.TabStop = false;
            grpConsultas.Text = "Consultas";
            // 
            // txtBuscar
            // 
            txtBuscar.Location = new Point(16, 28);
            txtBuscar.Name = "txtBuscar";
            txtBuscar.PlaceholderText = "Buscar jugador";
            txtBuscar.Size = new Size(130, 23);
            txtBuscar.TabIndex = 0;
            // 
            // btnBuscar
            // 
            btnBuscar.Location = new Point(154, 26);
            btnBuscar.Name = "btnBuscar";
            btnBuscar.Size = new Size(80, 27);
            btnBuscar.TabIndex = 1;
            btnBuscar.Text = "Buscar";
            btnBuscar.UseVisualStyleBackColor = true;
            btnBuscar.Click += btnBuscar_Click;
            // 
            // cmbFiltro
            // 
            cmbFiltro.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbFiltro.FormattingEnabled = true;
            cmbFiltro.Location = new Point(242, 28);
            cmbFiltro.Name = "cmbFiltro";
            cmbFiltro.Size = new Size(98, 23);
            cmbFiltro.TabIndex = 2;
            cmbFiltro.SelectedIndexChanged += cmbFiltro_SelectedIndexChanged_1;
            // 
            // btnResumen
            // 
            btnResumen.Location = new Point(16, 66);
            btnResumen.Name = "btnResumen";
            btnResumen.Size = new Size(100, 32);
            btnResumen.TabIndex = 3;
            btnResumen.Text = "Resumen";
            btnResumen.UseVisualStyleBackColor = true;
            btnResumen.Click += btnResumen_Click;
            // 
            // btnCampeon
            // 
            btnCampeon.Location = new Point(124, 66);
            btnCampeon.Name = "btnCampeon";
            btnCampeon.Size = new Size(100, 32);
            btnCampeon.TabIndex = 4;
            btnCampeon.Text = "Campeón";
            btnCampeon.UseVisualStyleBackColor = true;
            btnCampeon.Click += btnCampeon_Click;
            // 
            // btnMeta
            // 
            btnMeta.Location = new Point(232, 66);
            btnMeta.Name = "btnMeta";
            btnMeta.Size = new Size(108, 32);
            btnMeta.TabIndex = 5;
            btnMeta.Text = "Meta 100 pts";
            btnMeta.UseVisualStyleBackColor = true;
            btnMeta.Click += btnMeta_Click;
            // 
            // btnNiveles
            // 
            btnNiveles.Location = new Point(16, 104);
            btnNiveles.Name = "btnNiveles";
            btnNiveles.Size = new Size(100, 32);
            btnNiveles.TabIndex = 6;
            btnNiveles.Text = "Por nivel";
            btnNiveles.UseVisualStyleBackColor = true;
            btnNiveles.Click += btnNiveles_Click;
            // 
            // btnTop3
            // 
            btnTop3.Location = new Point(124, 104);
            btnTop3.Name = "btnTop3";
            btnTop3.Size = new Size(100, 32);
            btnTop3.TabIndex = 7;
            btnTop3.Text = "Top 3";
            btnTop3.UseVisualStyleBackColor = true;
            btnTop3.Click += btnTop3_Click;
            // 
            // btnPromedio
            // 
            btnPromedio.Location = new Point(232, 104);
            btnPromedio.Name = "btnPromedio";
            btnPromedio.Size = new Size(108, 32);
            btnPromedio.TabIndex = 8;
            btnPromedio.Text = "Promedio";
            btnPromedio.UseVisualStyleBackColor = true;
            btnPromedio.Click += btnPromedio_Click;
            // 
            // lstJugadores
            // 
            lstJugadores.FormattingEnabled = true;
            lstJugadores.Location = new Point(12, 174);
            lstJugadores.Name = "lstJugadores";
            lstJugadores.Size = new Size(668, 199);
            lstJugadores.TabIndex = 2;
            // 
            // lblInfo
            // 
            lblInfo.AutoSize = true;
            lblInfo.Location = new Point(12, 386);
            lblInfo.Name = "lblInfo";
            lblInfo.Size = new Size(0, 15);
            lblInfo.TabIndex = 3;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(692, 420);
            Controls.Add(grpRegistrar);
            Controls.Add(grpConsultas);
            Controls.Add(lstJugadores);
            Controls.Add(lblInfo);
            Name = "Form1";
            Text = "Liga de Dominó";
            Load += Form1_Load_1;
            grpRegistrar.ResumeLayout(false);
            grpRegistrar.PerformLayout();
            grpConsultas.ResumeLayout(false);
            grpConsultas.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private GroupBox grpRegistrar;
        private TextBox txtNombre;
        private TextBox txtJugadas;
        private TextBox txtGanadas;
        private Button btnAgregar;
        private Button btnLimpiar;
        private GroupBox grpConsultas;
        private TextBox txtBuscar;
        private Button btnBuscar;
        private ComboBox cmbFiltro;
        private Button btnResumen;
        private Button btnCampeon;
        private Button btnMeta;
        private Button btnNiveles;
        private Button btnTop3;
        private Button btnPromedio;
        private ListBox lstJugadores;
        private Label lblInfo;
    }
}