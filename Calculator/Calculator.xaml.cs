namespace Calculator;

public partial class Calculator : ContentPage
{
    public Calculator()
    {
        InitializeComponent();
    }
    List<float> nums = new List<float>();
    List<string> func = new List<string>();
    private float result;
    bool HasBeenDone = false;
    int num = 0;
    bool LastClickisFunc = false;
    private void Num_Clicked(object sender, EventArgs e)
    {
        if (HasBeenDone)
        {
            HasBeenDone = false;
            nums.Clear();
            func.Clear();
            num = 0;
            Equation.Text = "";
        }
        
        LastClickisFunc = false;
        Button dig = (Button)sender;
        int Dig = int.Parse(dig.Text);
        num = (num * 10) + Dig;
        Equation.Text += Dig.ToString();

    }

    private void Func_Clicked(object sender, EventArgs e)
    {
        if (!LastClickisFunc && Equation.Text != "")
        {
            Button button = (Button)sender;
            string smth = button.Text;
            LastClickisFunc = true;
            Equation.Text += smth;
            func.Add(smth);
            nums.Add(num);
            num = 0;

        }
        return;

    }

    private void Clear(object sender, EventArgs e)
    {
        Button Ca = (Button)sender;
        Equation.Text = "";
        nums.Clear();
        func.Clear();
        HasBeenDone = false;
        LastClickisFunc = false;
        num = 0;

    }

    private void Eq(object sender, EventArgs e)
    {
        Button eq = (Button)sender;
        if (!LastClickisFunc && Equation.Text != "")
        {
      
            nums.Add(num);
    
            int i = 0;
            while(i < func.Count)
            {
                if (func[i] == "*")
                {
                    nums[i] = (nums[i] * nums[i + 1]);
                    func.RemoveAt(i);
                    nums.RemoveAt(i+1);
                }
                else if (func[i] == "/")
                {
                    nums[i] =(nums[i] / nums[i + 1]);
                    nums.RemoveAt(i + 1);
                    func.RemoveAt(i);
                }
                else
                {
                    i++;
                }
                    
            }
            int j = 0;
            while(j < func.Count)
            {
                if (func[j] == "+")
                {
                    nums[j] = (nums[j] + nums[j + 1]);
                    nums.RemoveAt(j + 1);
                    func.RemoveAt(j);
                }
                else if (func[j] == "-")
                {
                    nums[j] = (nums[j] - nums[j + 1]);
                    nums.RemoveAt(j + 1);
                    func.RemoveAt(j);
                }
                else
                    j++;
            }
            result = nums[0];




            // prepare to next eq
            HasBeenDone = true;


        }
        Equation.Text = result.ToString();

    }
}