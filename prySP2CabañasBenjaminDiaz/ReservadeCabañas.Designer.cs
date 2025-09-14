namespace prySP2CabañasBenjaminDiaz
{
    partial class frmReservadeCabañas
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
            this.gboTipodecabaña = new System.Windows.Forms.GroupBox();
            this.cboAdicionales = new System.Windows.Forms.GroupBox();
            this.cmbTipo = new System.Windows.Forms.ComboBox();
            this.cmbPersonas = new System.Windows.Forms.ComboBox();
            this.lblTipo = new System.Windows.Forms.Label();
            this.lblPersonas = new System.Windows.Forms.Label();
            this.lblDías = new System.Windows.Forms.Label();
            this.txtDías = new System.Windows.Forms.TextBox();
            this.chkCocina = new System.Windows.Forms.CheckBox();
            this.chkHeladera = new System.Windows.Forms.CheckBox();
            this.chkTélevisor = new System.Windows.Forms.CheckBox();
            this.gboForma = new System.Windows.Forms.GroupBox();
            this.optEfectivo = new System.Windows.Forms.RadioButton();
            this.optTarjeta = new System.Windows.Forms.RadioButton();
            this.cmbTarjeta = new System.Windows.Forms.ComboBox();
            this.lblTarjetas = new System.Windows.Forms.Label();
            this.gboTitular = new System.Windows.Forms.GroupBox();
            this.label1 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.txtNombre = new System.Windows.Forms.TextBox();
            this.txtTélefonos = new System.Windows.Forms.TextBox();
            this.btnAceptar = new System.Windows.Forms.Button();
            this.gboTipodecabaña.SuspendLayout();
            this.cboAdicionales.SuspendLayout();
            this.gboForma.SuspendLayout();
            this.gboTitular.SuspendLayout();
            this.SuspendLayout();
            // 
            // gboTipodecabaña
            // 
            this.gboTipodecabaña.Controls.Add(this.txtDías);
            this.gboTipodecabaña.Controls.Add(this.lblDías);
            this.gboTipodecabaña.Controls.Add(this.lblPersonas);
            this.gboTipodecabaña.Controls.Add(this.lblTipo);
            this.gboTipodecabaña.Controls.Add(this.cmbPersonas);
            this.gboTipodecabaña.Controls.Add(this.cmbTipo);
            this.gboTipodecabaña.Location = new System.Drawing.Point(27, 21);
            this.gboTipodecabaña.Name = "gboTipodecabaña";
            this.gboTipodecabaña.Size = new System.Drawing.Size(455, 105);
            this.gboTipodecabaña.TabIndex = 0;
            this.gboTipodecabaña.TabStop = false;
            this.gboTipodecabaña.Text = "Tipo de Cabaña";
            // 
            // cboAdicionales
            // 
            this.cboAdicionales.Controls.Add(this.chkTélevisor);
            this.cboAdicionales.Controls.Add(this.chkHeladera);
            this.cboAdicionales.Controls.Add(this.chkCocina);
            this.cboAdicionales.Location = new System.Drawing.Point(27, 145);
            this.cboAdicionales.Name = "cboAdicionales";
            this.cboAdicionales.Size = new System.Drawing.Size(155, 136);
            this.cboAdicionales.TabIndex = 1;
            this.cboAdicionales.TabStop = false;
            this.cboAdicionales.Text = "Adicionales";
            // 
            // cmbTipo
            // 
            this.cmbTipo.FormattingEnabled = true;
            this.cmbTipo.Location = new System.Drawing.Point(71, 44);
            this.cmbTipo.Name = "cmbTipo";
            this.cmbTipo.Size = new System.Drawing.Size(84, 21);
            this.cmbTipo.TabIndex = 0;
            this.cmbTipo.SelectedIndexChanged += new System.EventHandler(this.cmbTipo_SelectedIndexChanged);
            // 
            // cmbPersonas
            // 
            this.cmbPersonas.FormattingEnabled = true;
            this.cmbPersonas.Location = new System.Drawing.Point(234, 44);
            this.cmbPersonas.Name = "cmbPersonas";
            this.cmbPersonas.Size = new System.Drawing.Size(98, 21);
            this.cmbPersonas.TabIndex = 1;
            // 
            // lblTipo
            // 
            this.lblTipo.AutoSize = true;
            this.lblTipo.Location = new System.Drawing.Point(22, 47);
            this.lblTipo.Name = "lblTipo";
            this.lblTipo.Size = new System.Drawing.Size(28, 13);
            this.lblTipo.TabIndex = 2;
            this.lblTipo.Text = "Tipo";
            // 
            // lblPersonas
            // 
            this.lblPersonas.AutoSize = true;
            this.lblPersonas.Location = new System.Drawing.Point(177, 47);
            this.lblPersonas.Name = "lblPersonas";
            this.lblPersonas.Size = new System.Drawing.Size(51, 13);
            this.lblPersonas.TabIndex = 3;
            this.lblPersonas.Text = "Personas";
            // 
            // lblDías
            // 
            this.lblDías.AutoSize = true;
            this.lblDías.Location = new System.Drawing.Point(338, 47);
            this.lblDías.Name = "lblDías";
            this.lblDías.Size = new System.Drawing.Size(30, 13);
            this.lblDías.TabIndex = 4;
            this.lblDías.Text = "Días";
            // 
            // txtDías
            // 
            this.txtDías.Location = new System.Drawing.Point(374, 45);
            this.txtDías.Name = "txtDías";
            this.txtDías.Size = new System.Drawing.Size(48, 20);
            this.txtDías.TabIndex = 5;
            this.txtDías.TextChanged += new System.EventHandler(this.txtDías_TextChanged);
            // 
            // chkCocina
            // 
            this.chkCocina.AutoSize = true;
            this.chkCocina.Location = new System.Drawing.Point(25, 30);
            this.chkCocina.Name = "chkCocina";
            this.chkCocina.Size = new System.Drawing.Size(59, 17);
            this.chkCocina.TabIndex = 0;
            this.chkCocina.Text = "Cocina";
            this.chkCocina.UseVisualStyleBackColor = true;
            // 
            // chkHeladera
            // 
            this.chkHeladera.AutoSize = true;
            this.chkHeladera.Location = new System.Drawing.Point(25, 63);
            this.chkHeladera.Name = "chkHeladera";
            this.chkHeladera.Size = new System.Drawing.Size(69, 17);
            this.chkHeladera.TabIndex = 1;
            this.chkHeladera.Text = "Heladera";
            this.chkHeladera.UseVisualStyleBackColor = true;
            // 
            // chkTélevisor
            // 
            this.chkTélevisor.AutoSize = true;
            this.chkTélevisor.Location = new System.Drawing.Point(25, 95);
            this.chkTélevisor.Name = "chkTélevisor";
            this.chkTélevisor.Size = new System.Drawing.Size(69, 17);
            this.chkTélevisor.TabIndex = 2;
            this.chkTélevisor.Text = "Télevisor";
            this.chkTélevisor.UseVisualStyleBackColor = true;
            // 
            // gboForma
            // 
            this.gboForma.Controls.Add(this.lblTarjetas);
            this.gboForma.Controls.Add(this.cmbTarjeta);
            this.gboForma.Controls.Add(this.optTarjeta);
            this.gboForma.Controls.Add(this.optEfectivo);
            this.gboForma.Location = new System.Drawing.Point(207, 146);
            this.gboForma.Name = "gboForma";
            this.gboForma.Size = new System.Drawing.Size(275, 135);
            this.gboForma.TabIndex = 2;
            this.gboForma.TabStop = false;
            this.gboForma.Text = "Forma de Pago";
            // 
            // optEfectivo
            // 
            this.optEfectivo.AutoSize = true;
            this.optEfectivo.Location = new System.Drawing.Point(45, 42);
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
            this.optTarjeta.Location = new System.Drawing.Point(47, 78);
            this.optTarjeta.Name = "optTarjeta";
            this.optTarjeta.Size = new System.Drawing.Size(58, 17);
            this.optTarjeta.TabIndex = 1;
            this.optTarjeta.TabStop = true;
            this.optTarjeta.Text = "Tarjeta";
            this.optTarjeta.UseVisualStyleBackColor = true;
            this.optTarjeta.CheckedChanged += new System.EventHandler(this.optTarjeta_CheckedChanged);
            // 
            // cmbTarjeta
            // 
            this.cmbTarjeta.FormattingEnabled = true;
            this.cmbTarjeta.Location = new System.Drawing.Point(183, 69);
            this.cmbTarjeta.Name = "cmbTarjeta";
            this.cmbTarjeta.Size = new System.Drawing.Size(76, 21);
            this.cmbTarjeta.TabIndex = 2;
            // 
            // lblTarjetas
            // 
            this.lblTarjetas.AutoSize = true;
            this.lblTarjetas.Location = new System.Drawing.Point(182, 45);
            this.lblTarjetas.Name = "lblTarjetas";
            this.lblTarjetas.Size = new System.Drawing.Size(45, 13);
            this.lblTarjetas.TabIndex = 3;
            this.lblTarjetas.Text = "Tarjetas";
            // 
            // gboTitular
            // 
            this.gboTitular.Controls.Add(this.txtTélefonos);
            this.gboTitular.Controls.Add(this.txtNombre);
            this.gboTitular.Controls.Add(this.label2);
            this.gboTitular.Controls.Add(this.label1);
            this.gboTitular.Location = new System.Drawing.Point(32, 304);
            this.gboTitular.Name = "gboTitular";
            this.gboTitular.Size = new System.Drawing.Size(449, 99);
            this.gboTitular.TabIndex = 3;
            this.gboTitular.TabStop = false;
            this.gboTitular.Text = "Titular de la Reserva";
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(33, 39);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(44, 13);
            this.label1.TabIndex = 0;
            this.label1.Text = "Nombre";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(33, 68);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(54, 13);
            this.label2.TabIndex = 1;
            this.label2.Text = "Télefonos";
            // 
            // txtNombre
            // 
            this.txtNombre.Location = new System.Drawing.Point(128, 36);
            this.txtNombre.Name = "txtNombre";
            this.txtNombre.Size = new System.Drawing.Size(274, 20);
            this.txtNombre.TabIndex = 2;
            this.txtNombre.TextChanged += new System.EventHandler(this.txtNombre_TextChanged);
            // 
            // txtTélefonos
            // 
            this.txtTélefonos.Location = new System.Drawing.Point(128, 68);
            this.txtTélefonos.Name = "txtTélefonos";
            this.txtTélefonos.Size = new System.Drawing.Size(274, 20);
            this.txtTélefonos.TabIndex = 3;
            this.txtTélefonos.TextChanged += new System.EventHandler(this.txtTélefonos_TextChanged);
            // 
            // btnAceptar
            // 
            this.btnAceptar.Location = new System.Drawing.Point(351, 415);
            this.btnAceptar.Name = "btnAceptar";
            this.btnAceptar.Size = new System.Drawing.Size(82, 28);
            this.btnAceptar.TabIndex = 4;
            this.btnAceptar.Text = "Aceptar";
            this.btnAceptar.UseVisualStyleBackColor = true;
            this.btnAceptar.Click += new System.EventHandler(this.btnAceptar_Click);
            // 
            // frmReservadeCabañas
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(495, 450);
            this.Controls.Add(this.btnAceptar);
            this.Controls.Add(this.gboTitular);
            this.Controls.Add(this.gboForma);
            this.Controls.Add(this.cboAdicionales);
            this.Controls.Add(this.gboTipodecabaña);
            this.Name = "frmReservadeCabañas";
            this.Text = "Reserva de Cabañas";
            this.Load += new System.EventHandler(this.frmReservadeCabañas_Load);
            this.gboTipodecabaña.ResumeLayout(false);
            this.gboTipodecabaña.PerformLayout();
            this.cboAdicionales.ResumeLayout(false);
            this.cboAdicionales.PerformLayout();
            this.gboForma.ResumeLayout(false);
            this.gboForma.PerformLayout();
            this.gboTitular.ResumeLayout(false);
            this.gboTitular.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.GroupBox gboTipodecabaña;
        private System.Windows.Forms.GroupBox cboAdicionales;
        private System.Windows.Forms.ComboBox cmbTipo;
        private System.Windows.Forms.TextBox txtDías;
        private System.Windows.Forms.Label lblDías;
        private System.Windows.Forms.Label lblPersonas;
        private System.Windows.Forms.Label lblTipo;
        private System.Windows.Forms.ComboBox cmbPersonas;
        private System.Windows.Forms.CheckBox chkTélevisor;
        private System.Windows.Forms.CheckBox chkHeladera;
        private System.Windows.Forms.CheckBox chkCocina;
        private System.Windows.Forms.GroupBox gboForma;
        private System.Windows.Forms.ComboBox cmbTarjeta;
        private System.Windows.Forms.RadioButton optTarjeta;
        private System.Windows.Forms.RadioButton optEfectivo;
        private System.Windows.Forms.Label lblTarjetas;
        private System.Windows.Forms.GroupBox gboTitular;
        private System.Windows.Forms.TextBox txtTélefonos;
        private System.Windows.Forms.TextBox txtNombre;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Button btnAceptar;
    }
}

