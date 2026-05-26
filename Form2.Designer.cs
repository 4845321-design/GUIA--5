namespace GUIA5_4845321
{
    partial class Form2
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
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
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            btnEliminarC = new Button();
            btnVolverC = new Button();
            btnLimpiairC = new Button();
            label2 = new Label();
            btnIngresarC = new Button();
            txtCliente = new TextBox();
            label1 = new Label();
            SuspendLayout();
            // 
            // btnEliminarC
            // 
            btnEliminarC.Location = new Point(238, 230);
            btnEliminarC.Name = "btnEliminarC";
            btnEliminarC.Size = new Size(75, 23);
            btnEliminarC.TabIndex = 20;
            btnEliminarC.Text = "Eliminar";
            btnEliminarC.UseVisualStyleBackColor = true;
            // 
            // btnVolverC
            // 
            btnVolverC.Location = new Point(371, 230);
            btnVolverC.Name = "btnVolverC";
            btnVolverC.Size = new Size(75, 23);
            btnVolverC.TabIndex = 19;
            btnVolverC.Text = "Volver";
            btnVolverC.UseVisualStyleBackColor = true;
            // 
            // btnLimpiairC
            // 
            btnLimpiairC.Location = new Point(131, 230);
            btnLimpiairC.Name = "btnLimpiairC";
            btnLimpiairC.Size = new Size(75, 23);
            btnLimpiairC.TabIndex = 18;
            btnLimpiairC.Text = "Limpiar";
            btnLimpiairC.UseVisualStyleBackColor = true;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label2.Location = new Point(63, 123);
            label2.Name = "label2";
            label2.Size = new Size(71, 21);
            label2.TabIndex = 17;
            label2.Text = "Nombre:";
            // 
            // btnIngresarC
            // 
            btnIngresarC.Location = new Point(21, 230);
            btnIngresarC.Name = "btnIngresarC";
            btnIngresarC.Size = new Size(75, 23);
            btnIngresarC.TabIndex = 16;
            btnIngresarC.Text = "Ingresar";
            btnIngresarC.UseVisualStyleBackColor = true;
            // 
            // txtCliente
            // 
            txtCliente.Location = new Point(179, 125);
            txtCliente.Name = "txtCliente";
            txtCliente.Size = new Size(227, 23);
            txtCliente.TabIndex = 15;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 15.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.Location = new Point(179, 9);
            label1.Name = "label1";
            label1.Size = new Size(90, 30);
            label1.TabIndex = 14;
            label1.Text = "Clientes";
            // 
            // Form2
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(487, 281);
            Controls.Add(btnEliminarC);
            Controls.Add(btnVolverC);
            Controls.Add(btnLimpiairC);
            Controls.Add(label2);
            Controls.Add(btnIngresarC);
            Controls.Add(txtCliente);
            Controls.Add(label1);
            Name = "Form2";
            Text = "Form2";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Button btnEliminarC;
        private Button btnVolverC;
        private Button btnLimpiairC;
        private Label label2;
        private Button btnIngresarC;
        private TextBox txtCliente;
        private Label label1;
    }
}