namespace Calculator;

public partial class Calculator : ContentPage
{
    public Calculator()
    {
        InitializeComponent();
    }
    List<float> nums = new List<float>();
    List<string> func = new List<string>();
    private int result;
    bool HasBeenDone = false;
    int num = 0;
    bool LastClickisFunc = false;
    private void Num_Clicked(object sender, EventArgs e)
    {
        if (HasBeenDone)
        {
            HasBeenDone = false;
            List<float> nums = new List<float>();
            List<string> func = new List<string>();
        }
        LastClickisFunc = false;
        Button dig = (Button)sender;
        num = num * 10 + int.Parse(dig.Text);
        Equation.Text += num;

    }

    private void Func_Clicked(object sender, EventArgs e)
    {
        if (!LastClickisFunc && Equation.Text != "")
        {
            Button gotten = (Button)sender;
            string smth = gotten.ToString();
            LastClickisFunc = true;
            Equation.Text += smth;
            func.Add(smth);
            nums.Add(num);
        }
        return;

    }

    private void Clear(object sender, EventArgs e)
    {
        Button Ca = (Button)sender;


    }

    private void Eq(object sender, EventArgs e)
    {
        Button eq = (Button)sender;
        if (!LastClickisFunc && Equation.Text != "")
        {
            
        }
        Equation.Text = result.ToString();

    }
}