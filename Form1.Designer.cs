namespace CalculadoraQuatroOperacoes;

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
        lblTitulo = new Label();
        lblPrimeiroNumero = new Label();
        lblSegundoNumero = new Label();
        txtPrimeiroNumero = new TextBox();
        txtSegundoNumero = new TextBox();
        btnSomar = new Button();
        btnSubtrair = new Button();
        btnMultiplicar = new Button();
        btnDividir = new Button();
        lblResultado = new Label();
        SuspendLayout();
        // 
        // lblTitulo
        // 
        lblTitulo.AutoSize = true;
        lblTitulo.Font = new Font("Segoe UI", 18F, FontStyle.Bold);
        lblTitulo.Location = new Point(70, 30);
        lblTitulo.Name = "lblTitulo";
        lblTitulo.Size = new Size(265, 32);
        lblTitulo.TabIndex = 0;
        lblTitulo.Text = "Calculadora Básica";
        // 
        // lblPrimeiroNumero
        // 
        lblPrimeiroNumero.AutoSize = true;
        lblPrimeiroNumero.Location = new Point(70, 95);
        lblPrimeiroNumero.Name = "lblPrimeiroNumero";
        lblPrimeiroNumero.Size = new Size(101, 15);
        lblPrimeiroNumero.TabIndex = 1;
        lblPrimeiroNumero.Text = "Primeiro número:";
        // 
        // lblSegundoNumero
        // 
        lblSegundoNumero.AutoSize = true;
        lblSegundoNumero.Location = new Point(70, 150);
        lblSegundoNumero.Name = "lblSegundoNumero";
        lblSegundoNumero.Size = new Size(105, 15);
        lblSegundoNumero.TabIndex = 3;
        lblSegundoNumero.Text = "Segundo número:";
        // 
        // txtPrimeiroNumero
        // 
        txtPrimeiroNumero.Location = new Point(70, 115);
        txtPrimeiroNumero.Name = "txtPrimeiroNumero";
        txtPrimeiroNumero.Size = new Size(265, 23);
        txtPrimeiroNumero.TabIndex = 2;
        // 
        // txtSegundoNumero
        // 
        txtSegundoNumero.Location = new Point(70, 170);
        txtSegundoNumero.Name = "txtSegundoNumero";
        txtSegundoNumero.Size = new Size(265, 23);
        txtSegundoNumero.TabIndex = 4;
        // 
        // btnSomar
        // 
        btnSomar.Location = new Point(70, 220);
        btnSomar.Name = "btnSomar";
        btnSomar.Size = new Size(60, 38);
        btnSomar.TabIndex = 5;
        btnSomar.Text = "+";
        btnSomar.UseVisualStyleBackColor = true;
        btnSomar.Click += BtnSomar_Click;
        // 
        // btnSubtrair
        // 
        btnSubtrair.Location = new Point(145, 220);
        btnSubtrair.Name = "btnSubtrair";
        btnSubtrair.Size = new Size(60, 38);
        btnSubtrair.TabIndex = 6;
        btnSubtrair.Text = "-";
        btnSubtrair.UseVisualStyleBackColor = true;
        btnSubtrair.Click += BtnSubtrair_Click;
        // 
        // btnMultiplicar
        // 
        btnMultiplicar.Location = new Point(220, 220);
        btnMultiplicar.Name = "btnMultiplicar";
        btnMultiplicar.Size = new Size(60, 38);
        btnMultiplicar.TabIndex = 7;
        btnMultiplicar.Text = "x";
        btnMultiplicar.UseVisualStyleBackColor = true;
        btnMultiplicar.Click += BtnMultiplicar_Click;
        // 
        // btnDividir
        // 
        btnDividir.Location = new Point(295, 220);
        btnDividir.Name = "btnDividir";
        btnDividir.Size = new Size(60, 38);
        btnDividir.TabIndex = 8;
        btnDividir.Text = "/";
        btnDividir.UseVisualStyleBackColor = true;
        btnDividir.Click += BtnDividir_Click;
        // 
        // lblResultado
        // 
        lblResultado.BorderStyle = BorderStyle.FixedSingle;
        lblResultado.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
        lblResultado.Location = new Point(70, 290);
        lblResultado.Name = "lblResultado";
        lblResultado.Size = new Size(400, 55);
        lblResultado.TabIndex = 9;
        lblResultado.Text = "Informe os números e escolha uma operação.";
        lblResultado.TextAlign = ContentAlignment.MiddleCenter;
        // 
        // Form1
        // 
        AutoScaleMode = AutoScaleMode.Font;
        ClientSize = new Size(540, 390);
        Controls.Add(lblResultado);
        Controls.Add(btnDividir);
        Controls.Add(btnMultiplicar);
        Controls.Add(btnSubtrair);
        Controls.Add(btnSomar);
        Controls.Add(txtSegundoNumero);
        Controls.Add(txtPrimeiroNumero);
        Controls.Add(lblSegundoNumero);
        Controls.Add(lblPrimeiroNumero);
        Controls.Add(lblTitulo);
        FormBorderStyle = FormBorderStyle.FixedSingle;
        MaximizeBox = false;
        Name = "Form1";
        StartPosition = FormStartPosition.CenterScreen;
        Text = "Calculadora de Quatro Operações";
        ResumeLayout(false);
        PerformLayout();
    }

    #endregion

    private Label lblTitulo;
    private Label lblPrimeiroNumero;
    private Label lblSegundoNumero;
    private TextBox txtPrimeiroNumero;
    private TextBox txtSegundoNumero;
    private Button btnSomar;
    private Button btnSubtrair;
    private Button btnMultiplicar;
    private Button btnDividir;
    private Label lblResultado;
}
