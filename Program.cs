using System;

class Calculator
{
    private double _memory;
    private double _current;
    private bool _newInput = true;

    public void ProcessInput(string input)
    {
        if (double.TryParse(input, out double digit))
        {
            _current = _newInput ? digit : _current * 10 + digit;
            _newInput = false;
            return;
        }

        _newInput = true;
        
        switch (input)
        {
            case "+": case "-": case "*": case "/": 
                break;
                
            case "=":
                break;
                
            case "C":
                _current = _memory = 0;
                break;
                
            case "CE":
                _current = 0;
                break;
                
            case "±":
                _current = -_current;
                break;
                
            case "%":
                _current /= 100;
                break;
                
            case "1/x":
                if (_current == 0) throw new Exception("Деление на ноль");
                _current = 1 / _current;
                break;
                
            case "x²":
                _current *= _current;
                break;
                
            case "√":
                if (_current < 0) throw new Exception("Корень из отрицательного");
                _current = Math.Sqrt(_current);
                break;
                
            case "M+":
                _memory += _current;
                break;
                
            case "M-":
                _memory -= _current;
                break;
                
            case "MR":
                _current = _memory;
                break;
                
            case "MC":
                _memory = 0;
                break;
        }
    }

    public double GetCurrent() => _current;
    public double GetMemory() => _memory;
}

class Program
{
    static void Main()
    {
        var calc = new Calculator();
        
        while (true)
        {
            Console.Write($"{calc.GetCurrent()} > ");
            string input = Console.ReadLine();
            
            if (input == "exit") break;
            
            try
            {
                calc.ProcessInput(input);
            }
            catch (Exception e)
            {
                Console.WriteLine($"Ошибка: {e.Message}");
            }
        }
    }
}