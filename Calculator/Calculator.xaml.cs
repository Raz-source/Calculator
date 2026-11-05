namespace Calculator;

public partial class Calculator : ContentPage
{
	public Calculator()
	{
		InitializeComponent();
	}
     private int num1;
    private void Num_Clicked(object sender, EventArgs e)
    {
        Button dig = (Button)sender;
        int intDig = int.Parse(dig.Text);

        if (Equation.Text == "0")
        {
            Equation.Text = dig.ToString();
        }
        else
        {
            num1 *= 10;
            num1 += intDig; 

        }
        Equation.Text += dig.Text;
    }

    private void Func_Clicked(object sender, EventArgs e)
    {
        Button func = (Button)sender;
    }

    private void Clear(object sender, EventArgs e)
    {

    }

    private void Eq(object sender, EventArgs e)
    {

    }
}