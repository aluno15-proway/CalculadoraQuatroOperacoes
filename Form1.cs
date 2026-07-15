namespace CalculadoraQuatroOperacoes;

public partial class Form1 : Form
{
    public Form1()
    {
        InitializeComponent();
    }

    private void Calcular(decimal resultado, string operacao, decimal primeiroNumero, decimal segundoNumero)
    {
        lblResultado.Text = $"{primeiroNumero:N2} {operacao} {segundoNumero:N2} = {resultado:N2}";
        lblResultado.ForeColor = Color.FromArgb(25, 75, 130);
    }

    private bool TentarLerNumeros(out decimal primeiroNumero, out decimal segundoNumero)
    {
        if (!decimal.TryParse(txtPrimeiroNumero.Text, out primeiroNumero) ||
            !decimal.TryParse(txtSegundoNumero.Text, out segundoNumero))
        {
            lblResultado.Text = "Informe dois números válidos.";
            lblResultado.ForeColor = Color.Firebrick;
            segundoNumero = 0;
            return false;
        }

        return true;
    }

    private void BtnSomar_Click(object? sender, EventArgs e)
    {
        if (TentarLerNumeros(out var primeiroNumero, out var segundoNumero))
        {
            Calcular(primeiroNumero + segundoNumero, "+", primeiroNumero, segundoNumero);
        }
    }

    private void BtnSubtrair_Click(object? sender, EventArgs e)
    {
        if (TentarLerNumeros(out var primeiroNumero, out var segundoNumero))
        {
            Calcular(primeiroNumero - segundoNumero, "-", primeiroNumero, segundoNumero);
        }
    }

    private void BtnMultiplicar_Click(object? sender, EventArgs e)
    {
        if (TentarLerNumeros(out var primeiroNumero, out var segundoNumero))
        {
            Calcular(primeiroNumero * segundoNumero, "x", primeiroNumero, segundoNumero);
        }
    }

    private void BtnDividir_Click(object? sender, EventArgs e)
    {
        if (!TentarLerNumeros(out var primeiroNumero, out var segundoNumero))
        {
            return;
        }

        if (segundoNumero == 0)
        {
            lblResultado.Text = "Não é possível dividir por zero.";
            lblResultado.ForeColor = Color.Firebrick;
            return;
        }

        Calcular(primeiroNumero / segundoNumero, "/", primeiroNumero, segundoNumero);
    }
}
