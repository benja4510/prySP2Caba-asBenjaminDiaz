namespace WindowsFormsApp1
{
    partial class frmReservaDeCabañas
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
            this.gboTipoCabaña = new System.Windows.Forms.GroupBox();
            this.cmbTipo = new System.Windows.Forms.ComboBox();
            this.lblTipo = new System.Windows.Forms.Label();
            this.lblPersonas = new System.Windows.Forms.Label();
            this.cmbPersonas = new System.Windows.Forms.ComboBox();
            this.lblDías = new System.Windows.Forms.Label();
            this.txtDías = new System.Windows.Forms.TextBox();
            this.gboAdicionales = new System.Windows.Forms.GroupBox();
            this.chkCocina = new System.Windows.Forms.CheckBox();
            this.chkHeladera = new System.Windows.Forms.CheckBox();
            this.chkTelevisor = new System.Windows.Forms.CheckBox();
            this.gboFormas = new System.Windows.Forms.GroupBox();
            this.optEfectivo = new System.Windows.Forms.RadioButton();
            this.optTarjeta = new System.Windows.Forms.RadioButton();
            this.cmbTarjetas = new System.Windows.Forms.ComboBox();
            this.lblTarjetas = new System.Windows.Forms.Label();
            this.gboTitular = new System.Windows.Forms.GroupBox();
            this.txtNombre = new System.Windows.Forms.TextBox();
            this.txtTeléfonos = new System.Windows.Forms.TextBox();
            this.lblTeléfonos = new System.Windows.Forms.Label();
            this.lblNombre = new System.Windows.Forms.Label();
            this.btnAceptar = new System.Windows.Forms.Button();
            this.gboTipoCabaña.SuspendLayout();
            this.gboAdicionales.SuspendLayout();
            this.gboFormas.SuspendLayout();
            this.gboTitular.SuspendLayout();
            this.SuspendLayout();
            // 
            // gboTipoCabaña
            // 
            this.gboTipoCabaña.Controls.Add(this.txtDías);
            this.gboTipoCabaña.Controls.Add(this.lblDías);
            this.gboTipoCabaña.Controls.Add(this.cmbPersonas);
            this.gboTipoCabaña.Controls.Add(this.lblPersonas);
            this.gboTipoCabaña.Controls.Add(this.lblTipo);
            this.gboTipoCabaña.Controls.Add(this.cmbTipo);
            this.gboTipoCabaña.Location = new System.Drawing.Point(26, 12);
            this.gboTipoCabaña.Name = "gboTipoCabaña";
            this.gboTipoCabaña.Size = new System.Drawing.Size(515, 71);
            this.gboTipoCabaña.TabIndex = 0;
            this.gboTipoCabaña.TabStop = false;
            this.gboTipoCabaña.Text = "Tipo de Cabaña";
            // 
            // cmbTipo
            // 
            this.cmbTipo.FormattingEnabled = true;
            this.cmbTipo.Location = new System.Drawing.Point(76, 29);
            this.cmbTipo.Name = "cmbTipo";
            this.cmbTipo.Size = new System.Drawing.Size(134, 21);
            this.cmbTipo.TabIndex = 0;
            this.cmbTipo.SelectedIndexChanged += new System.EventHandler(this.cmbTipo_SelectedIndexChanged);
            // 
            // lblTipo
            // 
            this.lblTipo.AutoSize = true;
            this.lblTipo.Location = new System.Drawing.Point(42, 32);
            this.lblTipo.Name = "lblTipo";
            this.lblTipo.Size = new System.Drawing.Size(28, 13);
            this.lblTipo.TabIndex = 1;
            this.lblTipo.Text = "Tipo";
            // 
            // lblPersonas
            // 
            this.lblPersonas.AutoSize = true;
            this.lblPersonas.Location = new System.Drawing.Point(232, 34);
            this.lblPersonas.Name = "lblPersonas";
            this.lblPersonas.Size = new System.Drawing.Size(51, 13);
            this.lblPersonas.TabIndex = 2;
            this.lblPersonas.Text = "Personas";
            // 
            // cmbPersonas
            // 
            this.cmbPersonas.FormattingEnabled = true;
            this.cmbPersonas.Location = new System.Drawing.Point(289, 29);
            this.cmbPersonas.Name = "cmbPersonas";
            this.cmbPersonas.Size = new System.Drawing.Size(67, 21);
            this.cmbPersonas.TabIndex = 3;
            // 
            // lblDías
            // 
            this.lblDías.AutoSize = true;
            this.lblDías.Location = new System.Drawing.Point(389, 31);
            this.lblDías.Name = "lblDías";
            this.lblDías.Size = new System.Drawing.Size(30, 13);
            this.lblDías.TabIndex = 4;
            this.lblDías.Text = "Días";
            // 
            // txtDías
            // 
            this.txtDías.Location = new System.Drawing.Point(440, 30);
            this.txtDías.Name = "txtDías";
            this.txtDías.Size = new System.Drawing.Size(54, 20);
            this.txtDías.TabIndex = 5;
            this.txtDías.TextChanged += new System.EventHandler(this.txtDías_TextChanged);
            // 
            // gboAdicionales
            // 
            this.gboAdicionales.Controls.Add(this.chkTelevisor);
            this.gboAdicionales.Controls.Add(this.chkHeladera);
            this.gboAdicionales.Controls.Add(this.chkCocina);
            this.gboAdicionales.Location = new System.Drawing.Point(26, 120);
            this.gboAdicionales.Name = "gboAdicionales";
            this.gboAdicionales.Size = new System.Drawing.Size(169, 156);
            this.gboAdicionales.TabIndex = 1;
            this.gboAdicionales.TabStop = false;
            this.gboAdicionales.Text = "Adicionales";
            // 
            // chkCocina
            // 
            this.chkCocina.AutoSize = true;
            this.chkCocina.Location = new System.Drawing.Point(31, 35);
            this.chkCocina.Name = "chkCocina";
            this.chkCocina.Size = new System.Drawing.Size(59, 17);
            this.chkCocina.TabIndex = 0;
            this.chkCocina.Text = "Cocina";
            this.chkCocina.UseVisualStyleBackColor = true;
            // 
            // chkHeladera
            // 
            this.chkHeladera.AutoSize = true;
            this.chkHeladera.Location = new System.Drawing.Point(31, 77);
            this.chkHeladera.Name = "chkHeladera";
            this.chkHeladera.Size = new System.Drawing.Size(69, 17);
            this.chkHeladera.TabIndex = 1;
            this.chkHeladera.Text = "Heladera";
            this.chkHeladera.UseVisualStyleBackColor = true;
            // 
            // chkTelevisor
            // 
            this.chkTelevisor.AutoSize = true;
            this.chkTelevisor.Location = new System.Drawing.Point(31, 112);
            this.chkTelevisor.Name = "chkTelevisor";
            this.chkTelevisor.Size = new System.Drawing.Size(69, 17);
            this.chkTelevisor.TabIndex = 2;
            this.chkTelevisor.Text = "Televisor";
            this.chkTelevisor.UseVisualStyleBackColor = true;
            // 
            // gboFormas
            // 
            this.gboFormas.Controls.Add(this.lblTarjetas);
            this.gboFormas.Controls.Add(this.cmbTarjetas);
            this.gboFormas.Controls.Add(this.optTarjeta);
            this.gboFormas.Controls.Add(this.optEfectivo);
            this.gboFormas.Location = new System.Drawing.Point(225, 120);
            this.gboFormas.Name = "gboFormas";
            this.gboFormas.Size = new System.Drawing.Size(315, 155);
            this.gboFormas.TabIndex = 2;
            this.gboFormas.TabStop = false;
            this.gboFormas.Text = "Forma de Pago";
            // 
            // optEfectivo
            // 
            this.optEfectivo.AutoSize = true;
            this.optEfectivo.Location = new System.Drawing.Point(50, 36);
            this.optEfectivo.Name = "optEfectivo";
            this.optEfectivo.Size = new System.Drawing.Size(64, 17);
            this.optEfectivo.TabIndex = 0;
            this.optEfectivo.TabStop = true;
            this.optEfectivo.Text = "Efectivo";
            this.optEfectivo.UseVisualStyleBackColor = true;
            this.optEfectivo.CheckedChanged += new System.EventHandler(this.optEfectivo_CheckedChanged);
            // 
            // optTarjeta
            // 
            this.optTarjeta.AutoSize = true;
            this.optTarjeta.Location = new System.Drawing.Point(52, 73);
            this.optTarjeta.Name = "optTarjeta";
            this.optTarjeta.Size = new System.Drawing.Size(58, 17);
            this.optTarjeta.TabIndex = 1;
            this.optTarjeta.TabStop = true;
            this.optTarjeta.Text = "Tarjeta";
            this.optTarjeta.UseVisualStyleBackColor = true;
            this.optTarjeta.CheckedChanged += new System.EventHandler(this.optTarjeta_CheckedChanged);
            // 
            // cmbTarjetas
            // 
            this.cmbTarjetas.FormattingEnabled = true;
            this.cmbTarjetas.Location = new System.Drawing.Point(174, 98);
            this.cmbTarjetas.Name = "cmbTarjetas";
            this.cmbTarjetas.Size = new System.Drawing.Size(121, 21);
            this.cmbTarjetas.TabIndex = 3;
            // 
            // lblTarjetas
            // 
            this.lblTarjetas.AutoSize = true;
            this.lblTarjetas.Location = new System.Drawing.Point(171, 73);
            this.lblTarjetas.Name = "lblTarjetas";
            this.lblTarjetas.Size = new System.Drawing.Size(45, 13);
            this.lblTarjetas.TabIndex = 4;
            this.lblTarjetas.Text = "Tarjetas";
            // 
            // gboTitular
            // 
            this.gboTitular.Controls.Add(this.lblNombre);
            this.gboTitular.Controls.Add(this.lblTeléfonos);
            this.gboTitular.Controls.Add(this.txtTeléfonos);
            this.gboTitular.Controls.Add(this.txtNombre);
            this.gboTitular.Location = new System.Drawing.Point(27, 282);
            this.gboTitular.Name = "gboTitular";
            this.gboTitular.Size = new System.Drawing.Size(514, 116);
            this.gboTitular.TabIndex = 3;
            this.gboTitular.TabStop = false;
            this.gboTitular.Text = "Titular de la Reserva";
            // 
            // txtNombre
            // 
            this.txtNombre.Location = new System.Drawing.Point(104, 37);
            this.txtNombre.Name = "txtNombre";
            this.txtNombre.Size = new System.Drawing.Size(340, 20);
            this.txtNombre.TabIndex = 0;
            this.txtNombre.TextChanged += new System.EventHandler(this.txtNombre_TextChanged);
            // 
            // txtTeléfonos
            // 
            this.txtTeléfonos.Location = new System.Drawing.Point(104, 75);
            this.txtTeléfonos.Name = "txtTeléfonos";
            this.txtTeléfonos.Size = new System.Drawing.Size(340, 20);
            this.txtTeléfonos.TabIndex = 1;
            this.txtTeléfonos.TextChanged += new System.EventHandler(this.txtTeléfonos_TextChanged);
            // 
            // lblTeléfonos
            // 
            this.lblTeléfonos.AutoSize = true;
            this.lblTeléfonos.Location = new System.Drawing.Point(21, 82);
            this.lblTeléfonos.Name = "lblTeléfonos";
            this.lblTeléfonos.Size = new System.Drawing.Size(54, 13);
            this.lblTeléfonos.TabIndex = 2;
            this.lblTeléfonos.Text = "Teléfonos";
            // 
            // lblNombre
            // 
            this.lblNombre.AutoSize = true;
            this.lblNombre.Location = new System.Drawing.Point(21, 40);
            this.lblNombre.Name = "lblNombre";
            this.lblNombre.Size = new System.Drawing.Size(44, 13);
            this.lblNombre.TabIndex = 3;
            this.lblNombre.Text = "Nombre";
            // 
            // btnAceptar
            // 
            this.btnAceptar.Location = new System.Drawing.Point(418, 404);
            this.btnAceptar.Name = "btnAceptar";
            this.btnAceptar.Size = new System.Drawing.Size(78, 34);
            this.btnAceptar.TabIndex = 4;
            this.btnAceptar.Text = "Aceptar";
            this.btnAceptar.UseVisualStyleBackColor = true;
            this.btnAceptar.Click += new System.EventHandler(this.btnAceptar_Click);
            // 
            // frmReservaDeCabañas
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(549, 450);
            this.Controls.Add(this.btnAceptar);
            this.Controls.Add(this.gboTitular);
            this.Controls.Add(this.gboFormas);
            this.Controls.Add(this.gboAdicionales);
            this.Controls.Add(this.gboTipoCabaña);
            this.Name = "frmReservaDeCabañas";
            this.Text = "Reserva de Cabañas";
            this.Load += new System.EventHandler(this.frmReservaDeCabañas_Load);
            this.gboTipoCabaña.ResumeLayout(false);
            this.gboTipoCabaña.PerformLayout();
            this.gboAdicionales.ResumeLayout(false);
            this.gboAdicionales.PerformLayout();
            this.gboFormas.ResumeLayout(false);
            this.gboFormas.PerformLayout();
            this.gboTitular.ResumeLayout(false);
            this.gboTitular.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.GroupBox gboTipoCabaña;
        private System.Windows.Forms.Label lblTipo;
        private System.Windows.Forms.ComboBox cmbTipo;
        private System.Windows.Forms.TextBox txtDías;
        private System.Windows.Forms.Label lblDías;
        private System.Windows.Forms.ComboBox cmbPersonas;
        private System.Windows.Forms.Label lblPersonas;
        private System.Windows.Forms.GroupBox gboAdicionales;
        private System.Windows.Forms.CheckBox chkTelevisor;
        private System.Windows.Forms.CheckBox chkHeladera;
        private System.Windows.Forms.CheckBox chkCocina;
        private System.Windows.Forms.GroupBox gboFormas;
        private System.Windows.Forms.Label lblTarjetas;
        private System.Windows.Forms.ComboBox cmbTarjetas;
        private System.Windows.Forms.RadioButton optTarjeta;
        private System.Windows.Forms.RadioButton optEfectivo;
        private System.Windows.Forms.GroupBox gboTitular;
        private System.Windows.Forms.Label lblNombre;
        private System.Windows.Forms.Label lblTeléfonos;
        private System.Windows.Forms.TextBox txtTeléfonos;
        private System.Windows.Forms.TextBox txtNombre;
        private System.Windows.Forms.Button btnAceptar;
    }
}

